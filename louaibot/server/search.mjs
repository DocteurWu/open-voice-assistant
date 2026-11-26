// Web and image search without a paid search API: Wikipedia and Wikimedia Commons (free, public).
// This is encyclopedic knowledge only, not a general web search; results say so.
const HEADERS = { "User-Agent": "HeyClicky/1.0 (local personal assistant)", Accept: "application/json" };
const LANGUAGES = ["fr", "en"];

const stripTags = (html) =>
  String(html ?? "")
    .replace(/<[^>]+>/g, "")
    .replace(/&quot;/g, '"')
    .replace(/&amp;/g, "&")
    .replace(/&#0?39;/g, "'");

async function getJson(url) {
  const response = await fetch(url, { headers: HEADERS, signal: AbortSignal.timeout(8000) });
  if (!response.ok) throw new Error(`HTTP ${response.status}`);
  return response.json();
}

export async function webSearch(query, count = 6) {
  const limit = Math.min(10, Math.max(1, Number(count) || 6));
  const pages = await Promise.all(
    LANGUAGES.map(async (lang) => {
      const url = `https://${lang}.wikipedia.org/w/api.php?action=query&list=search&format=json&utf8=1&srlimit=${limit}&srsearch=${encodeURIComponent(query)}`;
      const json = await getJson(url).catch(() => null);
      return (json?.query?.search ?? []).map((hit) => {
        const snippet = stripTags(hit.snippet);
        return {
          title: hit.title,
          url: `https://${lang}.wikipedia.org/wiki/${encodeURIComponent(hit.title.replace(/ /g, "_"))}`,
          description: snippet,
          age: hit.timestamp?.slice(0, 10),
          highlights: snippet ? [snippet] : [],
        };
      });
    })
  );
  // Alternate languages so neither crowds the other out.
  const results = [];
  for (let i = 0; results.length < limit && i < limit; i++) {
    for (const page of pages) if (page[i] && results.length < limit) results.push(page[i]);
  }
  return { query, source: "wikipedia", results };
}

// For the agent harness, which prints `text` as the tool result: it should know the limits.
export function asAgentText(search) {
  if (!search.results.length) return `No Wikipedia results for "${search.query}". This search only covers Wikipedia; try fetch_url on a known site.`;
  const list = search.results.map((r, i) => `[${i + 1}] ${r.title}\n    ${r.url}\n    ${r.description}`).join("\n");
  return `Results from Wikipedia only (this search does not cover the wider web; use fetch_url for known sites):\n${list}`;
}

export async function imageSearch(query, limit = 4) {
  const url =
    "https://commons.wikimedia.org/w/api.php?action=query&format=json&generator=search&gsrnamespace=6" +
    `&gsrlimit=${Math.min(20, Math.max(1, (Number(limit) || 4) * 3))}&gsrsearch=${encodeURIComponent(query)}` +
    "&prop=imageinfo&iiprop=url|mime&iiurlwidth=640";
  const json = await getJson(url);
  const pages = Object.values(json?.query?.pages ?? {}).sort((a, b) => (a.index ?? 0) - (b.index ?? 0));
  const images = [];
  for (const page of pages) {
    const info = page.imageinfo?.[0];
    if (!info || !/^image\/(jpeg|png)$/.test(info.mime ?? "")) continue;
    images.push({
      thumbnail_url: info.thumburl ?? info.url,
      full_url: info.url,
      source_url: info.descriptionurl,
      title: String(page.title ?? "").replace(/^File:/, ""),
    });
    if (images.length >= (Number(limit) || 4)) break;
  }
  return { images };
}
