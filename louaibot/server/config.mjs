// Reads the repo's .env (API keys) and HEYCLICKY_* overrides. Keys are never logged.
import { readFileSync, existsSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const here = dirname(fileURLToPath(import.meta.url));
export const repoRoot = join(here, "..", "..");

function loadEnv(file) {
  if (!existsSync(file)) return;
  for (const raw of readFileSync(file, "utf8").split(/\r?\n/)) {
    const line = raw.trim();
    if (!line || line.startsWith("#")) continue;
    const eq = line.indexOf("=");
    if (eq < 0) continue;
    const key = line.slice(0, eq).trim();
    let value = line.slice(eq + 1).trim();
    if ((value.startsWith('"') && value.endsWith('"')) || (value.startsWith("'") && value.endsWith("'"))) {
      value = value.slice(1, -1);
    }
    if (!(key in process.env)) process.env[key] = value;
  }
}

loadEnv(join(repoRoot, ".env"));

const env = process.env;

export const config = {
  port: Number(env.HEYCLICKY_PORT || 8788),
  groqKey: env.GROQ_API_KEY,
  deepseekKey: env.DEEPSEEK_API_KEY,
  elevenKey: env.ELEVENLABS_API_KEY,
  elevenVoiceId: env.ELEVENLABS_VOICE_ID,
  visionModel: env.HEYCLICKY_VISION_MODEL || "qwen/qwen3.8-27b",
  writerModel: env.HEYCLICKY_WRITER_MODEL || "deepseek-chat",
  // Only used when DeepSeek refuses a turn outright (service too busy), instead of showing an error.
  backupWriterModels: (env.HEYCLICKY_BACKUP_WRITER_MODELS ?? "openai/gpt-oss-120b,openai/gpt-oss-20b").split(",").filter(Boolean),
  whisperModel: env.HEYCLICKY_WHISPER_MODEL || "whisper-large-v3-turbo",
  ttsModel: env.HEYCLICKY_TTS_MODEL || "eleven_v4_turbo",
  whisperHint: env.HEYCLICKY_WHISPER_HINT || "Conversation avec un assistant, en français et parfois en anglais.",
  agentModel: env.HEYCLICKY_AGENT_MODEL || "openai/gpt-oss-120b",
  userName: env.HEYCLICKY_USER_NAME || "Louaï",
  userEmail: env.HEYCLICKY_USER_EMAIL || "louai@heyclicky.local",
  dataDir: env.HEYCLICKY_SERVER_DATA || join(here, "data"),
};

export function describeConfig() {
  const has = (v) => (v ? "ok" : "MISSING");
  return [
    `Groq ${has(config.groqKey)} (vision ${config.visionModel}, whisper ${config.whisperModel}, agent ${config.agentModel})`,
    `DeepSeek ${has(config.deepseekKey)} (${config.writerModel}), backup ${config.backupWriterModels.join(", ") || "none"}`,
    `ElevenLabs ${has(config.elevenKey)} voice ${has(config.elevenVoiceId)} (${config.ttsModel})`,
  ].join("\n  ");
}
