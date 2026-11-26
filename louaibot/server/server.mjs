// HeyClicky local server: stands in for the HeyClicky worker and Supabase on http://127.0.0.1:8788,
// using the user's own API keys. Route contract: heyclicky/docs/worker-api.md.
import { createServer } from "node:http";
import { gunzipSync, zstdDecompressSync } from "node:zlib";
import { mkdirSync, appendFileSync } from "node:fs";
import { join } from "node:path";
import { randomUUID } from "node:crypto";
import { config, describeConfig } from "./config.mjs";
import { transcribe, forwardResponses, pointAtSomething, completeJson, sseData } from "./providers.mjs";
import { brainTurn, brainCompact } from "./brain.mjs";
import { readMemory, saveMemory, historyPage, trimLog } from "./store.mjs";
import { webSearch, asAgentText, imageSearch } from "./search.mjs";
import { record } from "./usage.mjs";
import { voiceSession } from "./voice.mjs";
import { acceptWebSocket } from "./ws.mjs";
import { pageHtml, status, chooseVoice, voiceSample } from "./page.mjs";

mkdirSync(config.dataDir, { recursive: true });
const logFile = join(config.dataDir, "server.log");
trimLog(logFile);

function log(message) {
  const line = `${new Date().toISOString().slice(11, 23)} ${message}`;
  console.log(line);
  appendFileSync(logFile, line + "\n");
}

// --- fake Supabase session (the client only decodes exp/sub/email from the JWT) ---
const userId = "00000000-0000-4000-8000-00000000babe";
function base64url(value) {
  return Buffer.from(JSON.stringify(value)).toString("base64url");
}
function session() {
  const now = Math.floor(Date.now() / 1000);
  const accessToken = [
    base64url({ alg: "HS256", typ: "JWT" }),
    base64url({ sub: userId, email: config.userEmail, role: "authenticated", iat: now, exp: now + 30 * 24 * 3600 }),
    "heyclicky",
  ].join(".");
  return {
    access_token: accessToken,
    token_type: "bearer",
    expires_in: 30 * 24 * 3600,
    expires_at: now + 30 * 24 * 3600,
    refresh_token: `heyclicky-refresh-${randomUUID()}`,
    user: user(),
  };
}
function user() {
  return {
    id: userId,
    aud: "authenticated",
    role: "authenticated",
    email: config.userEmail,
    user_metadata: { full_name: config.userName, name: config.userName, avatar_url: "" },
    app_metadata: { provider: "email" },
    created_at: "2026-11-01T00:00:00Z",
  };
}

const far = "2099-01-01T00:00:00Z";
const plan = {
  plan: "unlimited",
  tier: "max",
  tier_source: "personal",
  billing_enforcement: "off",
  usage: {
    messages: { used: 0, cap: 1000000 },
    agents: { used: 0, cap: 1000000 },
    dictation: { used: 0, cap: 1000000 },
    window_resets_at: far,
  },
  subscription: { status: "active", cancel_at_period_end: false, current_period_end: far, billing_interval: "month" },
  unlimited_agents_cap: 1000000,
  pro_agents_cap: 1000000,
  max_agents_cap: 1000000,
  pro_yearly_available: false,
  max_yearly_available: false,
  is_fail_open_fallback: false,
};

// --- helpers ---
async function readBody(req) {
  const chunks = [];
  for await (const chunk of req) chunks.push(chunk);
  let buffer = Buffer.concat(chunks);
  const encoding = req.headers["content-encoding"] || "";
  if (encoding.includes("gzip")) buffer = gunzipSync(buffer);
  else if (encoding.includes("zstd")) buffer = zstdDecompressSync(buffer);
  return buffer.toString("utf8");
}
function parse(text) {
  try {
    return text ? JSON.parse(text) : {};
  } catch {
    return {};
  }
}
function json(res, status, value) {
  res.writeHead(status, { "Content-Type": "application/json", "x-clicky-accepts-gzip": "1" });
  res.end(JSON.stringify(value));
}
function startSse(res) {
  res.writeHead(200, {
    "Content-Type": "text/event-stream",
    "Cache-Control": "no-cache",
    Connection: "keep-alive",
    "x-clicky-accepts-gzip": "1",
  });
  return (event) => res.write(`data: ${JSON.stringify(event)}\n\n`);
}
function wavFromBase64(base64) {
  return Buffer.from(base64 || "", "base64");
}

// Routes that only need a fixed, harmless answer.
const fixed = {
  "HEAD /": () => ({}),
  "GET /me/plan": () => plan,
  "GET /app-config": () => ({}),
  "GET /runtime/model-policy": () => ({}),
  "GET /me/devices": () => ({ devices: [] }),
  "POST /me/devices": () => ({ ok: true }),
  "GET /me/discovery-channel": () => ({}),
  "POST /me/discovery-channel": () => ({ ok: true }),
  "GET /me/referral": () => ({}),
  "POST /report-error": () => ({ ok: true }),
  "POST /brain/prewarm": () => ({ ok: true }),
  "POST /brain/session-end": () => ({ ok: true }),
  "GET /agent/notifications": () => ({ notifications: [] }),
  "POST /agent/notifications/read-all": () => ({ ok: true }),
  "GET /agent/integrations": () => ({ integrations: [] }),
  "GET /me/calendar/upcoming": () => ({ events: [] }),
  "POST /agent/record-agent-launch": () => ({ ok: true }),
  "POST /agent-messages": () => ({ ok: true }),
  "GET /auth/v1/user": () => user(),
  "POST /auth/v1/logout": () => ({}),
};

// This server spends the user's API credits and listens on loopback, which web pages can reach.
// Native clients send no Origin; browsers always do on cross-site POSTs. DNS rebinding shows in Host.
function allowedFromHere(req) {
  const local = /^(127\.0\.0\.1|localhost):\d+$/;
  if (!local.test(req.headers.host || "")) return false;
  const origin = req.headers.origin;
  return !origin || origin === `http://${req.headers.host}`;
}

// Onboarding: turn the interview into a goal line and first agent ideas (StarterPlanResponse).
async function starterPlan(body) {
  const plan = await completeJson(
    "You set up an assistant for a new user from their onboarding interview. Reply as JSON with: " +
      '"goal_line" (one short sentence, in the user language, naming what they want help with), ' +
      '"agent_familiarity" ("familiar" or "new"), and "suggested_agents": 3 items with ' +
      '"title" (2-5 words), "description" (one sentence), "agent_prompt" (complete instructions for a background agent), ' +
      '"deliverable" (what it produces). Base everything on what they actually said; never invent facts about them.',
    JSON.stringify({ interview: body.interview ?? [] }).slice(0, 12000),
    1500
  );
  return { clickys: [], ...plan };
}

// Streams a Groq response through, counting the tokens from its final event.
async function pipeAgentResponse(upstream, res) {
  res.writeHead(upstream.status, { "Content-Type": upstream.headers.get("content-type") || "application/json", "x-clicky-accepts-gzip": "1" });
  if (!upstream.ok) {
    const text = await upstream.text();
    log(`agent model refused (${upstream.status}): ${text.slice(0, 300)}`);
    res.end(text);
    return;
  }
  const [forClient, forUsage] = upstream.body.tee();
  (async () => {
    for await (const data of sseData(forUsage)) {
      if (!data.includes('"response.completed"')) continue;
      const usage = JSON.parse(data).response?.usage;
      if (usage) record("groq-agent", { input_tokens: usage.input_tokens ?? 0, output_tokens: usage.output_tokens ?? 0 });
    }
  })().catch(() => {});
  for await (const chunk of forClient) res.write(chunk);
  res.end();
}

async function handle(req, res) {
  const url = new URL(req.url, `http://${req.headers.host || "127.0.0.1"}`);
  const route = `${req.method} ${url.pathname}`;
  const started = Date.now();
  const abort = new AbortController();
  res.on("close", () => {
    if (!res.writableFinished) abort.abort();
  });

  if (!allowedFromHere(req)) {
    log(`refused ${route} from origin ${req.headers.origin} host ${req.headers.host}`);
    json(res, 403, { error: "forbidden" });
    return;
  }

  try {
    if (fixed[route]) {
      json(res, 200, fixed[route]());
    } else if (route === "POST /auth/v1/token") {
      await readBody(req);
      json(res, 200, session());
    } else if (route === "GET /auth/v1/authorize") {
      // "Sign in with Google": sign in locally right away through the app's deep link.
      const s = session();
      res.writeHead(302, {
        Location: `heyclicky://auth-callback#access_token=${s.access_token}&refresh_token=${s.refresh_token}&expires_in=${s.expires_in}&token_type=bearer`,
      });
      res.end();
    } else if (route === "GET /me/memory") {
      const markdown = readMemory();
      json(res, 200, { markdown, profile_markdown: "", context_markdown: markdown, has_profile: markdown.length > 0 });
    } else if (route === "POST /me/memory/save") {
      const body = parse(await readBody(req));
      if (body.memory) saveMemory(body.memory);
      json(res, 200, { saved: true });
    } else if (route === "POST /v2/dictation/deepgram-token") {
      // No Deepgram key: failing here makes the client send the recording to /brain/ears/transcribe.
      await readBody(req);
      json(res, 503, { error: "deepgram_unavailable", message: "HeyClicky transcribes with Groq Whisper" });
    } else if (route === "POST /brain/ears/transcribe" || route === "POST /v2/dictation/transcribe") {
      const body = parse(await readBody(req));
      const text = await transcribe(wavFromBase64(body.audio_wav_base64), body.language, log);
      log(`heard: ${text.slice(0, 120)}`);
      json(res, 200, { text });
    } else if (route === "POST /v2/dictation/cleanup") {
      const body = parse(await readBody(req));
      json(res, 200, { text: body.transcript ?? "" });
    } else if (route === "POST /brain/turn") {
      const body = parse(await readBody(req));
      log(`turn: "${(body.turn?.words ?? "").slice(0, 120)}" screenshot=${body.turn?.screenshot ? "yes" : "no"}`);
      const sse = startSse(res);
      try {
        await brainTurn(body, sse, log, abort.signal);
      } catch (error) {
        if (!abort.signal.aborted) {
          log(`turn failed: ${error.message}`);
          sse({ type: "error", message: error.message, code: "heyclicky" });
          sse({ type: "done", cost: 0, input: 0, last_input: 0, message_recorded: false });
        }
      }
      res.end();
    } else if (route === "POST /brain/compact") {
      json(res, 200, await brainCompact(parse(await readBody(req)), log));
    } else if (route === "GET /me/companion-history") {
      json(res, 200, historyPage(url.searchParams.get("limit"), url.searchParams.get("before_id")));
    } else if (route === "POST /onboarding/starter-plan") {
      json(res, 200, await starterPlan(parse(await readBody(req))));
    } else if (route === "POST /web-search") {
      const body = parse(await readBody(req));
      json(res, 200, await webSearch(body.query ?? "", body.count));
    } else if (route === "GET /agent/web-search") {
      json(res, 200, { available: true });
    } else if (route === "POST /agent/web-search") {
      const body = parse(await readBody(req));
      const search = await webSearch(body.query ?? "", body.count);
      json(res, 200, { ...search, text: asAgentText(search) });
    } else if (route === "POST /image-search") {
      const body = parse(await readBody(req));
      json(res, 200, await imageSearch(body.query ?? "", body.limit));
    } else if (route === "GET /favicon") {
      const host = url.searchParams.get("host") ?? "";
      if (!/^[a-z0-9.-]{1,253}$/i.test(host)) {
        json(res, 400, { error: "bad host" });
        return;
      }
      const icon = await fetch(`https://icons.duckduckgo.com/ip3/${host}.ico`, { signal: AbortSignal.timeout(5000) });
      res.writeHead(icon.ok ? 200 : 404, { "Content-Type": icon.headers.get("content-type") || "image/x-icon" });
      res.end(icon.ok ? Buffer.from(await icon.arrayBuffer()) : undefined);
      return;
    } else if (/^POST \/agent\/notifications\/[^/]+\/read$/.test(route) || /^(GET|POST) \/agent\/turn-lease\//.test(route)) {
      if (req.method !== "GET") await readBody(req);
      json(res, 200, { ok: true, status: "active" });
    } else if (route === "GET /heyclicky") {
      res.writeHead(200, { "Content-Type": "text/html; charset=utf-8" });
      res.end(pageHtml);
      return;
    } else if (route === "GET /heyclicky/api/status") {
      json(res, 200, await status());
      return;
    } else if (route === "GET /heyclicky/api/sample") {
      const wav = await voiceSample(new URL(req.url, "http://127.0.0.1").searchParams.get("voice"));
      res.writeHead(200, { "Content-Type": "audio/wav", "Content-Length": wav.length });
      res.end(wav);
    } else if (route === "POST /heyclicky/api/voice") {
      const body = parse(await readBody(req));
      chooseVoice(body.voice_id);
      log(`voice set to ${body.voice_id}`);
      json(res, 200, { ok: true });
    } else if (route === "POST /chat") {
      // Onboarding demo pointer: answered in OpenAI streaming format, ending with [DONE].
      const body = parse(await readBody(req));
      const image = body.images?.[0];
      const reply = image ? await pointAtSomething(image.base64_image_data, image.image_media_type) : "[POINT:none]";
      log(`chat: ${reply.slice(0, 120)}`);
      res.writeHead(200, { "Content-Type": "text/event-stream", "Cache-Control": "no-cache" });
      res.write(`data: ${JSON.stringify({ choices: [{ delta: { content: reply } }] })}\n\n`);
      res.write("data: [DONE]\n\n");
      res.end();
    } else if (route === "POST /agent/realtime/session") {
      await readBody(req);
      json(res, 200, { client_secret: { value: "heyclicky-voice" }, session: { model: "heyclicky-elevenlabs" } });
    } else if (route === "POST /agent/session-token") {
      await readBody(req);
      json(res, 200, { token: "heyclicky-agent", expires_at: Date.now() / 1000 + 24 * 3600, capabilities: { developer_model_selection: false } });
    } else if (route === "POST /agent/openai/v1/responses") {
      await pipeAgentResponse(await forwardResponses(await readBody(req), abort.signal), res);
    } else {
      if (req.method !== "GET") await readBody(req);
      log(`unhandled ${route}`);
      json(res, 404, { error: "not_found", message: `HeyClicky does not implement ${route}` });
      return;
    }
  } catch (error) {
    log(`${route} failed: ${error.message}`);
    if (!res.headersSent) json(res, 502, { error: "heyclicky", message: error.message });
    else res.end();
    return;
  }
  log(`${route} ${res.statusCode} ${Date.now() - started} ms`);
}

const server = createServer((req, res) => {
  handle(req, res).catch((error) => {
    log(`crash: ${error.stack}`);
    if (!res.headersSent) json(res, 500, { error: "heyclicky", message: error.message });
  });
});

server.on("upgrade", (req, socket, head) => {
  const url = new URL(req.url, "http://127.0.0.1");
  if (url.pathname !== "/v1/realtime" || !allowedFromHere(req)) {
    socket.end("HTTP/1.1 404 Not Found\r\n\r\n");
    return;
  }
  acceptWebSocket(req, socket, head, (ws) => {
    log("voice socket open");
    voiceSession(ws, log);
  });
});

server.listen(config.port, "127.0.0.1", () => {
  log(`HeyClicky server on http://127.0.0.1:${config.port}\n  ${describeConfig()}`);
});
