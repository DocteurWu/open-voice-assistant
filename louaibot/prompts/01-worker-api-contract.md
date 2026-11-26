# Prompt 01 — Map the HeyClicky worker API from the decompiled client

You are working in a C# .NET 9 codebase that was decompiled from the Windows app "HeyClicky"
(repo: `C:\Users\Louaï\.gemini\antigravity\scratch\HeyClicky-OpenSource`, or the copy you were given).
The app talks to a backend called the "worker" (base URL `ClickyEndpoints.WorkerBaseUrl`, built
by `ClickyHttp.WorkerUrl(path)` in `HeyClicky.Core/HeyClicky/Core/Net/ClickyHttp.cs`) and to
Supabase for sign-in. We are writing a LOCAL replacement of that backend that uses the user's own
OpenAI / Deepgram API keys, so we need an exact contract of every call the client makes.

**Rules**
- Read-only: do not modify any existing file. Your only output is ONE new file:
  `heyclicky/docs/worker-api.md`.
- Everything you write must come from the code. Cite `file:line` for each fact. When the code does
  not tell you something (e.g. a field the client never reads), say "unknown" — never guess.
- Do not contact any network service.

**What to cover**

1. Inventory: every HTTP/WebSocket call to the worker or Supabase. Search at least for
   `WorkerUrl(`, `WorkerBaseUrl`, `SupabaseUrl`, `HttpMethod.`, `ClientWebSocket`, `/v2/`,
   `/brain/`, `/agent/`, `/chat`, `/auth/`, `/rest/v1/`. Known routes include `/brain/turn`,
   `/brain/compact`, `/brain/session-end`, `/brain/prewarm`, `/agent/realtime/session`,
   `/v2/dictation/deepgram-token`, `/v2/dictation/transcribe`, `/v2/dictation/cleanup`, `/chat`,
   plus whatever `WorkerClient.cs` and `AgentBackendClient.cs` call through a `path` variable —
   resolve every caller of those helpers to list the actual paths.
2. For each route: method, path + query parameters, request headers (auth bearer: which token,
   identity headers from `ClientIdentity`), request body (every JSON field with type, from the
   serializer code / `CoreJsonContext` types), gzip behaviour (`BrainRequestCompression`),
   response format (JSON vs SSE vs plain text), every response field the client READS (with type
   and what it does with it), status codes it handles specially (401, 402 paywall, 429…), and
   retries/timeouts.
3. `/brain/turn` in depth (most important): `BrainClient.cs`, `BrainSession.cs`,
   `BrainSseParser.cs`, `CompanionSession.cs` and what they call. Document the SSE event names,
   each event's payload, the order the client expects, and how the "drawing program"
   (the code fed to `clicky-draw-engine.js` via `NativeEngine.feed`) and the spoken text reach the
   client. Include one complete example request and the minimal SSE response that would make the
   client draw a circle and say one sentence.
4. Voice: what `/agent/realtime/session` must return for `RealtimeMouth.cs` (it then connects to
   `wss://api.openai.com/v1/realtime`), and what `/v2/dictation/deepgram-token` must return for
   `DeepgramTranscriber.cs` (it then connects to `wss://api.deepgram.com/v1/listen`). Note which
   session.update / config fields the client sends itself.
5. Agent runtime: how `CodexHomeManager.cs` / `AgentService.cs` configure Codex
   (`model_providers.clicky`, `base_url`, `OPENAI_API_KEY`, headers): which worker path Codex calls
   and whether it is a plain OpenAI Responses API proxy.
6. Account & billing: Supabase auth flow (`SupabaseAuthService.cs`, deep links), plan/usage
   endpoints (`PlanSnapshot`, `BillingStateService`, `WorkerClient`), and the minimal responses
   for the app to consider the user signed in with a working plan.
7. Endpoint overrides: how `endpoints.json` and `HEYCLICKY_*` environment variables are read
   (file path, field names, precedence).

**Output format** of `heyclicky/docs/worker-api.md`: a summary table of all routes first
(method, path, transport, caller file, needed for MVP yes/no), then one section per route as
described above, then an "Open questions" list.
