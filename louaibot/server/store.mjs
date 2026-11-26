// What the server keeps on disk in data/: the user's memory file and the conversation history
// shown in the app. Also trims the server log so it cannot grow forever.
import { readFileSync, appendFileSync, existsSync, statSync, writeFileSync, mkdirSync } from "node:fs";
import { join } from "node:path";
import { config } from "./config.mjs";

mkdirSync(config.dataDir, { recursive: true });
const memoryFile = join(config.dataDir, "memory.md");
const historyFile = join(config.dataDir, "history.jsonl");

export function readMemory() {
  return existsSync(memoryFile) ? readFileSync(memoryFile, "utf8").trim() : "";
}

export function saveMemory(fact) {
  appendFileSync(memoryFile, `- ${String(fact).replace(/\s+/g, " ").trim()}\n`);
}

function readHistory() {
  if (!existsSync(historyFile)) return [];
  const rows = [];
  for (const line of readFileSync(historyFile, "utf8").split("\n")) {
    if (!line) continue;
    try {
      rows.push(JSON.parse(line));
    } catch {
      // A torn last line after a crash: skip it.
    }
  }
  return rows;
}

let nextId = readHistory().reduce((max, row) => Math.max(max, row.id ?? 0), 0) + 1;

export function appendHistory(role, content, source) {
  appendFileSync(historyFile, JSON.stringify({ id: nextId++, role, content, source, created_at: new Date().toISOString() }) + "\n");
}

// GET /me/companion-history: newest page first, as the client's ConversationHistory reads it.
export function historyPage(limit, beforeId) {
  const size = Math.min(100, Math.max(1, Number(limit) || 40));
  const rows = readHistory().filter((row) => (beforeId ? row.id < Number(beforeId) : true));
  const page = rows.slice(-size).reverse();
  return { messages: page, has_more: rows.length > size };
}

// The spoken lines of a program: what the assistant "said" for the history view.
export function sayLines(program) {
  const lines = [];
  for (const match of String(program).matchAll(/\bsay\(\s*(["'`])((?:\\.|(?!\1)[^\\])*)\1/g)) {
    lines.push(match[2].replace(/\\(["'`\\])/g, "$1").replace(/\\n/g, " "));
  }
  return lines.join(" ");
}

export function trimLog(file, maxBytes = 5 * 1024 * 1024) {
  if (existsSync(file) && statSync(file).size > maxBytes) {
    writeFileSync(file, readFileSync(file).subarray(-Math.floor(maxBytes / 2)));
  }
}
