# HeyClicky Worker & Supabase API Contract Specification

> **Source Code Analysis & Reverse Engineering Documentation**  
> Target: Local replacement backend for HeyClicky Windows Client (.NET 9 decompiled codebase).  
> Rule: All documented facts are cited with exact `file:line` references from the codebase. No network calls or guesses.

---

## 1. Route Inventory Summary Table

| Method | Path / Endpoint | Transport | Caller File | Needed for MVP? | Notes |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **POST** | `/brain/turn` | HTTP POST (SSE stream) | `HeyClicky.Core/HeyClicky/Core/Brain/BrainClient.cs:31` | **YES** | Primary conversational & drawing turn engine. Supports gzip. |
| **POST** | `/brain/compact` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Brain/BrainClient.cs:186` | **YES** | Compaction of conversation history when token limits are reached. |
| **POST** | `/brain/prewarm` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Brain/BrainSession.cs:297` | NO | Cache pre-warming on user hotkey/key-down. |
| **POST** | `/brain/session-end` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Brain/BrainSession.cs:435` | NO | Flushes session history & screenshot file cleanup on idle. |
| **POST** | `/brain/ears/transcribe` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Voice/CompanionSession.cs:1466` | **YES** (Fallback) | Fallback STT if Deepgram WebSocket fails. |
| **POST** | `/agent/realtime/session` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Voice/RealtimeMouth.cs:349` | **YES** | Mints OpenAI Realtime ephemeral client secret for TTS. |
| **POST** | `/v2/dictation/deepgram-token` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Voice/DeepgramTranscriber.cs:261` | **YES** | Mints Deepgram ephemeral access token for real-time STT. |
| **POST** | `/v2/dictation/transcribe` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Dictation/DictationTranscriptionClient.cs:125` | **YES** (Dictation) | Audio wav transcription for dictation mode. |
| **POST** | `/v2/dictation/cleanup` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Dictation/DictationTranscriptionClient.cs:144` | **YES** (Dictation) | Cleans up transcript with context (formatting, punctuation). |
| **POST** | `/chat` | HTTP POST (SSE stream) | `HeyClicky/HeyClicky/App/Onboarding/OnboardingDemoPointer.cs:110` | NO | Used in onboarding demo to point at screen items. |
| **GET** | `/me/plan` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:45` | **YES** | User subscription status, tier ("max"), and quota usage limits. |
| **GET** | `/app-config` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:50` | NO | Unauthenticated app config (links to Discord, Reddit, etc.). |
| **GET** | `/runtime/model-policy` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:55` | NO | Runtime model policies and rate limit parameters. |
| **POST** | `/me/devices` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:62` | NO | Device registration (fingerprint, hardware model). |
| **GET** | `/me/devices` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:67` | NO | Lists active registered devices for the user account. |
| **POST** | `/me/discovery-channel` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:138` | NO | Attribution survey (where did you hear about us). |
| **GET** | `/me/discovery-channel` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:143` | NO | Retrieves saved discovery channel survey answer. |
| **GET** | `/me/memory` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:148` | **YES** | User memory profile (markdown profile & contextual memory). |
| **POST** | `/me/memory/save` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:153` | **YES** | Saves extracted memory facts. |
| **POST** | `/report-error` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:166` | NO | Crash/error telemetry reports. |
| **POST** | `/onboarding/starter-plan` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:184` | NO | Onboarding starter plan generator based on interview. |
| **POST** | `/image-search` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:200` | **YES** | Web image search for screen drawing canvas illustrations. |
| **POST** | `/web-search` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:211` | **YES** | Web search results with snippets/highlights. |
| **POST** | `/billing/checkout` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:216` | NO | Stripe checkout redirect URL creation. |
| **POST** | `/billing/portal` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:226` | NO | Stripe customer billing portal session creation. |
| **POST** | `/me/account/delete` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:234` | NO | Account deletion request. |
| **GET** | `/me/referral` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:242` | NO | Referral code, discount details, and stats. |
| **POST** | `/me/referral/claim` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:247` | NO | Claims a friend's referral code. |
| **POST** | `/me/referral/code` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:251` | NO | Updates the user's custom referral code. |
| **GET** | `/me/companion-history` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Notch/ConversationHistory.cs:129` | NO | Paginated companion conversation history. |
| **POST** | `/agent/session-token` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:72` | **YES** (Codex) | Mints Agent session token for Codex runtime. |
| **POST** | `/agent/openai/v1/responses` | HTTP POST (SSE/JSON) | `HeyClicky.Agents/HeyClicky/Agents/Runtime/CodexHomeManager.cs:126` | **YES** (Codex) | Codex OpenAI Responses wire API proxy. |
| **GET** | `/agent/integrations` | HTTP GET (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:91` | NO | Lists available third-party tool integrations. |
| **POST** | `/agent/integrations/{toolkit}/connect` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:102` | NO | OAuth connection URL for third-party toolkit. |
| **POST** | `/agent/integrations/{toolkit}/disconnect` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:119` | NO | Disconnects third-party toolkit account. |
| **POST** | `/agent/integrations/{toolkit}/accounts/{accountId}/label` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:129` | NO | Sets custom label on integrated account. |
| **POST** | `/agent/composio/session` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:145` | NO | Retrieves Composio MCP configuration and proxy URL. |
| **POST** | `/agent/record-agent-launch` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:207` | NO | Leases an agent run execution slot. |
| **GET** | `/agent/turn-lease/{id}/status` | HTTP GET (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:217` | NO | Checks status of an active agent turn lease. |
| **POST** | `/agent/turn-lease/{id}/continue-after-computer-use-consent` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:227` | NO | Resumes lease after user confirms computer control. |
| **POST** | `/agent/turn-lease/{id}/continue` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:251` | NO | Approves extra usage for an agent lease. |
| **POST** | `/agent/turn-lease/{id}/complete` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:261` | NO | Finalizes agent turn lease. |
| **POST** | `/agent/turn-lease/{id}/refund-early-stop` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:274` | NO | Refunds unused quota if user stopped agent run early. |
| **POST** | `/codex-thread-title` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:285` | NO | Auto-generates concise title for a thread. |
| **POST** | `/codex-thread-launch` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:296` | NO | Generates spoken start cue when launching Codex. |
| **POST** | `/agent-messages` | HTTP POST (JSON) | `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:329` | NO | Logs user & assistant messages for remote sync. |
| **GET** | `/agent/notifications` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Proactive/AgentBackendClient.cs:44` | NO | Retrieves unread background task notifications. |
| **POST** | `/agent/notifications/{id}/read` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Proactive/AgentBackendClient.cs:54` | NO | Marks notification as read. |
| **POST** | `/agent/notifications/read-all` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Proactive/AgentBackendClient.cs:64` | NO | Marks all notifications as read. |
| **GET** | `/agent/cron/{cronId}` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Proactive/AgentBackendClient.cs:75` | NO | Details and run history for scheduled cron task. |
| **POST** | `/proactive-agents/jobs` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Proactive/ProactiveAgentsClient.cs:30` | NO | Triggers proactive evaluation job. |
| **GET** | `/proactive-agents/jobs/{jobId}` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Proactive/ProactiveAgentsClient.cs:49` | NO | Polls proactive job status and suggestions. |
| **POST** | `/proactive-agents/suggestions/statuses` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Proactive/ProactiveAgentsClient.cs:90` | NO | Updates status of proactive suggestions. |
| **POST** | `/proactive-agents/invitation-claim` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Proactive/ProactiveAgentsClient.cs:125` | NO | Claims team/beta invite code. |
| **GET** | `/me/calendar/upcoming` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Proactive/UpcomingMeetingsClient.cs:30` | NO | Reads synced upcoming calendar events. |
| **POST** | `/agent/realtime/google-calendar/events` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Tools/WorkerTools.cs:40` | NO | Companion tool: finds Google Calendar events. |
| **POST** | `/agent/realtime/google-calendar/events/create` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Tools/WorkerTools.cs:41` | NO | Companion tool: creates Google Calendar event. |
| **POST** | `/agent/realtime/spotify/search` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Tools/WorkerTools.cs:206` | NO | Companion tool: searches Spotify track by title/artist. |
| **GET** | `/favicon` | HTTP GET (Binary) | `HeyClicky.Drawing/HeyClicky/Drawing/Media/PhotoLoader.cs:186` | NO | Fetches domain favicon icon (`?host=...&sz=64`). |
| **GET** | `/auth/v1/authorize` | HTTP GET (Browser) | `HeyClicky.Core/HeyClicky/Core/Auth/SupabaseAuthService.cs:131` | **YES** (Auth) | Supabase OAuth entrypoint (redirects to Google). |
| **POST** | `/auth/v1/token?grant_type=password` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Auth/SupabaseAuthService.cs:211` | **YES** (Dev Auth) | Supabase password authentication (Local Dev only). |
| **POST** | `/auth/v1/token?grant_type=refresh_token` | HTTP POST (JSON) | `HeyClicky.Core/HeyClicky/Core/Auth/SupabaseAuthService.cs:432` | **YES** (Auth) | Supabase token refresh endpoint. |
| **GET** | `/auth/v1/user` | HTTP GET (JSON) | `HeyClicky.Core/HeyClicky/Core/Auth/SupabaseAuthService.cs:544` | **YES** (Auth) | Fetches user identity, metadata, and email. |

---

## 2. Common Transport & Request Headers

### 2.1 Identity Headers (`ClickyClientHeadersHandler.cs:52-66`)
Every request routed through `ClickyHttp.Client` whose target matches `Endpoints.WorkerBaseUrl` receives the following identity headers injected via `ClickyClientHeadersHandler.Apply`:
- `X-Clicky-Platform`: `ClientIdentity.Platform` (e.g. `"windows"`, `ClientIdentity.cs:5`)
- `X-Clicky-Device`: `ClientIdentity.DeviceId` (Persistent machine GUID, `ClientIdentity.cs:5`)
- `X-Clicky-App-Version`: `ClientIdentity.AppVersion` (`ClientIdentity.cs:5`)
- `X-Clicky-App-Build`: `ClientIdentity.AppBuild` (`ClientIdentity.cs:5`)
- `X-Clicky-OS-Version`: `ClientIdentity.OsVersion` (`ClientIdentity.cs:5`)

### 2.2 Telemetry & Tracing Headers (`ClickyAITracing.cs:89-137`)
If not already set, `ClickyClientHeadersHandler` calls `ClickyAITracing.Apply` to attach:
- `X-Clicky-Distinct-Id`: `ClickyAnalytics.DistinctId` (`ClickyAITracing.cs:102`)
- `X-Clicky-Session-Id`: Current app run session GUID (`ClickyAITracing.cs:103`)
- `X-Clicky-Trace-Id`: Trace GUID per conversation or per agent thread (`ClickyAITracing.cs:104`)
- `X-Clicky-Mode`: `"normal"` or `"agent"` (`ClickyAITracing.cs:105, 114-120`)
- `X-Clicky-Agent-Thread-Id`: Optional agent thread identifier (`ClickyAITracing.cs:109`)

### 2.3 Authentication Bearer Tokens
Calls to `/me/*`, `/brain/*`, `/agent/realtime/*`, `/v2/dictation/*`, `/billing/*` pass:
- `Authorization`: `Bearer <SupabaseAccessToken>` (`WorkerClient.cs:304`, `BrainClient.cs:32`, `RealtimeMouth.cs:350`)
Exceptions:
- Agent runtime calls (Codex and `AgentWorkerApi.cs`) pass the token minted by `/agent/session-token` (`AgentWorkerApi.cs:34, 78`).
- Public endpoints (`/app-config`, `/report-error`) do not send `Authorization` (`WorkerClient.cs:50, 166`).

### 2.4 Usage Context Header
Calls initiated from companion turns pass:
- `X-Clicky-Usage-Context`: `"companion"` or custom context string (`WorkerClient.cs:308`, `BrainClient.cs:33`, `DictationTranscriptionClient.cs:331`).

### 2.5 Request Gzip Compression (`BrainRequestCompression.cs:11-87`)
- Paths subject to Gzip: `["/brain/turn", "/brain/compact", "/brain/session-end", "/brain/prewarm"]` (`BrainRequestCompression.cs:15`).
- Activation: Client checks if the worker previously responded with header `x-clicky-accepts-gzip: 1` (`BrainRequestCompression.cs:27`).
- Threshold: If payload is $\ge 8192$ bytes ($8\text{ KB}$), client compresses with Gzip level 4 (`BrainRequestCompression.cs:17, 72-75`).
- Request header added: `Content-Encoding: gzip` (`BrainRequestCompression.cs:54`).

### 2.6 Error & Paywall Handling
- `401 Unauthorized`: Retries once with a forced token refresh (`WorkerClient.cs:324-327`, `DictationTranscriptionClient.cs:187-191`).
- `402 Payment Required`: Triggered when body JSON contains `{"error": "paywall", ...}` (`PaywallPayload.cs:39-43`). Handled by `BillingPaywallDetector.HandleIfPaywall` (`BillingPaywallDetector.cs:21`). Raises `PaywallReachedException` (`WorkerClient.cs:330`).
- `409 Conflict`: For `/brain/turn`, if body contains `"screenshot_files_unavailable"`, throws `ScreenshotFilesUnavailableException` (`BrainClient.cs:74-76`).

---

## 3. Detailed Route Contracts

### Route 3.1: `POST /brain/turn` (Core Brain Conversation & Drawing)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Brain/BrainClient.cs:31` & `CompanionSession.cs:2714, 2931`
- **Purpose**: Main multimodal turn loop. Client transmits conversation thread, user utterance, screenshots, frontmost application state, and drawing canvas dimensions; server streams back incremental text/code blocks and tool executions.
- **Headers**:
  - `Authorization: Bearer <SupabaseAccessToken>` (`BrainClient.cs:32`)
  - `Accept: text/event-stream` (`BrainClient.cs:34`)
  - `X-Clicky-Usage-Context: companion` (`BrainClient.cs:33`)
  - Standard Client Identity headers (`ClickyClientHeadersHandler.cs:52`)
- **Request Body JSON** (`CompanionSession.cs:2931-3092`):
  ```json
  {
    "thread": [
      { "role": "user", "content": "..." },
      { "role": "assistant", "content": "..." }
    ],
    "turn": {
      "words": "draw a red circle",
      "fact": "",
      "time_label": "11:05 PM",
      "front_app": "Code",
      "front_app_bundle_id": "code",
      "drawing_on_screen": "",
      "highlight": null,
      "page": null,
      "input": "text",
      "live_state": "idle",
      "screenshot": {
        "base64": "<jpeg_base64>",
        "mimeType": "image/jpeg",
        "widthInPixels": 1920,
        "heightInPixels": 1080
      },
      "stable_note": null,
      "flow_brief": null,
      "drawing_code": null,
      "audio_seconds": null,
      "attached_images": [],
      "other_screens": [],
      "walkthrough_step": null,
      "trigger": "direct",
      "flow": null
    },
    "turn_items": [],
    "session_id": "7268c7ad-0319-4784-af0e-14435ab2bc1d",
    "max_rounds": 5,
    "async_tools": true,
    "turn_token": "token-xyz",
    "screenless": false,
    "figure3d": true,
    "user_layer": null,
    "user_layer_signature": null,
    "brain_model": null,
    "app_reads": true
  }
  ```
- **Response Format**: SSE (`text/event-stream`)
- **SSE Events Read by Client** (`BrainReplyAccumulator.cs:71-210`):
  1. `data: {"type":"text","text":"..."}`: Incremental text/code stream chunk. Fast-path parsed by `BrainSseParser.cs:95-143`.
  2. `data: {"type":"meta","model":"gpt-4o","user_layer":"...","user_layer_signature":"...","guided_max_rounds":5,"drive_lease_id":"..."}`: Metadata for the turn (`BrainReplyAccumulator.cs:87-102`).
  3. `data: {"type":"status","kind":"tool:web_search"}`: Execution status updates shown in UI (`BrainReplyAccumulator.cs:157-164`).
  4. `data: {"type":"tool_call","call":{"call_id":"...","name":"...","arguments":"..."}}`: Tool call request to execute locally (`BrainReplyAccumulator.cs:178-186`).
  5. `data: {"type":"tool_calls","calls":[...]}`: Batch of tool calls (`BrainReplyAccumulator.cs:189-195`).
  6. `data: {"type":"items","items":[...]}`: Canonical chat items added to session history (`BrainReplyAccumulator.cs:130-145`).
  7. `data: {"type":"search_record","text":"..."}`: Search telemetry log (`BrainReplyAccumulator.cs:167-175`).
  8. `data: {"type":"error","message":"...","code":"..."}`: Error message (`BrainReplyAccumulator.cs:148-153`).
  9. `data: {"type":"done","cost":0.001,"last_input":1200,"input":1500,"keep_reasoning":false,"turn_token":"...","message_recorded":true,"message_refunded":false,"screenshot_file":"...","drive_messages_refunded":0}`: Completion terminator. **Mandatory**; client throws `IOException` if missing (`BrainClient.cs:105`, `BrainReplyAccumulator.cs:105-123`).

- **Drawing & Speech Pipeline**:
  - The model outputs JavaScript within code fences: ```` ```js ... ``` ```` (`ProgramText.cs:31-92`).
  - Text inside fences is extracted and pushed into `CanvasFeeder.Push(code, done)` (`CompanionSession.cs:2692, 2742`).
  - `CanvasFeeder` calls `ScreenDrawingCanvas.Feed(code, done)` which feeds `NativeEngine` executing `clicky-draw-engine.js` (`CompanionSession.cs:344`, `NativeEngine.cs:154`).
  - Concurrently, `ProgramText.FirstSayLiteral(code)` and `DrawingFeedResult.Lines` detect statements like `say("I have drawn a circle for you.");` (`CompanionSession.cs:328, 349`).
  - These lines are queued to `RealtimeMouth.SpeakLine` for synthesized voice playback (`RealtimeMouth.cs:405`).

- **Minimal Request & Response Example (Circle & Speech)**:
  *Request*:
  ```http
  POST /brain/turn HTTP/1.1
  Host: 127.0.0.1:8787
  Authorization: Bearer <supabase_token>
  Content-Type: application/json
  Accept: text/event-stream

  {
    "thread": [],
    "turn": {
      "words": "draw a circle and say hello",
      "input": "text",
      "live_state": "idle"
    },
    "turn_items": [],
    "session_id": "test-session-123",
    "max_rounds": 5,
    "async_tools": true,
    "figure3d": true
  }
  ```
  *Response*:
  ```http
  HTTP/1.1 200 OK
  Content-Type: text/event-stream
  x-clicky-accepts-gzip: 1

  data: {"type":"meta","model":"gpt-4o"}

  data: {"type":"text","text":"```js\nsay(\"Hello! Here is your circle.\");\ncircle(500, 500, 100);\n```"}

  data: {"type":"done","cost":0.0,"last_input":100,"input":150,"message_recorded":true}

  ```

---

### Route 3.2: `POST /brain/compact` (Thread History Compaction)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Brain/BrainClient.cs:186`
- **Purpose**: Compacts conversation thread messages into summary note items when token usage expands.
- **Request Body JSON** (`BrainClient.cs:186-191`):
  ```json
  {
    "thread": [ ... ],
    "session_id": "test-session-123",
    "input_tokens": 85000
  }
  ```
- **Response Format**: JSON (`BrainClient.cs:192-205`)
- **Fields Read**:
  - `note_item` (`JsonObject`): Compacted summary message object (`BrainClient.cs:195`).
  - `drop_leading_items` (`int`): Count of old items to remove (`BrainClient.cs:196`).
  - `keep_from_index` (`int`): Index from which to retain history (`BrainClient.cs:197`).
  - `keep_leading_items` (`int`): Items retained at top of thread (`BrainClient.cs:199`).
  - `tokens_until_fold` (`int`): Tokens until next required compaction (`BrainClient.cs:202`).
  - `reason` / `error` (`string`): Diagnostics (`BrainClient.cs:201`).

---

### Route 3.3: `POST /brain/prewarm` (Prompt Cache Pre-warm)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Brain/BrainSession.cs:297`
- **Purpose**: Pre-warms the prompt cache while the user holds the hotkey.
- **Request Body JSON** (`BrainSession.cs:299-310`):
  ```json
  {
    "session_id": "test-session-123",
    "user_layer": "...",
    "user_layer_signature": "...",
    "thread": [ ... ],
    "canvas": { "w": 1920, "h": 1080 },
    "async_tools": true,
    "figure3d": true
  }
  ```
- **Response Format**: JSON (Client only inspects HTTP status code, `BrainSession.cs:314`).

---

### Route 3.4: `POST /brain/session-end` (Session Idle Teardown)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Brain/BrainSession.cs:435`
- **Purpose**: Notifies worker that session is idle and flushes screenshot files.
- **Request Body JSON** (`BrainSession.cs:437-447`):
  ```json
  {
    "session_id": "test-session-123",
    "thread": [ ... ],
    "screenshot_files": [ "file-uuid-1", "file-uuid-2" ]
  }
  ```
- **Response Format**: JSON (Status logged only, `BrainSession.cs:449`).

---

### Route 3.5: `POST /brain/ears/transcribe` (Fallback Audio Transcription)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Voice/CompanionSession.cs:1466`
- **Purpose**: STT fallback when streaming Deepgram connection is unavailable.
- **Request Body JSON** (`CompanionSession.cs:1468-1470`):
  ```json
  {
    "audio_wav_base64": "<base64_encoded_wav_bytes>",
    "language": "en"
  }
  ```
- **Response Format**: JSON (`CompanionSession.cs:1479`):
  ```json
  {
    "text": "transcribed user speech"
  }
  ```

---

### Route 3.6: `POST /agent/realtime/session` (OpenAI Realtime Token Mint)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Voice/RealtimeMouth.cs:349`
- **Purpose**: Mints an OpenAI Realtime ephemeral client secret for WebSocket TTS.
- **Request Body JSON** (`RealtimeMouth.cs:340-341`, `RealtimeSessionRequest.cs:5`):
  ```json
  {
    "voice": "alloy",
    "speed": 1.0,
    "prompt_context": {
      "connected_integrations": [],
      "needs_reconnect_integrations": [],
      "prior_message_count": 0,
      "time_zone": "Europe/Paris",
      "current_local_datetime": "2026-11-01T23:05:46+01:00",
      "voice_gender": "neutral",
      "active_skills": [],
      "dictation_hold_shortcut": null
    },
    "client_capabilities": []
  }
  ```
- **Response Format**: JSON (`RealtimeMouth.cs:376-403`)
- **Fields Read**:
  - `client_secret.value` (or root `value`): The OpenAI ephemeral bearer secret (`RealtimeMouth.cs:381-388`).
  - `session.model` (or root `model`): The model name (defaults to `"gpt-realtime-2.1-mini"` if absent, `RealtimeMouth.cs:394-402`).
- **Downstream WebSocket Connection**:
  - URL: `wss://api.openai.com/v1/realtime?model=<model>` (`RealtimeMouth.cs:294`)
  - Header: `Authorization: Bearer <client_secret.value>` (`RealtimeMouth.cs:286`)
  - Initial handshake sent by client (`RealtimeMouth.cs:314`):
    `{"type":"session.update","session":{"type":"realtime","audio":{"input":{"turn_detection":null}}}}`
  - Per-line synthesis request sent by client (`RealtimeMouth.cs:461-484`):
    ```json
    {
      "type": "response.create",
      "response": {
        "conversation": "none",
        "output_modalities": ["audio"],
        "instructions": "# Role and Objective\nYou are the voice of Clicky...",
        "input": [{
          "type": "message",
          "role": "user",
          "content": [{
            "type": "input_text",
            "text": "{\"response_text\":\"...\",\"require_repeat_verbatim\":true}"
          }]
        }],
        "metadata": { "clicky_line": "0" }
      }
    }
    ```
  - Audio delta event received (`RealtimeMouth.cs:700-711`):
    `type == "response.output_audio.delta"` or `"response.audio.delta"` with Base64 PCM16 in `delta`.

---

### Route 3.7: `POST /v2/dictation/deepgram-token` (Deepgram STT Token Mint)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Voice/DeepgramTranscriber.cs:261`
- **Query Parameter**: `?purpose=<purpose>` (optional string, `DeepgramTranscriber.cs:261`)
- **Headers**:
  - `Authorization: Bearer <SupabaseAccessToken>`
  - `X-Clicky-Usage-Context: <context>`
- **Request Body**: Empty JSON (`Array.Empty<byte>()`, `DeepgramTranscriber.cs:264`)
- **Response Format**: JSON (`DeepgramTokenResponse.cs:3`, `DeepgramTranscriber.cs:287-295`)
- **Fields Read**:
  - `access_token` (`string`): Deepgram JWT/temporary API key (`DeepgramTranscriber.cs:288`).
  - `model` (`string`): Model name (defaults to `"nova-3"` if null/empty, `DeepgramTranscriber.cs:294`).
  - `receipt` (`string`): Optional receipt ID cached for `/v2/dictation/cleanup` (`DeepgramTranscriber.cs:293`).
- **Downstream WebSocket Connection**:
  - URL (`DeepgramTranscriber.cs:301-323`):
    `wss://api.deepgram.com/v1/listen?model=<model>&encoding=linear16&sample_rate=<sampleRate>&channels=1&smart_format=true&interim_results=true&language=<lang>&filler_words=true`
  - Header: `Authorization: Bearer <access_token>` (`DeepgramTranscriber.cs:221`).

---

### Route 3.8: `POST /v2/dictation/transcribe` (Batch Dictation Audio Transcription)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Dictation/DictationTranscriptionClient.cs:125`
- **Request Body JSON** (`DictationTranscriptionClient.cs:114-124`):
  ```json
  {
    "audio_wav_base64": "<base64_wav>",
    "audio_seconds": 3.45,
    "context": {
      "app_name": "Notepad",
      "before_text": "Dear ",
      "selected_text": "",
      "after_text": "",
      "single_line": false,
      "site_host": null,
      "known_terms": []
    },
    "language": "en"
  }
  ```
- **Response Format**: JSON (`DictationTranscriptionClient.cs:308-312`)
- **Fields Read**:
  - `text` (`string`): The transcribed text.

---

### Route 3.9: `POST /v2/dictation/cleanup` (Transcript Cleanup)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Dictation/DictationTranscriptionClient.cs:144`
- **Headers**:
  - `X-Clicky-Dictation-Receipt`: Optional receipt from Deepgram token mint (`DictationTranscriptionClient.cs:320`).
  - Otherwise `Authorization: Bearer <SupabaseAccessToken>`.
- **Request Body JSON** (`DictationTranscriptionClient.cs:130-144`):
  ```json
  {
    "transcript": "hello world period",
    "audio_seconds": 1.5,
    "context": { ... },
    "fast_cleanup": true,
    "stt_ms": 250
  }
  ```
- **Response Format**: JSON (`DictationTranscriptionClient.cs:308-312`)
- **Fields Read**:
  - `text` (`string`): The cleaned up text (`"Hello world."`).

---

### Route 3.10: `POST /chat` (Onboarding Screen Item Detector)
- **File & Line**: `HeyClicky/HeyClicky/App/Onboarding/OnboardingDemoPointer.cs:110`
- **Purpose**: Detects an item on screen during onboarding.
- **Request Body JSON** (`OnboardingDemoPointer.cs:100-109`):
  ```json
  {
    "prompt_profile": "onboarding_demo",
    "response_model_selection": "standard",
    "user_prompt": "look around my screen and find something interesting to point at",
    "images": [
      {
        "base64_image_data": "<jpeg_base64>",
        "image_label": "screen",
        "image_media_type": "image/jpeg"
      }
    ]
  }
  ```
- **Response Format**: SSE stream (`data: ... \n\n` ending in `data: [DONE]`, `OnboardingDemoPointer.cs:123-139`).
  Accepts either Anthropic SSE chunks (`root.type == "content_block_delta"`, `root.delta.text`) or OpenAI SSE chunks (`root.choices[0].delta.content`) (`OnboardingDemoPointer.cs:147-154`).

---

### Route 3.11: `GET /me/plan` (Plan, Quota & Tier Status)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:45` & `BillingStateService.cs:547`
- **Purpose**: Primary billing verification. App checks if the user has a valid subscription.
- **Headers**: `Authorization: Bearer <SupabaseAccessToken>`
- **Response Format**: JSON (`PlanSnapshot.cs:5`, `CoreJsonContext.cs:20`)
- **Minimal Response for Active Pro/Max User**:
  ```json
  {
    "plan": "unlimited",
    "tier": "max",
    "tier_source": "personal",
    "billing_enforcement": "off",
    "usage": {
      "messages": { "used": 0, "cap": 1000000 },
      "agents": { "used": 0, "cap": 1000000 },
      "dictation": { "used": 0, "cap": 1000000 },
      "window_resets_at": "2099-01-01T00:00:00Z"
    },
    "subscription": {
      "status": "active",
      "cancel_at_period_end": false,
      "current_period_end": "2099-01-01T00:00:00Z",
      "billing_interval": "month"
    },
    "unlimited_agents_cap": 1000000,
    "pro_agents_cap": 1000000,
    "max_agents_cap": 1000000,
    "pro_yearly_available": true,
    "max_yearly_available": true,
    "is_fail_open_fallback": false
  }
  ```

---

### Route 3.12: `GET /me/memory` & `POST /me/memory/save` (User Profile Memory)
- **File & Line**: `HeyClicky.Core/HeyClicky/Core/Worker/WorkerClient.cs:148, 153`
- **GET Response Format**: JSON (`UserMemoryResponse.cs:3`):
  ```json
  {
    "markdown": "# User Preferences\n- Prefers concise answers.",
    "profile_markdown": "Software Engineer",
    "context_markdown": "Uses VS Code",
    "has_profile": true,
    "updated_at": "2026-11-01T20:00:00Z"
  }
  ```
- **POST Request Body**: `{"memory": "newly learned user fact"}` (`SaveMemoryRequest.cs:3`)
- **POST Response Format**: `{"saved": true, "error": null}` (`SaveMemoryResponse.cs:3`)

---

### Route 3.13: `POST /image-search` & `POST /web-search`
- **File & Line**: `WorkerClient.cs:200, 211`, `PhotoLoader.cs:371`
- **Image Search Request**:
  `{"query": "sunset over mountains", "limit": 4, "subject_photo": true, "page_url": null}` (`ImageSearchRequest.cs:3`)
- **Image Search Response**:
  ```json
  {
    "images": [
      {
        "thumbnail_url": "http://127.0.0.1:8787/thumb.jpg",
        "full_url": "http://127.0.0.1:8787/full.jpg",
        "source_url": "https://example.com/photo",
        "title": "Sunset"
      }
    ]
  }
  ```
- **Web Search Request**:
  `{"query": "dotnet 9 release notes", "count": 5, "freshness": null}` (`WebSearchRequest.cs:3`)
- **Web Search Response**:
  ```json
  {
    "query": "dotnet 9 release notes",
    "results": [
      {
        "title": ".NET 9 Overview",
        "url": "https://learn.microsoft.com/dotnet/core/whats-new/dotnet-9/overview",
        "description": "Highlights of .NET 9 features.",
        "age": "2 days ago",
        "highlights": [".NET 9 delivers performance improvements..."]
      }
    ]
  }
  ```

---

### Route 3.14: `POST /agent/session-token` (Codex Agent Token Mint)
- **File & Line**: `HeyClicky.Agents/HeyClicky/Agents/Backend/AgentWorkerApi.cs:72`
- **Purpose**: Exchanges a Supabase user access token for a Codex Agent Session Token.
- **Headers**: `Authorization: Bearer <SupabaseAccessToken>`
- **Request Body**: Empty JSON `{}` (`AgentWorkerApi.cs:72`)
- **Response Format**: JSON (`AgentWorkerApi.cs:77-86`):
  ```json
  {
    "token": "agent-session-token-xyz-123",
    "expires_at": 1793500000.0,
    "capabilities": {
      "developer_model_selection": true
    }
  }
  ```
- **Fields Read**:
  - `token` (`string`): Passed to the Codex CLI child process as `OPENAI_API_KEY` (`AgentService.cs:2185`).
  - `expires_at` (`double`): Expiration epoch seconds (`AgentWorkerApi.cs:83`).
  - `capabilities.developer_model_selection` (`bool`): Enables manual model dropdown (`AgentWorkerApi.cs:85`).

---

### Route 3.15: `POST /agent/openai/v1/responses` (Codex OpenAI Wire API Proxy)
- **File & Line**: `HeyClicky.Agents/HeyClicky/Agents/Runtime/CodexHomeManager.cs:67, 126-128`
- **Configuration in `config.toml`**:
  ```toml
  [model_providers.clicky]
  name = "Clicky"
  base_url = "http://127.0.0.1:8787/agent/openai/v1"
  env_key = "OPENAI_API_KEY"
  wire_api = "responses"
  http_headers = { "X-Clicky-Platform" = "windows", "X-Clicky-Device" = "...", "X-Clicky-App-Version" = "...", "X-Clicky-App-Build" = "...", "X-Clicky-OS-Version" = "..." }
  ```
- **Operation**:
  Codex runs as a separate process communicating via OpenAI's new Responses API (`wire_api = "responses"`). It sends HTTP POST requests to `{base_url}/responses` with `Authorization: Bearer <agent-session-token>`.
  A local backend must proxy or translate standard OpenAI `/v1/responses` requests using the user's real OpenAI API key.

---

### Route 3.16: Supabase Authentication Flow Endpoints
- **Files & Lines**: `HeyClicky.Core/HeyClicky/Core/Auth/SupabaseAuthService.cs:128-220, 432-460, 544-630`
- **Base URL**: `ClickyEndpoints.SupabaseUrl` (defaults to `http://127.0.0.1:8787` or `http://127.0.0.1:54321` in local dev).

#### 1. `GET /auth/v1/authorize?provider=google&redirect_to=<callback>`
- Browser OAuth login redirect (`SupabaseAuthService.cs:131`).
- `redirect_to` is `<WorkerBaseUrl>/auth-callback` (`SupabaseAuthService.cs:130`).
- The worker callback redirects to deep link `heyclicky://auth-callback#access_token=...&refresh_token=...` (`SupabaseAuthService.cs:179-193`, `AuthDeepLink.cs`).

#### 2. `POST /auth/v1/token?grant_type=password` (Local Dev Only)
- Enabled only if `AppBundleConfiguration.IsLocalUrl(SupabaseUrl)` (`SupabaseAuthService.cs:114, 206`).
- Request JSON: `{"email": "...", "password": "..."}` (`SupabaseAuthService.cs:213-217`).
- Response:
  ```json
  {
    "access_token": "jwt-access-token",
    "refresh_token": "jwt-refresh-token",
    "expires_in": 3600,
    "user": {
      "id": "user-uuid-123",
      "email": "user@example.com",
      "user_metadata": { "full_name": "Louai", "avatar_url": "" },
      "created_at": "2026-11-01T00:00:00Z"
    }
  }
  ```

#### 3. `POST /auth/v1/token?grant_type=refresh_token`
- Request JSON: `{"refresh_token": "jwt-refresh-token"}` (`SupabaseAuthService.cs:434-437`).
- Response: Same schema as password grant, returning refreshed `access_token` and `refresh_token` (`SupabaseAuthService.cs:456`).

#### 4. `GET /auth/v1/user`
- Headers: `Authorization: Bearer <access_token>`, `apikey: <supabaseAnonKey>` (`SupabaseAuthService.cs:545-546`).
- Response JSON:
  ```json
  {
    "id": "user-uuid-123",
    "email": "user@example.com",
    "user_metadata": {
      "full_name": "Louai",
      "avatar_url": "https://example.com/avatar.png"
    },
    "created_at": "2026-11-01T00:00:00Z"
  }
  ```

---

## 4. Voice Subsystem Deep Dive

### 4.1 Speech-to-Text (`DeepgramTranscriber.cs`)
1. Client calls `POST /v2/dictation/deepgram-token` (`DeepgramTranscriber.cs:261`).
2. Server responds with `{ "access_token": "...", "model": "nova-3", "receipt": "..." }` (`DeepgramTranscriber.cs:287-295`).
3. Client opens WebSocket connection to `wss://api.deepgram.com/v1/listen` (`DeepgramTranscriber.cs:219-227`).
4. Client streams binary frames of 16-bit mono linear PCM audio (`DeepgramTranscriber.cs:336`).
5. Client receives JSON transcription chunks (`is_final`, `speech_final`, `channel.alternatives[0].transcript`).
6. Upon user release, client sends text message `{"type":"CloseStream"}` (`DeepgramTranscriber.cs:198`).

### 4.2 Text-to-Speech (`RealtimeMouth.cs`)
1. Client calls `POST /agent/realtime/session` (`RealtimeMouth.cs:349`).
2. Server responds with `{ "client_secret": { "value": "<openai_secret>" }, "session": { "model": "gpt-realtime-2.1-mini" } }` (`RealtimeMouth.cs:381-396`).
3. Client opens WebSocket connection to `wss://api.openai.com/v1/realtime?model=gpt-realtime-2.1-mini` (`RealtimeMouth.cs:294`).
4. Client configures session by sending `{"type":"session.update","session":{"type":"realtime","audio":{"input":{"turn_detection":null}}}}` (`RealtimeMouth.cs:314`).
5. To speak a sentence, client emits `response.create` instructing OpenAI to repeat the text verbatim (`RealtimeMouth.cs:447-486`).
6. Server streams `response.output_audio.delta` containing Base64 PCM16 chunks (`RealtimeMouth.cs:700-711`).
7. Client decodes and queues audio into its output sound buffer (`RealtimeMouth.cs:739-771`).

---

## 5. Codex Agent Subsystem Deep Dive

### 5.1 Process Spawning & Configuration
- `AgentService.PrepareRuntimeLockedAsync` calls `api.MintSessionTokenAsync` (`AgentService.cs:2103`).
- Writes configuration to `%LOCALAPPDATA%\HeyClicky\codex\config.toml` (`CodexHomeManager.cs:67-150`).
- Model Provider Section:
  ```toml
  model_provider = "clicky"
  preferred_auth_method = "apikey"
  approval_policy = "never"
  sandbox_mode = "danger-full-access"

  [model_providers.clicky]
  name = "Clicky"
  base_url = "http://127.0.0.1:8787/agent/openai/v1"
  env_key = "OPENAI_API_KEY"
  wire_api = "responses"
  http_headers = { "X-Clicky-Platform" = "windows", "X-Clicky-Device" = "...", "X-Clicky-App-Version" = "...", "X-Clicky-App-Build" = "...", "X-Clicky-OS-Version" = "..." }
  ```
- Environment variables set when launching the Codex process (`AgentService.cs:2183-2187`):
  - `OPENAI_API_KEY`: The session token from `/agent/session-token`.
  - `CLICKY_WORKER_BASE_URL`: Worker base URL (e.g. `http://127.0.0.1:8787`).

---

## 6. Endpoint Configuration & Overrides

### 6.1 Configuration Precedence (`AppBundleConfiguration.cs:43-143`)
The client resolves endpoints in the following strict order of precedence:
1. **Defaults**: Hardcoded in `AppBundleConfiguration.Defaults` (`AppBundleConfiguration.cs:29`):
   - Worker: `http://127.0.0.1:8787`
   - Supabase: `http://127.0.0.1:8787`
2. **Assembly Metadata**: `WithBuildMetadata` checks assembly attributes `HeyClicky.WorkerBaseUrl`, `HeyClicky.SupabaseUrl`, `HeyClicky.SupabaseAnonKey` (`AppBundleConfiguration.cs:107-136`).
3. **Configuration File**: `%LOCALAPPDATA%\HeyClicky\endpoints.json` (`AppBundleConfiguration.cs:26, 58-86`).
   - If present, overrides `workerBaseUrl`, `supabaseUrl`, and `supabaseAnonKey`.
4. **Environment Variable**: `HEYCLICKY_WORKER_BASE_URL` (`AppBundleConfiguration.cs:22, 63, 89-105`).
   - Overrides worker URL if set.
   - **Crucial Constraint**: Must be a loopback URL (`localhost`, `127.0.0.1`, `::1`); otherwise, it is silently ignored with warning `"HEYCLICKY_WORKER_BASE_URL ignored (loopback URLs only)"` (`AppBundleConfiguration.cs:95-97, 159-170`).

### 6.2 Example `endpoints.json` File
```json
{
  "workerBaseUrl": "http://127.0.0.1:8787",
  "supabaseUrl": "http://127.0.0.1:8787",
  "supabaseAnonKey": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZS1kZW1vIiwicm9sZSI6ImFub24iLCJleHAiOjE5ODM4MTI5OTZ9.CRXP1A7WOeoJeXxjNni43kdQwgnWNReilDMblYTn_I0"
}
```

---

## 7. Open Questions & Protocol Gaps

1. **Codex `/agent/openai/v1/responses` Body Schema**:
   Codex connects to `{workerBaseUrl}/agent/openai/v1` with `wire_api = "responses"`. The C# client does not parse these requests directly as they are handled inside the native Codex executable. The local worker needs to proxy or adapt the OpenAI Responses API format to standard `/v1/chat/completions` or `/v1/responses`.
2. **Third-Party Toolkit OAuth Flow (`/agent/integrations/*`)**:
   `AgentWorkerApi.ConnectIntegrationAsync` receives a `redirect_url` from the worker for OAuth flows (Google, GitHub, etc.). In a standalone local backend without a public callback server, this must either be mocked as pre-connected or bypassed.
3. **Drawing Engine Function Set**:
   The drawing commands (e.g. `circle()`, `rect()`, `say()`, `step()`) are evaluated inside `clicky-draw-engine.js`. The exact list of JavaScript drawing helper primitives supported by the engine should be cataloged from `clicky-draw-engine.js`.
