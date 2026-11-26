# HeyClicky Drawing Engine API Reference (`clicky-draw-engine`)

> **Decompiled Client & Engine Inspection Documentation**  
> Engine sources: `C:\Users\Louaï\AppData\Local\HeyClickyApp\current\Assets\Engine\`  
> - `clicky-draw-engine.js` (main runtime & 3D stages)  
> - `clicky-draw-pieces.js` (cards, paper, pins, highlights, labels)  
> - `clicky-draw-native.js` (host bridge & DOM/timer shim)  
> - `clicky-three-parts.js` (three.js part recipes)  
> C# host sources: `HeyClicky.Drawing/HeyClicky/Drawing/Engine/NativeEngine.cs`, `HeyClicky.Core/HeyClicky/Core/Brain/ProgramText.cs`

---

## 1. Execution Model, Coordinate Space & Timing

### 1.1 Coordinate Space & Units
- **Coordinate Space**: The drawing canvas is a transparent overlay directly over the user's screen display (`NativeEngine.cs:339`, `ScreenDrawingCanvas.cs`).
- **Units**: Pixels ($px$). All coordinates $(x, y)$, dimensions $(w, h)$, and radii $(r)$ map 1:1 to the screen pixels of the monitor where the drawing takes place.
- **Canvas Dimensions**: The execution environment provides `W` and `H` as global constants representing canvas pixel width and height (`clicky-draw-engine.js:274`). These match `turn.screenshot.widthInPixels` and `turn.screenshot.heightInPixels` passed in `/brain/turn` (`CompanionSession.cs:2969-2970`).
- **Origin**: Top-left corner `[0, 0]` is at the top-left of the display area.

### 1.2 Execution Sandbox
- Programs run inside a V8 JavaScript environment (`NativeEngine.cs:145`) scoped via `with (api) { ... }` (`clicky-draw-engine.js:1057, 1089`).
- **Incremental Streaming Execution**: As text chunks arrive over `/brain/turn` SSE, the engine executes newly completed statements incrementally in a persistent generator loop (`clicky-draw-engine.js:1089`).

### 1.3 Timing, Sequencing & Speech Synchronization
- **`step(n)`**: Declares the logical phase or beat $n$ ($1, 2, 3\dots$) of an explanation (`clicky-draw-engine.js:283`).
- **`say(str)`**: Enqueues a spoken sentence. It registers a speech cue associated with the current step (`clicky-draw-engine.js:283`).
- **Speech-Paced Revealing**:
  - In `clicky-draw-engine.js:1412-1413`: *"Each say() line owns the strokes that follow it (up to the next say()). Strokes in a step that come before the step's first say() belong to that say(); a step with no say() joins the line before it."*
  - The drawing engine holds marks until the client starts narrating the line (`RealtimeMouth.SpeakLine`). As audio plays, the corresponding marks are progressively drawn on screen (`clicky-draw-engine.js:1412, 3204`).
- **First Say Literal Optimization**: The C# client scans code ahead of full execution with `ProgramText.FirstSayLiteral(code)` (`ProgramText.cs:212`, `CompanionSession.cs:328`) to start audio generation in `RealtimeMouth` before the first mark is even laid down.

### 1.4 Limits & Engine Constraints
- **Mark Limit**: Maximum 2,000 marks per program (`clicky-draw-engine.js:190, 264`). Throws `'too many marks (the limit is 2000)'`.
- **Time Limit**: Sandboxed jobs have a time limit of 1500 ms per chunk (`clicky-draw-engine.js:265, 1155`).
- **Forbidden Constructs**: No browser DOM (`window`, `document`, `navigator` do not exist or are restricted shims), no network access (`fetch`, `XMLHttpRequest` are absent).

---

## 2. Global API Function Reference

### 2.1 Pacing, Speech & Metadata

#### `step(n)`
- **File & Line**: `clicky-draw-engine.js:283`
- **Signature**: `step(n: number): void`
- **Purpose**: Advances the current execution beat to step `n`.

#### `say(text)`
- **File & Line**: `clicky-draw-engine.js:283`
- **Signature**: `say(text: string): void`
- **Purpose**: Emits a spoken narration sentence. The next visual marks drawn attach to this speech cue and animate while this sentence is spoken.

#### `seen(text)` / `noted(text)`
- **File & Line**: `clicky-draw-engine.js:286`
- **Signature**: `seen(text: string): void`, `noted(text: string): void`
- **Purpose**: No-op stubs in the engine. Used by the backend to log user context or habits; draws nothing and says nothing.

---

### 2.2 Screen Annotations & Pointers (The Real Screen)

#### `ring(x, y, w, h, label?, options?)`
- **File & Line**: `clicky-draw-pieces.js:231`
- **Signature**: `ring(x: number, y: number, w: number, h: number, name?: string, o?: { r?: number }): void`
- **Purpose**: Hand-drawn loop hugging a UI control, word, button, or icon on the user's screen.
- **Arguments**:
  - `x, y`: Top-left coordinates in screen pixels.
  - `w, h`: Width and height of target area.
  - `name`: Optional text string placed in an Aqua gel name pill beside the ring.
  - `o.r`: Optional corner radius override (defaults to auto pill/box radius, `clicky-draw-pieces.js:223-228`).

#### `point(x, y, label?)`
- **File & Line**: `clicky-draw-pieces.js:190`
- **Signature**: `point(x: number, y: number, name?: string): void`
- **Purpose**: Draws a small ring with an ink center dot precisely at `[x, y]`, accompanied by a label pill.

#### `target(x, y, w, h, label?)` or `target(x, y, r, label?)`
- **File & Line**: `clicky-draw-pieces.js:208`
- **Signature**: `target(x: number, y: number, w: number, h: number, name?: string): void`
- **Purpose**: Dashed outline box around an interactive control indicating a click target.

#### `frame(x, y, w, h, label?, options?)`
- **File & Line**: `clicky-draw-pieces.js:210`
- **Signature**: `frame(x: number, y: number, w: number, h: number, name?: string, o?: { r?: number }): void`
- **Purpose**: Large selection frame with a 7% translucent wash fill and dashed outline around an area (e.g. sidebar, panel, window).

#### `highlight(x, y, w, h, options?)`
- **File & Line**: `clicky-draw-engine.js:300` & `clicky-draw-pieces.js:639`
- **Signature**: `highlight(x: number, y: number, w: number, h: number, o?: { tone?: string, fillAlpha?: number }): void`
- **Purpose**: Highlighter rectangle over text. Defaults to `'butter'` tone.

#### `ink(points, options?)`
- **File & Line**: `clicky-draw-pieces.js:238`
- **Signature**: `ink(pts: Array<[number, number]>, o?: { arrow?: boolean, curve?: boolean, label?: string, tone?: string, size?: number }): Mark`
- **Purpose**: Natural hand-drawn ink stroke through points.
- **Options**:
  - `arrow: true`: Appends a 16pt chevron arrowhead at the terminal point (`clicky-draw-pieces.js:241`).
  - `curve: true`: Renders smooth bezier spline instead of polyline.
  - `tone`: Color tone (default `INK` / `'#3380FF'`).
  - `label`: Attaches a pill label at the midpoint.

#### `write(x, y, text, options?)`
- **File & Line**: `clicky-draw-pieces.js:247`
- **Signature**: `write(x: number, y: number, str: string, o?: { size?: number, tone?: string, anchor?: 'start'|'middle'|'end' }): void`
- **Purpose**: Freehand handwritten text on the screen using Patrick Hand font.

#### `label(x, y, text, options?)` / `tag(x, y, text)`
- **File & Line**: `clicky-draw-pieces.js:148, 540`
- **Signature**: `label(x: number, y: number, str: string, o?: { size?: number, anchor?: 'start'|'middle' }): [number, number, number, number]`
- **Purpose**: Aqua gel capsule pill containing system UI font text. Returns `[x, y, w, h]` box of the pill.

#### `num(x, y, n, options?)`
- **File & Line**: `clicky-draw-pieces.js:251`
- **Signature**: `num(x: number, y: number, n: number, o?: { r?: number }): void`
- **Purpose**: Numbered gel disc badge (e.g. `1`, `2`, `3`) indicating sequential steps.

---

### 2.3 Paper Cards & Container Windows

#### `paper(x, y, w, h, options?)`
- **File & Line**: `clicky-draw-pieces.js:822`
- **Signature**: `paper(x: number, y: number, w: number, h: number, o?: { title?: string, heading?: string, subtitle?: string, board?: 'grid'|'dots'|'plain', grid?: boolean }): { x: number, y: number, w: number, h: number }`
- **Purpose**: Renders a floating window card with title bar, window buttons, drop shadow, and board surface.
- **Options**:
  - `title`: Title bar text.
  - `heading`: Large title text placed inside at top-left.
  - `subtitle`: Secondary grey subtitle text under heading.
  - `board`: Surface texture (`'grid'` by default, `'dots'`, or `'plain'`).
- **Return Value**: Returns `{ x, y, w, h }` defining the usable content area *below* the heading and padding. All child drawings should position relative to this returned object (`clicky-draw-pieces.js:839`).

#### `sticky(x, y, text, color?, options?)`
- **File & Line**: `clicky-draw-pieces.js:570`
- **Signature**: `sticky(x: number, y: number, str: string, color?: string, o?: { size?: number, tilt?: number, textSize?: number }): void`
- **Purpose**: Post-it sticky note with a translucent piece of tape at the top, angled slightly askew with soft drop shadow.
- **Colors**: `'butter'` (default), `'mint'`, `'peach'`, `'lilac'`, `'sky'`, `'white'`, `'news'`.
- **Options**: `size` (default 170 px), `tilt` (default -2 deg), `textSize` (default 22 px).

#### `clipping(x, y, w, title, body, source?, options?)`
- **File & Line**: `clicky-draw-pieces.js:795`
- **Signature**: `clipping(x: number, y: number, w: number, title: string, body: string, source?: string, o?: { h?: number }): void`
- **Purpose**: News clipping card with source attribution in title bar and formatted body text.

#### `receipt(x, y, title, items, options?)`
- **File & Line**: `clicky-draw-pieces.js:787`
- **Signature**: `receipt(x: number, y: number, title: string, items?: string[], o?: { w?: number, title?: string }): void`
- **Purpose**: Numbered vertical receipt card for displaying itemized lists or summaries.

#### `legend(x, y, items, options?)`
- **File & Line**: `clicky-draw-pieces.js:804`
- **Signature**: `legend(x: number, y: number, items: Array<[string, string]>, o?: { size?: number }): number`
- **Purpose**: Chart legend row consisting of colored dots and labels. Returns total width consumed.

---

### 2.4 Data Plotting (`graph`)

#### `graph(gx, gy, gw, gh, options?)`
- **File & Line**: `clicky-draw-engine.js:835`
- **Signature**: `graph(gx: number, gy: number, gw: number, gh: number, o?: GraphOptions): GraphInstance`
- **Options**:
  - `x`: `[min, max]` domain range (default `[0, 10]`).
  - `y`: `[min, max]` range (default `[0, 10]`).
  - `ticks`: `true` or `xTicks`, `yTicks` for tick marks.
  - `grid: true`: Draws faint background grid lines.
  - `xLabel`, `yLabel`: Axis title labels.
  - `tone`: Axis ink tone (default `'ink'`).
- **Graph Object Methods**:
  - `g.plot(fnOrData, options)`: Plots a function `u => f(u)` or an array of data points `[[x1, y1], [x2, y2], ...]`.
    - Options: `{ tone: 'sky', size: 3, label: 'Growth', straight: false, smooth: true }`.
    - Returns: Series object with `{ data, pts, start, end, mid, y, at }`.
  - `g.line(p1, p2, options)`: Straight line segment between data coordinates.
  - `g.shift(series, dx, dy, options)`: Clones a series shifted by `(dx, dy)` in data space, drawing an arrow indicating the shift.
  - `g.cross(s1, s2)`: Calculates intersection point between two curves.

---

### 2.5 3D Stage & Studio Figures

#### `scene3d(x, y, w, h, buildCallback, options?)`
- **File & Line**: `clicky-draw-engine.js:433`
- **Signature**: `scene3d(x: number, y: number, w: number, h: number, build: (stage: Stage) => void, o?: CameraOptions): Stage`
- **Purpose**: Illustrated 3D stage rendered via Metal/Direct3D among 2D marks.
- **Stage Primitives**: `stage.sphere(op)`, `stage.box(op)`, `stage.cylinder(op)`, `stage.cone(op)`, `stage.torus(op)`, `stage.ring(op)`, `stage.capsule(op)`, `stage.tube(pts, op)`, `stage.lathe(profile, op)`, `stage.extrude(svgPath, op)`.
- **Part Animations**:
  - `part.spin({ axis: [0, 1, 0], period: 6 })`
  - `part.bob({ amount: 0.1, period: 3 })`
  - `part.orbit({ center: [0, 0, 0], period: 8 })`
  - `part.pulse({ amount: 0.08, period: 1 })`
  - `part.path([[x,y,z], ...], { once: true, period: 5 })`
- **Stage Labels**: `stage.label(pointOrPart, "Label text", { side: 'right', tone: 'sky' })`.

#### `figure(x, y, w, h, options?)`
- **File & Line**: `clicky-draw-engine.js:536`
- **Signature**: `figure(x: number, y: number, w: number, h: number, o?: { tilt?: number, spin?: number, fov?: number }): Figure`
- **Purpose**: Studio-lit 3D model built statement by statement (`three-metal`).
- **Part Creators**: `f.box(...)`, `f.cyl(...)`, `f.sphere(...)`, `f.tube(...)`, `f.gear(...)`, `f.pipe(...)`, `f.spring(...)`.
- **Per-Frame Animation**:
  ```js
  f.tick((t) => {
    crank.rot = [0, t * 120, 0];
    piston.pos = [0, Math.sin(t * 4) * 0.5, 0];
  });
  ```

---

### 2.6 Interactive Elements & Sound FX

#### `button(x, y, text, action)`
- **File & Line**: `clicky-draw-pieces.js:481`
- **Signature**: `button(x: number, y: number, str: string, action: ButtonAction): [number, number, number, number]`
- **Action Object**:
  - `{ open: "https://..." }`: Web link button (displays `↗`).
  - `{ copy: "text to copy" }`: Clipboard copy button.
  - `{ ask: "question prompt" }`: Clicking triggers a new question turn.

#### `sfx(name)`
- **File & Line**: `clicky-draw-pieces.js:529`
- **Signature**: `sfx(name: 'ding' | 'nope' | 'stamp' | 'tada' | 'sparkle' | 'whoosh' | 'boing'): void`
- **Purpose**: Triggers a sound effect timed to the next landing mark.

---

## 3. Palettes & Styling Tokens

### 3.1 Color Tones (`clicky-draw-engine.js:30-38`)
Programs reference named tones as strings:
| Tone Name | Hex Code | Visual Character | Typical Use |
| :--- | :--- | :--- | :--- |
| `ink` | `#30333A` | Soft near-black | Text, dark borders, main pen lines |
| `grey` | `#7E838D` | Neutral secondary grey | Subtitles, labels, axes, dimensions |
| `white` | `#FFFFFF` | Crisp pure white | Contrast text, card highlights |
| `butter` | `#FFD84D` | Warm golden yellow | Highlights, stickies, alerts |
| `sun` | `#FFB930` | Bright amber | Important markers, stars |
| `orange` | `#FF9A3C` | Vibrant orange | Warnings, accent lines |
| `peach` | `#FFB59A` | Soft warm peach | Diagrams, organs, fills |
| `coral` | `#F2706B` | Salmon coral | Intermediate emphasis |
| `red` | `#E5484D` | Strong error red | Errors, problems, stuck points |
| `pink` | `#F59AB5` | Soft rose | Annotations |
| `lilac` | `#A897F5` | Muted purple | Structure, components |
| `violet` | `#6E5BD8` | Deep purple | Accent cards |
| `sky` | `#5AA8F5` | Light bright blue | Primary arrows, callouts, graphs |
| `blue` | `#1F5FCC` | Classic rich blue | Primary indicators, links |
| `mint` | `#7ED6A0` | Fresh pastel green | Success, correct fixes, verified |
| `leaf` | `#3E9E5C` | Deep organic green | Nature, positive values |
| `brown` | `#A0673D` | Earthy brown | Mechanical, physical items |
| `tan` | `#D9A877` | Warm craft tan | Secondary cardboard fills |
| `cream` | `#FFF3D6` | Off-white warm cream | Card backgrounds |

### 3.2 Paper Backgrounds (`clicky-draw-pieces.js:28`)
Used in `sticky()` and card backgrounds:
- `'butter'`: `#FFE27A`
- `'mint'`: `#BFEFCF`
- `'peach'`: `#FFD0BC`
- `'lilac'`: `#D9D1FB`
- `'sky'`: `#CFE6FF`
- `'white'`: `#FAF5EA`
- `'news'`: `#F3EEE4`

### 3.3 3D Studio Materials (`clicky-draw-engine.js:527`)
`mat: 'steel' | 'alu' | 'copper' | 'brass' | 'gold' | 'iron' | 'rubber' | 'glass' | 'wood' | 'ceramic' | 'plastic' | 'matte' | 'metal' | 'glow'`

---

## 4. Complete Code Examples from Source

### Example 1: Engine Warm-Up (`NativeEngine.cs:84`)
*Tests basic geometry, annotations, card layout, graphs, and highlighter.*
```js
step(1); say('Warming up.');
ring(120, 60, 300, 44, 'search', {r: 22});
circle(220, 300, 60, {fill: 'butter', tone: 'orange'});
ink([[350, 170], [300, 190]], {arrow: true});

step(2); say('A card.');
const a = paper(620, 80, 420, 300, {title: 'Warm', heading: 'Warming up', subtitle: 'a card'});
const g = graph(a.x + 30, a.y + 10, a.w - 60, a.h - 60, {x: [0, 10], y: [0, 10], ticks: true});
g.plot([[0, 1], [5, 6], [10, 9]], {tone: 'sky'});
sticky(100, 420, 'Warm up the engine', 'mint');
tag(360, 150, 'warm');
highlight(120, 330, 260, 34);
```

### Example 2: Screen UI Guidance with Arrows & Click Target
*Points at an application button and outlines the section.*
```js
step(1); say("Let's configure your export settings.");
frame(450, 210, 380, 520, 'Export Panel', {r: 12});

step(2); say("Click on this dropdown menu first.");
ring(480, 290, 260, 38, 'Format Selector');
ink([[380, 310], [470, 310]], {arrow: true, tone: 'sky'});

step(3); say("Then hit the Export button down here.");
target(640, 680, 150, 40, 'Export Now');
```

### Example 3: Mathematical Graph on Paper Card
*Creates a card plotting both an exponential curve and a target threshold.*
```js
step(1); say("Here is the projected performance curve.");
const p = paper(100, 120, 500, 380, {
  title: 'Performance',
  heading: 'Latency vs Concurrency',
  subtitle: 'ms response time over worker count',
  board: 'grid'
});

const g = graph(p.x + 20, p.y + 10, p.w - 40, p.h - 40, {
  x: [0, 100],
  y: [0, 500],
  ticks: true,
  xLabel: 'Concurrency (users)',
  yLabel: 'Latency (ms)'
});

const curve1 = g.plot(x => 20 + 0.04 * Math.pow(x, 2), {tone: 'sky', label: 'Measured'});
const threshold = g.plot([[0, 250], [100, 250]], {tone: 'red', straight: true, label: 'SLA Limit'});
```

### Example 4: Animated 3D Mechanism (`figure`)
*Builds a two-part rotating mechanism with live per-frame tick animation.*
```js
step(1); say("Here is how the turbine mechanism rotates.");
const f = figure(700, 150, 420, 360, {tilt: 20, spin: 0.8});

const base = f.cyl({r: 1.2, h: 0.3, at: [0, -1, 0], mat: 'iron'});
const shaft = f.cyl({r: 0.2, h: 2.0, at: [0, 0, 0], mat: 'steel'});
const rotor = f.torus({r: 0.8, tube: 0.15, at: [0, 0.6, 0], mat: 'brass'});

f.tick((t) => {
  rotor.rot = [0, t * 180, 0];
  shaft.rot = [0, t * 180, 0];
});
```

---

## 5. Open Questions

1. **Native Metal / GPU Font Constraints on Windows**: `clicky-draw-engine.js` sets font families like `'Patrick Hand'` and `'Barlow'`. If these fonts are not installed in the Windows system font cache, Windows DirectWrite falls back to system fonts (`Segoe UI`).
2. **`image()` URL Resolving without Worker**: `image(x, y, w, h, {query: '...'})` relies on `PhotoLoader.cs` which calls `POST /image-search` on the worker. In a purely local setup, image search must return local or placeholder images to render correctly.
