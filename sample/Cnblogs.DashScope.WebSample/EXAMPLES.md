# Example authoring guide

How to add a sample page to the web sample. Read this plus
`ClientApp/src/app/examples/text-generation/` (the reference implementation) before writing a new
example.

## Anatomy of one example

```
ClientApp/src/app/examples/<example-id>/
  <example-id>.ts        # component: signals + bridge calls, OnPush
  <example-id>.html      # template
  <example-id>.css       # `:host { display: block; }` plus page-specific styles (tailwind @apply allowed after a @reference to styles.css)
  code.ts                # the C# snippet shown on the page
```

Registration: append your `ExampleEntry` to the right category in
`ClientApp/src/app/examples/registry.ts` (title/description keys and the TS bridge facade are
already pre-registered; shared files outside registry.ts stay untouched). If an edit fails because
the file changed under you, re-read it and retry.

Keys per example: `example.<id>.title` and `example.<id>.description` live in the shared
translation files (already registered). **Example-local UI strings never touch the shared
files**: create `i18n.ts` next to the component exporting both locales and merge them in the
component constructor:

```ts
// examples/<id>/i18n.ts
export const strings = {
  zh: { 'image-generation.prompt': '提示词' },
  en: { 'image-generation.prompt': 'Prompt' },
} as const;

// component constructor
this.i18n.registerExample(strings);
```

Never hardcode user-visible text in templates — every string goes through `i18n.t('key')` so
the zh/en toggle and dark/light classes keep working. Templates use tailwind utility classes;
the dark variant is class based (`dark:`).

## Backend bridge

One file per example group in `Bridge/` of the project, all
`internal static partial class Bridge`:

- Inputs: small DTO records under `Models/` (one type per file), deserialized with
  `JsonSerializerDefaults.Web` (camelCase) via `Bridge.Deserialize<T>`.
- Outputs:
  - Streaming examples: take `(string requestJson, string operationId, [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)`
    and push JSON event envelopes — `{ "type": "delta", ... }`, `{ "type": "done" }`,
    `{ "type": "cancelled" }`, `{ "type": "error", "message": ... }` — through the callback,
    then return. Use `BeginOperation`/`EndOperation` around the async work and catch
    `OperationCanceledException` + general exceptions into envelopes (see `Bridge.TextGeneration.cs`).
  - Non-streaming examples: return `Task<string>` with the result JSON, let exceptions throw
    (the frontend promise rejection shows the message).
- The `Action<string>` callback **must** carry the `[JSMarshalAs<JSType.Function<JSType.String>>]`
  attribute or the interop generator fails the build.
- Binary payloads (audio, images): use base64 strings inside the JSON — simple and fast enough
  for sample volumes. Join chunks after decoding them (see `Bridge.Speech.cs`): the base64
  strings of several chunks concatenated make an invalid string, the padding of a chunk only
  holds at its end.

Mirror every new bridge method in the frontend typed surface
`ClientApp/src/app/core/dotnet/bridge-api.ts`: add the PascalCase signature to the
`NamespaceExports` nested type (it must match the generated export exactly) and a camelCase wrapper
in `bridgeOf`.

The backend publishes trimmed (the framework assemblies are cut, this assembly and the SDK stay
whole, see the project file). Keep every JSON (de)serialization of bridge code on
`Bridge.Serialize` / `Bridge.Deserialize` and keep reflection out of it otherwise.

The envelopes keep null members (`JsonSerializerDefaults.Web` does not drop them): a delta that
carries no reasoning, e.g. while thinking is switched off, arrives as `"reasoning": null`. Pages
check stream parts for truthiness (`if (event.reasoning)`), never with `!== undefined`.

## Frontend patterns

- `DotnetService.load()` returns the typed `BridgeApi`; call it lazily (first run click), never
  in a constructor.
- Generate `operationId`s with `newOperationId()` and wire the cancel button to
  `bridge.cancel(id)` when the operation supports cancellation.
- Form state: plain `signal`s + `[(ngModel)]`, or `ReactiveFormsModule` with strongly typed
  `[formControl]="form.controls.x"` for bigger forms. Components are `OnPush`, zoneless.
- Write a signal with `.set()` / `.update()`: calling a signal with a value (`state(value)`) only
  reads it, the write is dropped without an error.
- Media helpers live under `ClientApp/src/app/shared/media/` when an example needs mic/camera/audio
  playback (realtime examples use these — capture in JS, protocol in C#).
- The page layout: description paragraph, demo section, then a `代码` section with
  `<app-code-block [code]="snippet" language="csharp" />`. Tabs (`演示/代码`) are only worth it
  when the page is long.

## C# snippet rules

`code.ts` shows what an SDK user would write in their own app — plain `DashScopeClient` usage,
no bridge or WASM references, following the style of the repo (no `!` negation, trailing
commas, no XML comments on sample code). Every snippet starts with the doc comment, then
`using Cnblogs.DashScope.Core;` and `var client = new DashScopeClient(apiKey);` — with a
`workspaceId:` only where .NET callers need the workspace as well, not for what is a browser
restriction alone. Comments in the snippets are English, prompts may be Chinese.

## What a page can not do

- Endpoints that answer no cross origin requests can not be called from the page at all, the
  browser blocks them before the request leaves: the OpenAI compatible endpoint of the decision
  model (`/compatible-mode/v1/systemone`) is one. Check the preflight with curl before building
  an example on an endpoint the site has not used yet.
- Some APIs answer cross origin requests only on the workspace domain
  (`{workspaceId}.cn-beijing.maas.aliyuncs.com`): speech synthesis with CosyVoice over HTTP and
  HappyOyster are served there only, and the shared domain answers the preflight of
  `GET /api/v1/models`, `GET /api/v1/uploads` and `POST /api/v1/tokenizer` with a 403 while the
  workspace domain echoes the origin. Their pages (speech synthesis, HappyOyster, the model list,
  tokenization) need a workspace id in the key dialog together with an API key created in that
  workspace, and say so in their intro.
- A browser sends no custom header with a websocket handshake either: the SDK authenticates with
  the api key as the `api_key` query parameter of the uri, which the Qwen-Audio-Live endpoint
  accepts (`/api-ws/v1/live`, workspace domain, the page `audio-live`). What the missing
  `X-DashScope-WorkSpace` header costs is the responses delegation of that endpoint: with an api
  key of another workspace than the one of the session every delegated task fails with an
  `InternalError`, so the page asks for a key created in the workspace for that mode.
- Model names, voices and session parameters belong to one model version and change with it.
  Take them from the Bailian docs or from a live probe (`docs/probe-notes.md` in the repo root
  records what was found), never from memory: the defaults of a page must run as they are.

## Verify before handing off

```bash
cd sample/Cnblogs.DashScope.WebSample/ClientApp
npm run build          # backend Debug publish + ng build must be green
```

The project is part of `Cnblogs.DashScope.Sdk.slnx`, so new bridge code is also compiled by
`dotnet build Cnblogs.DashScope.Sdk.slnx -v q --nologo` from the repo root. Run at least one real
invocation against DashScope with a configured key before considering the example done; pages of
the workspace domain need a workspace and its key.

A realtime page needs a microphone to run for real. A headless Chrome with a fake one does
without: launch it with `--headless=new`, `--remote-debugging-port`, a throwaway
`--user-data-dir`, `--use-fake-device-for-media-stream`, `--use-fake-ui-for-media-stream`,
`--autoplay-policy=no-user-gesture-required` and `--use-file-for-fake-audio-capture=<wav>` (16 kHz
mono pcm; the device loops the file and starts with the microphone, so put a few seconds of
silence in front of the speech, the session is not up yet, and a long one behind it), then drive
the page over the DevTools protocol. `Network.webSocketFrameSent` and `webSocketFrameReceived`
show what goes over the socket of the session, that is the evidence to keep. A tab that is not
in the foreground is throttled (its timers run about once a second, it receives no input) and
can not run a realtime page.

After changing the build properties of the backend project, delete its `bin/` and `obj/` before
publishing again: the linker outputs of an earlier configuration survive there and break the
runtime at boot (a `TypeLoadException` right after start).
