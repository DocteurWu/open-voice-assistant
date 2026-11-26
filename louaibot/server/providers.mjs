// Calls to the user's own providers: Groq (vision, Whisper, Responses API), DeepSeek, ElevenLabs.
import { config } from "./config.mjs";
import { record, currentVoiceId } from "./usage.mjs";

const GROQ = "https://api.groq.com/openai/v1";
const DEEPSEEK = "https://api.deepseek.com";
const ELEVENLABS = "https://api.elevenlabs.io/v1";

function need(key, name) {
  if (!key) throw new Error(`${name} is missing from .env`);
  return key;
}

async function failIfNotOk(response, what) {
  if (response.ok) return;
  const body = await response.text().catch(() => "");
  throw new Error(`${what}: HTTP ${response.status} ${body.slice(0, 300)}`);
}

// The Qwen vision model reasons on the image as if it were 1000 px wide (same factor on both axes),
// so it is asked for coordinates in that frame and they are scaled back to real screen pixels.
const VISION_FRAME = 1000;

function stripThinking(text) {
  return (text || "").replace(/<think>[\s\S]*?<\/think>/g, "").trim();
}

function visionMessages(system, userText, imageBase64, mimeType) {
  return [
    { role: "system", content: system },
    {
      role: "user",
      content: [
        { type: "text", text: userText },
        { type: "image_url", image_url: { url: `data:${mimeType || "image/jpeg"};base64,${imageBase64}` } },
      ],
    },
  ];
}

async function groqChat(messages, maxTokens) {
  const response = await fetch(`${GROQ}/chat/completions`, {
    method: "POST",
    headers: { Authorization: `Bearer ${need(config.groqKey, "GROQ_API_KEY")}`, "Content-Type": "application/json" },
    body: JSON.stringify({ model: config.visionModel, temperature: 0.2, max_completion_tokens: maxTokens, messages }),
  });
  await failIfNotOk(response, "Groq vision");
  const json = await response.json();
  record("groq-vision", { input_tokens: json.usage?.prompt_tokens ?? 0, output_tokens: json.usage?.completion_tokens ?? 0 });
  return stripThinking(json.choices?.[0]?.message?.content);
}

// Groq vision model: turns the screenshot into a text description (with boxes in real screen pixels)
// for the writer model.
export async function describeScreen({ imageBase64, mimeType, width, height, words }) {
  const frameHeight = width ? Math.round((VISION_FRAME * height) / width) : VISION_FRAME;
  const text = await groqChat(
    visionMessages(
      "You describe a computer screenshot for another assistant who cannot see it. " +
        `Treat the image as ${VISION_FRAME} px wide and ${frameHeight} px tall, (0,0) at the top-left. ` +
        "List the frontmost app and window, then every element relevant to the user's request " +
        "(text, buttons, menus, charts, code, errors), each followed by its box as [x1, y1, x2, y2] in that frame. " +
        "Quote visible text exactly. List only what you can actually see; if unsure, leave it out. Be factual and compact; no advice.",
      `User request: ${words || "(none)"}`,
      imageBase64,
      mimeType
    ),
    // Groq allows this model 1000 output tokens a minute and counts what is asked for, used or not:
    // asking for 900 refuses the next turn outright.
    480
  );
  if (!width) return text;
  const k = width / VISION_FRAME;
  // [x1, y1, x2, y2] in the 1000-wide frame -> [x, y, w, h] in screen pixels.
  return text.replace(/\[\s*(\d+(?:\.\d+)?)\s*,\s*(\d+(?:\.\d+)?)\s*,\s*(\d+(?:\.\d+)?)\s*,\s*(\d+(?:\.\d+)?)\s*\]/g, (_, a, b, c, d) => {
    const [x1, y1, x2, y2] = [a, b, c, d].map(Number);
    return `[x ${Math.round(x1 * k)}, y ${Math.round(y1 * k)}, w ${Math.round((x2 - x1) * k)}, h ${Math.round((y2 - y1) * k)}]`;
  });
}

// Width/height of a JPEG from its SOF marker (null if not found).
export function jpegSize(bytes) {
  let i = 2;
  while (i + 9 < bytes.length) {
    if (bytes[i] !== 0xff) return null;
    const marker = bytes[i + 1];
    const length = bytes.readUInt16BE(i + 2);
    if (marker >= 0xc0 && marker <= 0xcf && ![0xc4, 0xc8, 0xcc].includes(marker)) {
      return { height: bytes.readUInt16BE(i + 5), width: bytes.readUInt16BE(i + 7) };
    }
    i += 2 + length;
  }
  return null;
}

// Onboarding demo (/chat): one short sentence + [POINT:x,y:label] in image pixels.
export async function pointAtSomething(imageBase64, mimeType) {
  const size = jpegSize(Buffer.from(imageBase64, "base64")) ?? { width: 0, height: 0 };
  const frameHeight = size.width ? Math.round((VISION_FRAME * size.height) / size.width) : VISION_FRAME;
  const text = await groqChat(
    visionMessages(
      `Treat this screenshot as ${VISION_FRAME} px wide and ${frameHeight} px tall, (0,0) at the top-left. ` +
        "Pick one interesting, clearly visible thing on it. Reply with one short friendly sentence in French " +
        "about it, then a tag at the very end: [POINT:x,y:label] where x,y is its centre in that frame and " +
        "label is 1-3 words. Example: Oh, tu écoutes de la musique ! [POINT:812,430:Spotify]",
      "Look around my screen and find something interesting to point at.",
      imageBase64,
      mimeType
    ),
    120
  );
  if (!size.width) return text || "[POINT:none]";
  const k = size.width / VISION_FRAME;
  return text.replace(/\[POINT:(\d+(?:\.\d+)?)\s*,\s*(\d+(?:\.\d+)?)/, (_, x, y) => `[POINT:${Math.round(x * k)},${Math.round(y * k)}`);
}

function recordDeepseek(usage) {
  if (!usage) return;
  const cached = usage.prompt_cache_hit_tokens ?? 0;
  record("deepseek", {
    input_tokens: (usage.prompt_tokens ?? 0) - cached,
    cached_input_tokens: cached,
    output_tokens: usage.completion_tokens ?? 0,
  });
}

const writers = () => [
  {
    model: config.writerModel,
    url: `${DEEPSEEK}/chat/completions`,
    key: need(config.deepseekKey, "DEEPSEEK_API_KEY"),
    extra: {},
    recordUsage: recordDeepseek,
  },
  ...(config.groqKey ? config.backupWriterModels : []).map((model) => ({
    model,
    url: `${GROQ}/chat/completions`,
    key: config.groqKey,
    extra: { reasoning_effort: "low", include_reasoning: false },
    recordUsage: (usage) =>
      usage && record("groq-writer", { input_tokens: usage.prompt_tokens ?? 0, output_tokens: usage.completion_tokens ?? 0 }),
  })),
];

// The first writer that accepts the request: a refusal (service too busy, limit reached) comes before
// any text, so moving on to the next one is invisible to the user. Only the last one may take its time.
async function openWriter(messages, signal, tools, log) {
  try {
    return await tryWriters(messages, signal, tools, log);
  } catch (error) {
    if (signal?.aborted) throw error;
    // Everyone refused at once: Groq's limit frees up within seconds, so a short wait beats an error.
    log(`no writer available (${error.message.slice(0, 120)}), trying again in ${WRITER_RETRY_MS / 1000} s`);
    await new Promise((resolve) => setTimeout(resolve, WRITER_RETRY_MS));
    return tryWriters(messages, signal, tools, log);
  }
}

const WRITER_RETRY_MS = 8000;

async function tryWriters(messages, signal, tools, log) {
  const all = writers();
  for (const [i, writer] of all.entries()) {
    const last = i === all.length - 1;
    try {
      const response = await fetch(writer.url, {
        method: "POST",
        signal: last ? signal : AbortSignal.any([signal, AbortSignal.timeout(15000)].filter(Boolean)),
        headers: { Authorization: `Bearer ${writer.key}`, "Content-Type": "application/json" },
        body: JSON.stringify({
          model: writer.model,
          stream: true,
          stream_options: { include_usage: true },
          temperature: 0.6,
          max_tokens: 4000,
          messages,
          ...writer.extra,
          ...(tools?.length ? { tools } : {}),
        }),
      });
      if (response.ok) return { writer, response };
      const body = await response.text().catch(() => "");
      if (last) throw new Error(`${writer.model}: HTTP ${response.status} ${body.slice(0, 300)}`);
      log(`writer ${writer.model} refused (HTTP ${response.status}), trying the next one`);
    } catch (error) {
      if (last || signal?.aborted) throw error;
      log(`writer ${writer.model} failed (${error.message}), trying the next one`);
    }
  }
  throw new Error("no writer available");
}

// Streamed: yields {model} once a writer accepted, {text} deltas, then {toolCalls} if the model called tools.
export async function* streamWriter(messages, signal, tools, log = () => {}) {
  const { writer, response } = await openWriter(messages, signal, tools, log);
  yield { model: writer.model };
  const calls = [];
  for await (const event of sseData(response.body)) {
    if (event === "[DONE]") break;
    let json;
    try {
      json = JSON.parse(event);
    } catch {
      continue;
    }
    writer.recordUsage(json.usage);
    const delta = json.choices?.[0]?.delta;
    if (delta?.content) yield { text: delta.content };
    for (const part of delta?.tool_calls ?? []) {
      const call = (calls[part.index ?? 0] ??= { call_id: "", name: "", arguments: "" });
      if (part.id) call.call_id = part.id;
      if (part.function?.name) call.name += part.function.name;
      if (part.function?.arguments) call.arguments += part.function.arguments;
    }
  }
  const complete = calls.filter((c) => c?.call_id && c.name);
  if (complete.length) yield { toolCalls: complete };
}

// DeepSeek one-shot in JSON mode (compaction, onboarding plan).
export async function completeJson(system, user, maxTokens = 2000) {
  const response = await fetch(`${DEEPSEEK}/chat/completions`, {
    method: "POST",
    headers: { Authorization: `Bearer ${need(config.deepseekKey, "DEEPSEEK_API_KEY")}`, "Content-Type": "application/json" },
    body: JSON.stringify({
      model: config.writerModel,
      temperature: 0.4,
      max_tokens: maxTokens,
      response_format: { type: "json_object" },
      messages: [
        { role: "system", content: system },
        { role: "user", content: user },
      ],
    }),
  });
  await failIfNotOk(response, "DeepSeek");
  const json = await response.json();
  recordDeepseek(json.usage);
  return JSON.parse(json.choices?.[0]?.message?.content || "{}");
}

// Groq Whisper: WAV bytes -> text.
// Peak and RMS (0..1) of 16-bit PCM after the 44-byte WAV header; null if it is another format.
function loudness(wav) {
  if (wav.length <= 46 || wav.readUInt16LE(34) !== 16) return null;
  let sum = 0;
  let peak = 0;
  const samples = (wav.length - 44) >> 1;
  for (let i = 0; i < samples; i++) {
    const v = Math.abs(wav.readInt16LE(44 + i * 2));
    sum += v * v;
    if (v > peak) peak = v;
  }
  return { peak: peak / 32768, rms: Math.sqrt(sum / samples) / 32768 };
}

// Sentences Whisper is known to produce from silence or noise, when they are all it heard.
const INVENTED = [
  /c est un peu de la vie$/,
  /^sous titr(es|age)\b/,
  /^merci d avoir regarde/,
  /^thanks? (you )?for watching/,
  /^abonnez vous/,
];
const simplified = (text) =>
  text.normalize("NFD").replace(/\p{M}/gu, "").toLowerCase().replace(/[^a-z0-9]+/g, " ").trim();
const isInvented = (text) => {
  const plain = simplified(text);
  if (!plain) return text !== ""; // only punctuation, such as "..."
  return plain.split(" ").length <= 12 && INVENTED.some((pattern) => pattern.test(plain));
};

export async function transcribe(wavBytes, language, log = () => {}) {
  // A recording with nothing in it costs money and only ever comes back as invented words.
  const level = loudness(wavBytes);
  if (level && level.peak < 0.01) {
    log(`silent recording (peak ${level.peak.toFixed(4)}): not sent to Whisper`);
    return "";
  }
  const form = new FormData();
  form.append("file", new Blob([wavBytes], { type: "audio/wav" }), "speech.wav");
  form.append("model", config.whisperModel);
  form.append("response_format", "verbose_json");
  form.append("temperature", "0");
  // Whisper's language guess is unreliable on a few words: tell it what to expect.
  form.append("prompt", config.whisperHint);
  const lang = (language || "").split(/[-_]/)[0];
  if (lang && lang !== "auto" && lang !== "multi") form.append("language", lang);
  const response = await fetch(`${GROQ}/audio/transcriptions`, {
    method: "POST",
    headers: { Authorization: `Bearer ${need(config.groqKey, "GROQ_API_KEY")}` },
    body: form,
  });
  await failIfNotOk(response, "Groq Whisper");
  const json = await response.json();
  // WAV header: byte rate at offset 28, data after the 44-byte header.
  const byteRate = wavBytes.length > 44 ? wavBytes.readUInt32LE(28) : 0;
  record("groq-whisper", { audio_seconds: byteRate ? (wavBytes.length - 44) / byteRate : 0 });
  // Whisper invents words on silence: drop what it marks as probably not speech.
  const segments = (json.segments ?? []).filter((s) => !(s.no_speech_prob > 0.6 && s.avg_logprob < -0.7));
  const text = (json.segments ? segments.map((s) => s.text).join("") : json.text || "").trim();
  const first = json.segments?.[0];
  log(`whisper: peak ${level?.peak.toFixed(3)} rms ${level?.rms.toFixed(4)} no_speech ${first?.no_speech_prob?.toFixed(2)} logprob ${first?.avg_logprob?.toFixed(2)}`);
  if (isInvented(text)) {
    log(`dropped as invented: ${text}`);
    return "";
  }
  return text;
}

// ElevenLabs streaming TTS: yields raw PCM16 mono 24 kHz chunks (what the client's speaker expects).
export async function* speak(text, signal, voiceId) {
  const voice = need(voiceId ?? currentVoiceId(), "ELEVENLABS_VOICE_ID");
  record("elevenlabs", { characters: text.length });
  const response = await fetch(`${ELEVENLABS}/text-to-speech/${encodeURIComponent(voice)}/stream?output_format=pcm_24000`, {
    method: "POST",
    signal,
    headers: { "xi-api-key": need(config.elevenKey, "ELEVENLABS_API_KEY"), "Content-Type": "application/json" },
    body: JSON.stringify({ text, model_id: config.ttsModel }),
  });
  await failIfNotOk(response, "ElevenLabs");
  let carry = Buffer.alloc(0);
  for await (const chunk of response.body) {
    // Keep chunks on whole 16-bit samples.
    const data = Buffer.concat([carry, Buffer.from(chunk)]);
    const even = data.length & ~1;
    carry = data.subarray(even);
    if (even > 0) yield data.subarray(0, even);
  }
}

const dropInternalKeys = (value) => {
  if (Array.isArray(value)) return value.map(dropInternalKeys);
  if (!value || typeof value !== "object") return value;
  return Object.fromEntries(
    Object.entries(value)
      .filter(([key]) => !key.startsWith("_") && key !== "phase")
      .map(([key, v]) => [key, dropInternalKeys(v)])
  );
};

// The agent runtimes are written for OpenAI's Responses API. Groq's is narrower, and rejects the
// request outright on the fields below (checked one by one against the API), so adapt it here:
// no `include`, no reasoning summary, no text.verbosity, no hosted tools, output capped at 65536,
// only reasoning items it did not produce are refused, images need the vision model.
export function adaptResponsesBody(json) {
  const out = { ...json };
  delete out.include;
  delete out.service_tier;
  delete out.client_metadata;
  if (out.text) {
    const { verbosity, ...text } = out.text;
    if (Object.keys(text).length) out.text = text;
    else delete out.text;
  }
  const effort = { minimal: "low", low: "low", medium: "medium", high: "high", xhigh: "high" }[out.reasoning?.effort];
  if (effort) out.reasoning = { effort };
  else delete out.reasoning;
  if (Array.isArray(out.tools)) {
    out.tools = out.tools
      .filter((tool) => tool?.type === "function" || (!tool?.type && tool?.name))
      .map(({ type = "function", name, description, parameters, strict }) => ({
        type,
        name,
        description,
        parameters: parameters ?? { type: "object", properties: {} },
        ...(strict === undefined ? {} : { strict }),
      }));
    if (!out.tools.length) {
      delete out.tools;
      delete out.tool_choice;
    }
  }
  let hasImage = false;
  if (Array.isArray(out.input)) {
    out.input = out.input
      .filter((item) => !["reasoning", "web_search_call", "compaction", "item_reference"].includes(item?.type))
      .map(dropInternalKeys);
    hasImage = out.input.some((item) => Array.isArray(item?.content) && item.content.some((part) => part?.type === "input_image"));
  }
  out.model = hasImage ? config.visionModel : config.agentModel;
  if (out.max_output_tokens) out.max_output_tokens = Math.min(out.max_output_tokens, 32000);
  return out;
}

// Agent runtimes (H1 harness, Codex): forward Responses API calls to Groq with the user's key.
export async function forwardResponses(bodyText, signal) {
  const body = JSON.stringify(adaptResponsesBody(JSON.parse(bodyText)));
  return fetch(`${GROQ}/responses`, {
    method: "POST",
    signal,
    headers: { Authorization: `Bearer ${need(config.groqKey, "GROQ_API_KEY")}`, "Content-Type": "application/json" },
    body,
  });
}

// Parses an SSE byte stream into the payloads of its `data:` lines.
export async function* sseData(stream) {
  const decoder = new TextDecoder();
  let pending = "";
  for await (const chunk of stream) {
    pending += decoder.decode(chunk, { stream: true });
    let newline;
    while ((newline = pending.indexOf("\n")) >= 0) {
      const line = pending.slice(0, newline).replace(/\r$/, "");
      pending = pending.slice(newline + 1);
      if (line.startsWith("data:")) yield line.slice(5).trim();
    }
  }
}
