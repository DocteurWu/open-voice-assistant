// Usage counters (what each provider bills: tokens, characters, audio seconds) per day, plus the
// voice picked on the HeyClicky page. Both are kept in data/ so they survive restarts.
import { readFileSync, writeFileSync, existsSync, mkdirSync } from "node:fs";
import { join } from "node:path";
import { config } from "./config.mjs";

mkdirSync(config.dataDir, { recursive: true });
const usageFile = join(config.dataDir, "usage.json");
const settingsFile = join(config.dataDir, "settings.json");

function readJson(file, fallback) {
  try {
    return existsSync(file) ? JSON.parse(readFileSync(file, "utf8")) : fallback;
  } catch {
    return fallback;
  }
}

const usage = readJson(usageFile, { days: {} });
const settings = readJson(settingsFile, {});
let saveTimer = null;

function today() {
  return new Date().toISOString().slice(0, 10);
}

export function record(provider, units) {
  const day = (usage.days[today()] ??= {});
  const totals = (day[provider] ??= { calls: 0 });
  totals.calls += 1;
  for (const [unit, value] of Object.entries(units)) totals[unit] = (totals[unit] ?? 0) + (Number(value) || 0);
  clearTimeout(saveTimer);
  saveTimer = setTimeout(() => writeFileSync(usageFile, JSON.stringify(usage, null, 2)), 500);
}

export function usageDays() {
  return usage.days;
}

export function currentVoiceId() {
  return settings.voiceId || config.elevenVoiceId;
}

export function setVoiceId(voiceId) {
  settings.voiceId = voiceId;
  writeFileSync(settingsFile, JSON.stringify(settings, null, 2));
}

// Optional prices (USD) from .env, to turn units into an estimate. Unset means "unknown".
// HEYCLICKY_PRICE_<PROVIDER>_<UNIT>: per 1M tokens, per 1,000 characters or per audio hour.
const perUnit = { input_tokens: 1e6, cached_input_tokens: 1e6, output_tokens: 1e6, characters: 1e3, audio_seconds: 3600 };

export function estimate(totals, provider) {
  let cost = 0;
  let known = false;
  for (const [unit, divisor] of Object.entries(perUnit)) {
    if (!totals?.[unit]) continue;
    const price = process.env[`HEYCLICKY_PRICE_${provider.replace(/-/g, "_").toUpperCase()}_${unit.toUpperCase()}`];
    if (price === undefined) continue;
    known = true;
    cost += (totals[unit] / divisor) * Number(price);
  }
  return known ? cost : null;
}
