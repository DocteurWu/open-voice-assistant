// ws://127.0.0.1:8788/v1/realtime — the subset of the OpenAI Realtime protocol that the client's
// RealtimeMouth uses to read lines aloud, rendered with ElevenLabs:
//   client: session.update, response.create {response: {input: [... response_text ...], metadata}}, response.cancel
//   server: session.created/updated, response.created, response.output_audio.delta {delta: base64 PCM16 24 kHz}, response.done
import { randomUUID } from "node:crypto";
import { speak } from "./providers.mjs";

function lineText(response) {
  for (const item of response?.input ?? []) {
    for (const part of item?.content ?? []) {
      const text = part?.text;
      if (!text) continue;
      try {
        const parsed = JSON.parse(text);
        if (typeof parsed?.response_text === "string") return parsed.response_text;
      } catch {
        return text;
      }
    }
  }
  return "";
}

export function voiceSession(socket, log) {
  const queue = [];
  let speaking = false;
  let current = null; // { id, abort }

  socket.sendJson({ type: "session.created", session: { id: `sess_${randomUUID()}`, type: "realtime" } });

  async function next() {
    if (speaking || queue.length === 0 || socket.closed) return;
    speaking = true;
    const response = queue.shift();
    const id = `resp_${randomUUID()}`;
    const abort = new AbortController();
    current = { id, abort };
    const metadata = response?.metadata ?? {};
    socket.sendJson({ type: "response.created", response: { id, status: "in_progress", metadata } });
    let status = "completed";
    const text = lineText(response);
    try {
      if (text) {
        for await (const pcm of speak(text, abort.signal)) {
          if (socket.closed) break;
          socket.sendJson({ type: "response.output_audio.delta", response_id: id, delta: pcm.toString("base64") });
        }
      }
    } catch (error) {
      if (abort.signal.aborted) {
        status = "cancelled";
      } else {
        status = "failed";
        log(`voice failed: ${error.message}`);
        socket.sendJson({ type: "error", error: { message: error.message } });
      }
    }
    if (!socket.closed) {
      // The client keeps a cut-off rendering only for response.done, so a cancel must not look finished.
      socket.sendJson({ type: status === "cancelled" ? "response.cancelled" : "response.done", response: { id, status, metadata } });
    }
    current = null;
    speaking = false;
    next();
  }

  socket.onmessage = (raw) => {
    let event;
    try {
      event = JSON.parse(raw);
    } catch {
      return;
    }
    switch (event.type) {
      case "session.update":
        socket.sendJson({ type: "session.updated", session: event.session ?? {} });
        break;
      case "response.create":
        queue.push(event.response ?? {});
        next();
        break;
      case "response.cancel":
        current?.abort.abort();
        break;
      default:
        break;
    }
  };

  socket.onclose = () => {
    queue.length = 0;
    current?.abort.abort();
  };
}
