# Prompt 02 — Drawing API reference + system prompt for the HeyClicky "brain"

Context: we are building HeyClicky, a local replacement for the HeyClicky backend. The Windows client
(decompiled C# in `C:\Users\Louaï\.gemini\antigravity\scratch\HeyClicky-OpenSource`) sends each user
turn (spoken words + a screenshot) to `POST /brain/turn` and expects the model's reply streamed back.
The reply is a small JavaScript program inside a ```js fence. The client runs it in V8 with
`clicky-draw-engine.js` to draw on top of the user's screen and to speak lines with `say(...)`.
The original server-side system prompt is not available, so we must write our own.
`heyclicky/docs/worker-api.md` describes the transport (read section 3.1 first).

Engine files (read-only, from the installed app):
`C:\Users\Louaï\AppData\Local\HeyClickyApp\current\Assets\Engine\`
- `clicky-draw-engine.js` (main engine, ~260 KB), `clicky-draw-pieces.js`, `clicky-draw-native.js`,
  `clicky-three-parts.js` (3D parts), `clicky-three.js` (bundled three.js, skip it).
- In C#: `HeyClicky.Drawing/HeyClicky/Drawing/Engine/NativeEngine.cs` (contains a `WarmUpProgram`
  sample and the host shim), `HeyClicky.Core/HeyClicky/Core/Brain/ProgramText.cs` (how the client
  extracts code and `say` lines), `HeyClicky.Core/HeyClicky/Core/Voice/CompanionSession.cs`.

**Rules**
- Read-only. Write only two new files: `heyclicky/docs/draw-api.md` and `heyclicky/server/brain-prompt.md`.
- Every function, argument and option you document must come from the engine source — cite
  `file:line` (or a search string, for the minified parts). Mark anything inferred as "inferred".
- No network calls.

**1. `heyclicky/docs/draw-api.md`** — the reference of what a program can call:
- Every global function exposed to programs (e.g. `step`, `say`, `ring`, `circle`, `ink`, `paper`,
  `graph`, `sticky`, `tag`, `highlight`, 3D `scene3d`…): signature, argument meaning and units
  (screen pixels? canvas coordinates? how the canvas maps to the screenshot), options object keys and
  accepted values (colour names like 'butter', 'sky', 'mint', tones…), return values (e.g.
  `paper()` returns `{x, y, w, h}`; `graph()` returns an object with `.plot`).
- How timing works (`step(n)`, sequencing, what `say` does, how speech syncs with drawing).
- Limits: forbidden constructs, errors the engine throws, max sizes.
- 3 to 5 complete example programs taken or adapted from the source (the `WarmUpProgram`, tests or
  demos in the engine), each with a one-line description.

**2. `heyclicky/server/brain-prompt.md`** — a system prompt (in English) for an OpenAI-compatible chat
model, which receives the user's words + a screenshot and must reply following the format the client
expects:
- Role: a friendly on-screen tutor/assistant that points at, explains and sketches over what is on the
  user's screen; replies in the user's language (often French).
- Output contract: exactly what the client parses (```js fence, `say(...)` lines, anything allowed
  outside the fence), concise spoken lines, coordinates relative to the screenshot size given in the
  request (`turn.screenshot.widthInPixels/heightInPixels` and the canvas `w`/`h`).
- A compact API cheat-sheet (the most useful 15–25 functions only) and 3 few-shot examples
  (question → program).
- Keep it under ~2,500 words so it fits small models (Llama 4 on Groq).

End `draw-api.md` with an "Open questions" list.
