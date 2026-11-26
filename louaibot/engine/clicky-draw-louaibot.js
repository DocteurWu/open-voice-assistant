// HeyClicky's own pieces, appended to clicky-draw-pieces.js by NativeEngine and run in the same `with (api)` scope.
// They spare the model the coordinate arithmetic of the usual pictures, which it got wrong or skipped.
// Taught to the model in heyclicky/server/brain-prompt.md: keep the two in sync.
//
// All take an area: what paper() returns, or [x, y, w, h]. With {later: true} a piece only lays itself out and
// show(i) draws part i (or everything left, with no argument), so each part can come with its own say().

const __lbArea = a => Array.isArray(a) ? {x: a[0], y: a[1], w: a[2], h: a[3]} : {x: a.x, y: a.y, w: a.w, h: a.h}
// Data is set in the system font ('ui'): in the handwriting a small 96 reads as %, and an M as an H.
const __lbWords = (x, y, str, o = {}) => text(x, y, String(str), Object.assign({style: 'ui', size: 15, tone: 'ink', place: false}, o))
const __lbNum = v => { const r = Math.round(v * 100) / 100; return String(r).replace('.', ',') }
const __lbShow = (count, draw, later) => {
  const done = new Set()
  const show = i => {
    for (const k of i == null ? range(count) : [i]) {
      if (k >= 0 && k < count && !done.has(k)) { done.add(k); draw(k) }
    }
  }
  if (!later) show()
  return show
}
// A round top for an axis: 1, 2, 2.5, 5 or 10 times a power of ten.
const __lbNice = v => {
  if (!(v > 0)) return 1
  const p = pow(10, floor(log10(v))), n = v / p
  return (n <= 1 ? 1 : n <= 2 ? 2 : n <= 2.5 ? 2.5 : n <= 5 ? 5 : 10) * p
}

// clear(): the name models reach for; the engine's is startOver().
const clear = () => startOver()

// callout(px, py, x, y, words, {tone, anchor}): names a part of a drawing from outside it: a thin line from the part at
// (px, py) to the words at (x, y), on the side the line arrives from.
const callout = (px, py, x, y, words, o = {}) => {
  const tn = o.tone || 'ink', right = x >= px, near = right ? x - 6 : x + 6
  line([[px, py], [near, y]], {tone: tn === 'ink' ? 'grey' : tn, size: 1.5, smooth: false})
  dot(px, py, 3, {tone: tn === 'ink' ? 'grey' : tn})
  __lbWords(x, y + 5, words, {anchor: o.anchor || (right ? 'start' : 'end'), tone: tn, size: o.size || 17})
  return [x, y]
}

// bars(area, [[label, value, tone?], ...], {unit, mark, tone, horizontal, max, later}): a bar chart with its value on
// each bar. One colour by default; mark (an index or a label) picks out one bar in coral. Goes horizontal by itself
// when the labels would not fit under the bars. Returns {bars: [{x, y, w, h, cx, cy}], show}.
const bars = (area, rows, o = {}) => {
  const A = __lbArea(area), R = (Array.isArray(rows) ? rows : []).map(r => Array.isArray(r) ? {label: String(r[0]), value: +r[1] || 0, tone: r[2]} : {label: String(r.label), value: +r.value || 0, tone: r.tone})
  const unit = o.unit || '', n = max(1, R.length), hi = o.max != null ? o.max : __lbNice(max(0, ...R.map(r => r.value))), lo = min(0, ...R.map(r => r.value))
  const lo2 = lo < 0 ? -__lbNice(-lo) : 0, span = (hi - lo2) || 1, longest = max(1, ...R.map(r => r.label.length))
  const horizontal = o.horizontal != null ? o.horizontal : longest * 7.6 > (A.w - 50) / n * 0.95
  const isMark = (r, i) => o.mark === i || o.mark === r.label
  const toneOf = (r, i) => isMark(r, i) ? 'coral' : r.tone || o.tone || 'sky'
  const say_ = v => __lbNum(v) + unit
  const boxes = []
  if (horizontal) {
    const left = A.x + min(A.w * 0.4, longest * 7.6 + 14), right = A.x + A.w - 58, top = A.y + 8, bottom = A.y + A.h - 8
    const X = v => left + (v - lo2) / span * (right - left), pitch = (bottom - top) / n, bh = min(46, pitch * 0.66)
    R.forEach((r, i) => { const y = top + pitch * i + (pitch - bh) / 2, a = X(min(0, r.value)), b = X(max(0, r.value)); boxes.push({x: a, y, w: max(2, b - a), h: bh, cx: (a + b) / 2, cy: y + bh / 2}) })
    line([[X(0), top], [X(0), bottom]], {tone: 'grey', size: 1.6, smooth: false})
    const show = __lbShow(R.length, i => {
      const r = R[i], b = boxes[i], c = toneOf(r, i)
      rect(b.x, b.y, b.w, b.h, {fill: c, fillAlpha: 0.75, tone: c, size: 2, r: 4})
      __lbWords(left - 10, b.cy + 5, r.label, {anchor: 'end', tone: isMark(r, i) ? 'ink' : 'grey'})
      __lbWords(b.x + b.w + 8, b.cy + 5, say_(r.value), {weight: 600})
    }, o.later)
    return {bars: boxes, show}
  }
  const left = A.x + 44, right = A.x + A.w - 6, top = A.y + 26, bottom = A.y + A.h - 34
  const Y = v => bottom - (v - lo2) / span * (bottom - top), pitch = (right - left) / n, bw = min(96, pitch * 0.62)
  for (const t of range(5).map(k => lo2 + span * k / 4)) {
    line([[left, Y(t)], [right, Y(t)]], {tone: 'grey', size: 1.2, alpha: t === 0 ? 1 : 0.3, smooth: false})
    __lbWords(left - 8, Y(t) + 5, __lbNum(t), {anchor: 'end', size: 13, tone: 'grey'})
  }
  R.forEach((r, i) => { const x = left + pitch * i + (pitch - bw) / 2, a = Y(max(0, r.value)), b = Y(min(0, r.value)); boxes.push({x, y: a, w: bw, h: max(2, b - a), cx: x + bw / 2, cy: (a + b) / 2}) })
  const show = __lbShow(R.length, i => {
    const r = R[i], b = boxes[i], c = toneOf(r, i)
    rect(b.x, b.y, b.w, b.h, {fill: c, fillAlpha: 0.75, tone: c, size: 2, r: 4})
    __lbWords(b.cx, b.y - 8, say_(r.value), {anchor: 'middle', weight: 600, size: 16})
    __lbWords(b.cx, bottom + 22, r.label, {anchor: 'middle', tone: isMark(r, i) ? 'ink' : 'grey', fit: [pitch - 4, 20]})
  }, o.later)
  return {bars: boxes, show}
}

// pie(area, [[label, value, tone?], ...], {donut, center, later}): shares of a whole, biggest first as given, each named
// outside with its percentage. donut: true opens the middle, and center writes a few words in it. Returns {slices, show}.
const pie = (area, rows, o = {}) => {
  const A = __lbArea(area), R = (Array.isArray(rows) ? rows : []).map(r => Array.isArray(r) ? {label: String(r[0]), value: max(0, +r[1] || 0), tone: r[2]} : {label: String(r.label), value: max(0, +r.value || 0), tone: r.tone})
  const total = R.reduce((s, r) => s + r.value, 0) || 1, cycle = ['sky', 'coral', 'mint', 'lilac', 'butter', 'peach', 'violet', 'leaf']
  // A long name must not shrink the pie to a dot: its room is capped, and the words are fitted to it below.
  const longest = max(4, ...R.map(r => r.label.length + 6)), room = min(longest * 7.4 + 22, A.w * 0.3)
  const rad = max(40, min((A.w - 2 * room) / 2 - 26, (A.h - 24) / 2)), cx = A.x + A.w / 2, cy = A.y + A.h / 2, inner = o.donut ? rad * 0.56 : 0
  let at = -PI / 2
  const slices = R.map((r, i) => { const a = at, b = at + r.value / total * 2 * PI; at = b; return {label: r.label, value: r.value, share: r.value / total, tone: r.tone || cycle[i % cycle.length], a, b, mid: (a + b) / 2} })
  // Labels sit beside their slice; on each side they are pushed apart so small slices do not collide.
  const spots = slices.map(s => ({s, right: cos(s.mid) >= 0, y: cy + sin(s.mid) * (rad + 18)}))
  for (const right of [true, false]) {
    const side = spots.filter(p => p.right === right).sort((p, q) => p.y - q.y)
    side.forEach((p, k) => { if (k && p.y < side[k - 1].y + 22) p.y = side[k - 1].y + 22 })
    const over = side.length ? side[side.length - 1].y - (A.y + A.h - 4) : 0
    if (over > 0) side.forEach(p => { p.y -= over })
  }
  const show = __lbShow(slices.length, i => {
    const s = slices[i], steps = max(2, ceil((s.b - s.a) / 0.09)), outer = range(steps + 1).map(k => polar(cx, cy, rad, s.a + (s.b - s.a) * k / steps))
    const ring_ = inner ? range(steps + 1).map(k => polar(cx, cy, inner, s.b - (s.b - s.a) * k / steps)) : [[cx, cy]]
    poly(outer.concat(ring_), {fill: s.tone, fillAlpha: 0.85, tone: 'white', size: 2})
    const p = spots[i], e = polar(cx, cy, rad + 3, s.mid), tx = p.right ? cx + rad + 26 : cx - rad - 26
    line([e, [tx - (p.right ? 6 : -6), p.y - 5]], {tone: 'grey', size: 1.2, smooth: false})
    __lbWords(tx, p.y, `${s.label} ${Math.round(s.share * 100)} %`, {anchor: p.right ? 'start' : 'end', fit: [max(60, p.right ? A.x + A.w - tx : tx - A.x), 40]})
  }, o.later)
  if (o.center && inner) __lbWords(cx, cy + 6, o.center, {anchor: 'middle', weight: 600, size: 17, fit: [inner * 1.7, inner]})
  return {slices, show}
}

// flow(area, columns, {links, down, later}): boxes joined by arrows, laid out for you. columns: [['Image'], ['Vue 1', 'Vue 2'], ...],
// a box being words or {id, text, tone}. Arrows join neighbouring columns by themselves; links: [[fromId, toId, words?], ...]
// gives them yourself (an id is the words of the box, or 'column.row' such as '1.0'), and links: false leaves them out.
// down: true stacks the columns from top to bottom. Returns {node(id) -> {x, y, w, h, cx, cy}, link(a, b, o), show}.
const flow = (area, columns, o = {}) => {
  const A = __lbArea(area), cols = (Array.isArray(columns) ? columns : []).map(c => Array.isArray(c) ? c : [c]), n = max(1, cols.length)
  const cycle = ['sky', 'lilac', 'mint', 'peach', 'butter', 'pink'], down = !!o.down, along = down ? A.h : A.w, across = down ? A.w : A.h
  const gap = min(70, max(30, along / n * 0.3)), len = min(down ? 70 : 190, (along - gap * (n - 1)) / n), used = len * n + gap * (n - 1)
  const nodes = [], byId = {}
  cols.forEach((col, c) => col.forEach((item, r) => {
    const v = item && typeof item === 'object' ? item : {text: String(item)}, m = col.length
    const size = min(down ? 170 : 74, (across - 14 * (m - 1)) / m), block = size * m + 14 * (m - 1)
    const a = (along - used) / 2 + c * (len + gap), b = (across - block) / 2 + r * (size + 14)
    const box = down ? {x: A.x + b, y: A.y + a, w: size, h: len} : {x: A.x + a, y: A.y + b, w: len, h: size}
    const node = Object.assign(box, {c, r, text: String(v.text != null ? v.text : v.id), tone: v.tone || o.tone || cycle[c % cycle.length], cx: box.x + box.w / 2, cy: box.y + box.h / 2})
    nodes.push(node)
    if (v.id != null) byId[v.id] = node
    if (!(node.text in byId)) byId[node.text] = node
    byId[`${c}.${r}`] = node
  }))
  const node = id => byId[id]
  // Where the straight line from one box's centre to another's leaves the box.
  const edge = (b, to) => {
    const dx = to[0] - b.cx, dy = to[1] - b.cy, k = min(dx ? (b.w / 2 + 3) / abs(dx) : 1e9, dy ? (b.h / 2 + 3) / abs(dy) : 1e9)
    return [b.cx + dx * k, b.cy + dy * k]
  }
  const link = (a, b, lo = {}) => {
    const p = typeof a === 'object' ? a : node(a), q = typeof b === 'object' ? b : node(b)
    if (!p || !q) return null
    // A box stands in the way of a link that skips a column: go around it, past the outer side of the row.
    const skips = p.r === q.r && abs(p.c - q.c) > 1 && cols[p.c].length === cols[q.c].length
    if (skips) {
      const pts = down
        ? [[p.x + p.w + 3, p.cy], [p.x + p.w + 26, p.cy], [q.x + q.w + 26, q.cy], [q.x + q.w + 3, q.cy]]
        : [[p.cx, p.y + p.h + 3], [p.cx, p.y + p.h + 24], [q.cx, q.y + q.h + 24], [q.cx, q.y + q.h + 3]]
      arrow(pts, {tone: lo.tone || 'grey', size: lo.size || 2, head: 8, dash: lo.dash, smooth: false})
      if (lo.label) __lbWords(down ? p.x + p.w + 32 : (p.cx + q.cx) / 2, down ? (p.cy + q.cy) / 2 : p.y + p.h + 40, lo.label, {anchor: down ? 'start' : 'middle', size: 13, tone: 'grey'})
      return pts
    }
    const from = edge(p, [q.cx, q.cy]), to = edge(q, [p.cx, p.cy])
    arrow([from, to], {tone: lo.tone || 'grey', size: lo.size || 2, head: 8, dash: lo.dash})
    if (lo.label) __lbWords((from[0] + to[0]) / 2, (from[1] + to[1]) / 2 - 8, lo.label, {anchor: 'middle', size: 13, tone: 'grey'})
    return [from, to]
  }
  const pairs = []
  if (Array.isArray(o.links)) for (const l of o.links) pairs.push([node(l[0]), node(l[1]), l[2]])
  else if (o.links !== false) cols.forEach((col, c) => {
    if (c === cols.length - 1) return
    const here = nodes.filter(k => k.c === c), there = nodes.filter(k => k.c === c + 1)
    if (here.length === there.length) here.forEach((k, i) => pairs.push([k, there[i]]))
    else if (here.length === 1) there.forEach(k => pairs.push([here[0], k]))
    else if (there.length === 1) here.forEach(k => pairs.push([k, there[0]]))
    else there.forEach((k, i) => pairs.push([here[Math.round(i * (here.length - 1) / (there.length - 1 || 1))], k]))
  })
  const show = __lbShow(cols.length, c => {
    for (const k of nodes.filter(k => k.c === c)) {
      rect(k.x, k.y, k.w, k.h, {fill: k.tone, fillAlpha: 0.35, tone: k.tone, size: 2.5, r: 10})
      __lbWords(k.cx, k.cy + 6, k.text, {anchor: 'middle', size: 17, fit: [k.w - 14, k.h - 8]})
    }
    for (const [p, q, words] of pairs) if (p && q && q.c === c && p.c !== c) link(p, q, {label: words})
    for (const [p, q, words] of pairs) if (p && q && p.c === c && q.c < c) link(p, q, {label: words})
  }, o.later)
  return {node, nodes, link, show}
}

// table(area, rows, {mark, later}): a clean table; the first row is the header. Number columns line up on the right.
// mark: [row, column] (or a list of them) tints those cells; row 0 is the header.
// Returns {cell(r, c) -> {x, y, w, h}, mark(r, c, tone), markRow(r, tone), markColumn(c, tone), show}.
const table = (area, rows, o = {}) => {
  const A = __lbArea(area), R = (Array.isArray(rows) ? rows : []).map(r => (Array.isArray(r) ? r : [r]).map(c => c == null ? '' : String(c)))
  const nc = max(1, ...R.map(r => r.length)), nr = max(1, R.length), rowH = min(o.rowH || 56, A.h / nr)
  const wants = range(nc).map(c => max(4, ...R.map(r => (r[c] || '').length))), sum = wants.reduce((s, v) => s + v, 0)
  const widths = wants.map(v => v / sum * A.w), lefts = widths.map((_, c) => A.x + widths.slice(0, c).reduce((s, v) => s + v, 0))
  const numeric = range(nc).map(c => { const body = R.slice(1).map(r => r[c] || ''); return body.length > 0 && body.every(s => /^[-+~≈]?\s*[\d\s.,]+\s*[%€$kKMG]*$/.test(s)) })
  const cell = (r, c) => ({x: lefts[c], y: A.y + r * rowH, w: widths[c], h: rowH})
  const mark = (r, c, tone = 'butter') => { const b = cell(r, c); return rect(b.x + 2, b.y + 3, b.w - 4, b.h - 6, {fill: tone, fillAlpha: 0.4, tone, size: 1.5, r: 5}) }
  const span_ = (x, y, w, h, tone = 'butter') => rect(x + 2, y + 3, w - 4, h - 6, {fill: tone, fillAlpha: 0.3, tone, size: 1.5, r: 5})
  const markRow = (r, tone) => span_(A.x, A.y + r * rowH, A.w, rowH, tone)
  // The header stays out of a marked column: it has its own band.
  const markColumn = (c, tone) => span_(lefts[c], A.y + rowH, widths[c], rowH * (nr - 1), tone)
  const marks = Array.isArray(o.mark) ? (Array.isArray(o.mark[0]) ? o.mark : [o.mark]) : []
  const show = __lbShow(R.length, r => {
    if (r === 0) rect(A.x, A.y, A.w, rowH, {fill: 'grey', fillAlpha: 0.14, tone: 'grey', size: 1, r: 6})
    for (const m of marks) if (m[0] === r) mark(m[0], m[1])
    R[r].forEach((words, c) => {
      const b = cell(r, c), right = numeric[c]
      __lbWords(right ? b.x + b.w - 10 : b.x + 10, b.y + b.h / 2 + 5, words, {anchor: right ? 'end' : 'start', weight: r === 0 ? 600 : null, tone: r === 0 ? 'ink' : o.tone || 'ink', size: 17, fit: [b.w - 16, b.h - 4]})
    })
    if (r < R.length - 1) line([[A.x, A.y + (r + 1) * rowH], [A.x + A.w, A.y + (r + 1) * rowH]], {tone: 'grey', size: 1, alpha: 0.35, smooth: false})
  }, o.later)
  // A row never appears without the header it depends on (models start their show() at 1).
  return {cell, mark, markRow, markColumn, show: i => { if (i != null) show(0); show(i) }}
}
