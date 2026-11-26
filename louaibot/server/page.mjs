// http://127.0.0.1:8788/heyclicky — local control page: pick the ElevenLabs voice, see what was used
// (tokens, characters, audio seconds) and the live DeepSeek balance / ElevenLabs quota.
import { existsSync, mkdirSync, readFileSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import { config } from "./config.mjs";
import { speak } from "./providers.mjs";
import { usageDays, currentVoiceId, setVoiceId, estimate } from "./usage.mjs";

const startedAt = new Date().toISOString();
let deepseekAtStart = null;

async function deepseekBalance() {
  if (!config.deepseekKey) return null;
  try {
    const response = await fetch("https://api.deepseek.com/user/balance", { headers: { Authorization: `Bearer ${config.deepseekKey}` } });
    const json = await response.json();
    const usd = json.balance_infos?.find((b) => b.currency === "USD") ?? json.balance_infos?.[0];
    return usd ? { currency: usd.currency, total: Number(usd.total_balance) } : null;
  } catch {
    return null;
  }
}
deepseekBalance().then((b) => (deepseekAtStart = b));

async function eleven(path) {
  if (!config.elevenKey) return null;
  try {
    const response = await fetch(`https://api.elevenlabs.io/v1${path}`, { headers: { "xi-api-key": config.elevenKey } });
    return response.ok ? await response.json() : null;
  } catch {
    return null;
  }
}

export async function status() {
  const [balance, subscription, voices] = await Promise.all([deepseekBalance(), eleven("/user/subscription"), eleven("/voices")]);
  const days = usageDays();
  const withCost = Object.fromEntries(
    Object.entries(days).map(([day, providers]) => [
      day,
      Object.fromEntries(Object.entries(providers).map(([p, totals]) => [p, { ...totals, estimated_usd: estimate(totals, p) }])),
    ])
  );
  return {
    server_started_at: startedAt,
    models: { vision: config.visionModel, writer: config.writerModel, whisper: config.whisperModel, tts: config.ttsModel },
    deepseek: balance && {
      ...balance,
      at_server_start: deepseekAtStart?.total ?? null,
      spent_since_start: deepseekAtStart ? Math.max(0, deepseekAtStart.total - balance.total) : null,
    },
    elevenlabs: subscription && {
      tier: subscription.tier,
      characters_used: subscription.character_count,
      characters_limit: subscription.character_limit,
      resets_at: subscription.next_character_count_reset_unix ? new Date(subscription.next_character_count_reset_unix * 1000).toISOString() : null,
    },
    voice_id: currentVoiceId(),
    voices: (voices?.voices ?? [])
      .map((v) => ({
        id: v.voice_id,
        name: v.name,
        gender: v.labels?.gender ?? "",
        accent: v.labels?.accent ?? "",
        french: /fr|parisian/i.test(v.labels?.accent ?? "") || (v.category === "professional" && v.labels?.accent === "standard"),
      }))
      .sort((a, b) => b.french - a.french),
    usage: withCost,
  };
}

function checkVoiceId(voiceId) {
  if (typeof voiceId !== "string" || !/^[A-Za-z0-9]{10,40}$/.test(voiceId)) throw new Error("invalid voice id");
}

export function chooseVoice(voiceId) {
  checkVoiceId(voiceId);
  setVoiceId(voiceId);
}

// The same French sentence in a given voice, as a WAV. Kept on disk so listening again costs nothing.
const SAMPLE_TEXT = "Salut ! Tu vois la courbe, là ? Elle monte parce que la température augmente. On regarde ça ensemble ?";

export async function voiceSample(voiceId) {
  checkVoiceId(voiceId);
  const dir = join(config.dataDir, "samples");
  const file = join(dir, `${voiceId}-${config.ttsModel}.wav`);
  if (existsSync(file)) return readFileSync(file);
  const chunks = [];
  for await (const chunk of speak(SAMPLE_TEXT, undefined, voiceId)) chunks.push(chunk);
  const pcm = Buffer.concat(chunks);
  const header = Buffer.alloc(44);
  header.write("RIFF", 0);
  header.writeUInt32LE(36 + pcm.length, 4);
  header.write("WAVEfmt ", 8);
  header.writeUInt32LE(16, 16);
  header.writeUInt16LE(1, 20);
  header.writeUInt16LE(1, 22);
  header.writeUInt32LE(24000, 24);
  header.writeUInt32LE(48000, 28);
  header.writeUInt16LE(2, 32);
  header.writeUInt16LE(16, 34);
  header.write("data", 36);
  header.writeUInt32LE(pcm.length, 40);
  const wav = Buffer.concat([header, pcm]);
  mkdirSync(dir, { recursive: true });
  writeFileSync(file, wav);
  return wav;
}

export const pageHtml = `<!doctype html>
<html lang="fr"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>HeyClicky</title>
<style>
  :root { --bg:#f6f5f2; --card:#fff; --ink:#1d1d1f; --muted:#6b6b70; --line:#e4e2dc; --accent:#3380ff; }
  @media (prefers-color-scheme: dark) { :root { --bg:#161618; --card:#212124; --ink:#f2f2f3; --muted:#a0a0a6; --line:#34343a; --accent:#6aa3ff; } }
  body { margin:0; background:var(--bg); color:var(--ink); font:15px/1.45 system-ui, "Segoe UI", sans-serif; }
  main { max-width:860px; margin:0 auto; padding:24px 16px 48px; }
  h1 { font-size:22px; margin:0 0 4px; } h2 { font-size:16px; margin:0 0 12px; }
  .muted { color:var(--muted); font-size:13px; }
  .card { background:var(--card); border:1px solid var(--line); border-radius:12px; padding:16px; margin-top:16px; }
  .grid { display:grid; grid-template-columns:repeat(auto-fit, minmax(180px, 1fr)); gap:12px; }
  .stat b { display:block; font-size:20px; }
  table { width:100%; border-collapse:collapse; font-size:14px; }
  th, td { text-align:left; padding:6px 8px; border-bottom:1px solid var(--line); }
  td.n { text-align:right; font-variant-numeric:tabular-nums; }
  .voice { display:flex; align-items:center; gap:8px; padding:8px; border-radius:8px; border:1px solid transparent; }
  .voice.on { border-color:var(--accent); }
  .voice .name { flex:1; } button { font:inherit; border:1px solid var(--line); background:var(--card); color:var(--ink); border-radius:8px; padding:4px 10px; cursor:pointer; }
  button.primary { background:var(--accent); border-color:var(--accent); color:#fff; }
</style></head>
<body><main>
  <h1>HeyClicky</h1>
  <div class="muted" id="models"></div>
  <section class="card"><h2>Ce que tu consommes</h2>
    <div class="grid" id="stats"></div>
    <p class="muted">DeepSeek : solde exact lu sur ton compte. ElevenLabs : caractères de ton forfait. Groq : jetons comptés ici ; le montant en $ est sur console.groq.com (onglet Usage).</p>
    <table id="usage"></table>
  </section>
  <section class="card"><h2>Voix</h2><div id="voices"></div></section>
</main>
<script>
const fmt = (n, d = 0) => (n ?? 0).toLocaleString("fr-FR", { maximumFractionDigits: d });
let audio;
async function load() {
  const s = await (await fetch("/heyclicky/api/status")).json();
  document.getElementById("models").textContent = "Vision " + s.models.vision + " · Cerveau " + s.models.writer + " · Écoute " + s.models.whisper + " · Voix " + s.models.tts;
  const stats = [];
  if (s.deepseek) stats.push(["Solde DeepSeek", fmt(s.deepseek.total, 2) + " $", s.deepseek.spent_since_start != null ? "dépensé depuis le démarrage : " + fmt(s.deepseek.spent_since_start, 4) + " $" : ""]);
  if (s.elevenlabs) stats.push(["ElevenLabs (" + s.elevenlabs.tier + ")", fmt(s.elevenlabs.characters_used) + " / " + fmt(s.elevenlabs.characters_limit), "caractères, remise à zéro le " + new Date(s.elevenlabs.resets_at).toLocaleDateString("fr-FR")]);
  document.getElementById("stats").innerHTML = stats.map(([t, v, sub]) => '<div class="stat"><span class="muted">' + t + '</span><b>' + v + '</b><span class="muted">' + sub + '</span></div>').join("");
  const rows = [];
  for (const [day, providers] of Object.entries(s.usage).sort().reverse()) for (const [p, t] of Object.entries(providers)) {
    const units = [t.input_tokens && fmt(t.input_tokens) + " jetons entrée", t.cached_input_tokens && fmt(t.cached_input_tokens) + " en cache", t.output_tokens && fmt(t.output_tokens) + " jetons sortie", t.characters && fmt(t.characters) + " caractères", t.audio_seconds && fmt(t.audio_seconds, 1) + " s d'audio"].filter(Boolean).join(" · ");
    rows.push("<tr><td>" + day + "</td><td>" + p + "</td><td class=n>" + fmt(t.calls) + "</td><td>" + units + "</td><td class=n>" + (t.estimated_usd != null ? fmt(t.estimated_usd, 4) + " $" : "—") + "</td></tr>");
  }
  document.getElementById("usage").innerHTML = "<tr><th>Jour</th><th>Service</th><th>Appels</th><th>Consommé</th><th>Estimation</th></tr>" + (rows.join("") || "<tr><td colspan=5 class=muted>Rien encore.</td></tr>");
  document.getElementById("voices").innerHTML = s.voices.map(v => '<div class="voice' + (v.id === s.voice_id ? " on" : "") + '"><span class="name">' + v.name + ' <span class="muted">' + [v.french ? "français natif" : "", v.gender, v.accent].filter(Boolean).join(" · ") + '</span></span><button data-preview="/heyclicky/api/sample?voice=' + v.id + '">Écouter</button>' + (v.id === s.voice_id ? '<span class="muted">utilisée</span>' : '<button class="primary" data-pick="' + v.id + '">Choisir</button>') + '</div>').join("");
}
document.addEventListener("click", async (e) => {
  const p = e.target.dataset.preview, pick = e.target.dataset.pick;
  if (p) { audio?.pause(); audio = new Audio(p); audio.play(); }
  if (pick) { await fetch("/heyclicky/api/voice", { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ voice_id: pick }) }); load(); }
});
load();
</script></body></html>`;
