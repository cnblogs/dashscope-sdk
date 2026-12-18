# Cnblogs.DashScope.WebSample

Interactive, browser-only samples for the Cnblogs.DashScope.Sdk, deployed as a static site on
GitHub Pages (see issue #149). One project, two parts:

- **Backend**: this project, a .NET WebAssembly app (`Microsoft.NET.Sdk.WebAssembly`) that runs the
  real `Cnblogs.DashScope.Sdk` in the browser and exposes it to Angular through `[JSExport]` bridge
  methods (`Bridge/`). Every API request goes straight from the browser to DashScope — there is no
  middleman server.
- **Frontend**: `ClientApp/`, an Angular + TailwindCSS workspace, responsible for templates and
  rendering only.

The samples follow the grouping of the Bailian docs (text generation and visual understanding,
vision, speech, embeddings and rerank, omni-modal, applications, model management, and a few
more). The 36 pages each pair a runnable demo with the equivalent C# code.

## Prerequisites

- .NET 10 SDK
- Node.js 24+
- A DashScope API key (`sk-...`), entered in the app at runtime (never committed). Most pages run
  with a key of the default workspace. Five of them also need a workspace id together with an API
  key created in that workspace (the key dialog takes both) and say so in their intro: speech
  synthesis with CosyVoice, HappyOyster and the live voice agent are only served on the workspace
  domain, and the model list and tokenization endpoints answer cross origin requests only there.
  The responses delegation of the live voice agent goes further and fails with a key of another
  workspace (see "Browser limitations").

## Commands

The site is built by the npm scripts of `ClientApp/`:

```bash
cd sample/Cnblogs.DashScope.WebSample/ClientApp

npm ci
npm run dev          # publishes the backend (Debug) and starts ng serve on http://localhost:4200
npm run build:pages  # Release publish + production Angular build into dist/
```

`npm run build:backend` publishes this project and stages the .NET WebAssembly runtime files into
`ClientApp/public/_framework` (gitignored), where the Angular build picks them up as regular static
assets. Re-run it after changing backend or SDK code; `ng serve` does not watch the .NET output.

The project is part of `Cnblogs.DashScope.Sdk.slnx`: building the solution compiles the C# of the
backend like that of any other project (it needs the .NET SDK only, no Node.js), so an SDK change
that breaks the bridge shows up there. That build never reads `ClientApp/`, only the npm scripts
above build the site.

The backend publishes trimmed: the linker cuts the framework assemblies, while the backend and the
SDK assemblies stay whole and the reflection based JSON serialization of the SDK stays enabled
(`PublishTrimmed`, `JsonSerializerIsReflectionEnabledByDefault` and the `TrimmerRootAssembly` items
of the project file). The runtime of a production build is 17.2 MB uncompressed (4.8 MB as the
brotli copies the publish emits next to it) instead of 33.8 MB (9.6 MB), for about 19 MB of site
in total. Bridge code therefore serializes JSON only through `Bridge.Serialize` and
`Bridge.Deserialize`.

After changing build properties of the backend project, delete its `bin/` and `obj/` first: the
linker outputs of the earlier configuration survive there and break the runtime at boot.

## Browser limitations

- A browser sends no custom header with a websocket handshake. The SDK puts the API key into
  the uri as its `api_key` query parameter instead (see "Browser (WebAssembly)" in the SDK
  README), and data compliance inspection is not available for websocket connections.
- For the same reason the responses delegation of the live voice agent page (`audio-live`) needs
  an API key created in the workspace of the session: outside a browser the SDK names the
  workspace in the `X-DashScope-WorkSpace` header, which makes a key of another workspace work
  there; without the header the service fails every delegated task with an `InternalError`.
- Endpoints that answer no cross origin requests can not be called from the page. The decision
  model (`/compatible-mode/v1/systemone`) is one, which is why the site has no page for it;
  `GET /api/v1/models` and `POST /api/v1/tokenizer` answer cross origin requests on the
  workspace domain only (see the prerequisites).

## Deployment

`.github/workflows/deploy-web-sample.yml` builds both parts on `main`, through the npm scripts of
`ClientApp/`, and publishes the Angular dist (with the staged `_framework` folder) to GitHub Pages
at `/dashscope-sdk/`. The pages deployment needs the repo to have GitHub Pages configured with the
"GitHub Actions" source.

Deep links use hash routing, so static hosting works without rewrites.

## Security notes

- The site is static; the API key lives in the visitor's browser (localStorage only when
  "remember" is checked) and is sent only to DashScope (`dashscope.aliyuncs.com` and the
  workspace domains).
- The websocket connections of the realtime pages carry the key in their address, which the
  network tools of the browser show.
- The header dialog can exchange the permanent key for a
  [temporary API key](https://help.aliyun.com/zh/model-studio/generate-temporary-api-key)
  (hourly expiry) — the recommended way to demo the site.
