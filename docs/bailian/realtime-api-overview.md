> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Realtime API 概述

> 了解 Realtime API 支持的模型、接入方式、鉴权流程及现有教程和 Demo。

<meta property="og:title" content="Realtime API 概述" />

<style>/\* Code remains a normal fenced block. Each host supplies highlighting and copy. \*/ .rkb-code-group \{   --rkb-code-current-border: var(--rkb-code-border-light, var(--adoc-color-border, #d1d7e2));   --rkb-code-current-header: var(--rkb-code-header-light, transparent);   --rkb-code-current-background: var(--rkb-code-background-light, #f9fafd);   --rkb-code-current-color: var(--rkb-code-color-light, var(--adoc-color-text, #202632));   --rkb-code-current-muted: var(--rkb-code-muted-light, var(--adoc-color-text-secondary, #596575));   --rkb-code-current-accent: var(--rkb-code-accent-light, var(--adoc-color-primary, #2563eb));   --rkb-code-current-toolbar-height: 44px;   position: relative; box-sizing: border-box; min-width: 0; max-width: 100%;   margin: 16px 0 24px; padding: var(--rkb-code-inset, 8px);   border: var(--rkb-code-border-width, 1px) solid var(--rkb-code-current-border);   border-radius: var(--rkb-code-radius, 16px);   background: var(--rkb-code-surface-light, var(--adoc-color-bg, #fff)); color: var(--rkb-code-current-color);   font-family: inherit; } .rkb-code-group:first-child \{ margin-top: 0; } .rkb-code-group:last-child \{ margin-bottom: 0; } .rkb-code-group > .rkb-code-toolbar \{   display: flex; align-items: center; justify-content: space-between; gap: 12px;   box-sizing: border-box; min-width: 0; min-height: var(--rkb-code-current-toolbar-height); margin: 0; padding: 4px 46px 4px 16px;   border-bottom: 0;   border-radius: var(--rkb-code-radius, 16px) var(--rkb-code-radius, 16px) 0 0;   background: var(--rkb-code-current-header); } .rkb-code-group .rkb-code-title \{ min-width: 0; font-size: 12px; font-weight: 500; line-height: 1.5; overflow-wrap: anywhere; } .rkb-code-group > .rkb-code-toolbar > select.rkb-code-select \{   box-sizing: border-box; flex: 0 1 auto; width: var(--rkb-code-select-width, auto); max-width: 100%; min-width: 0; field-sizing: content;   min-height: 30px; margin: 0 0 0 auto; padding: 4px 26px 4px 10px;   border: 1px solid transparent; border-radius: 10px;   background: transparent; color: var(--rkb-code-current-muted);   font-family: inherit; font-size: 12px; font-weight: 500; line-height: 1.5; cursor: pointer; appearance: none;   background-image: url("data:image/svg+xml,%3Csvg%20xmlns%3D%27http%3A%2F%2Fwww\.w3.org%2F2000%2Fsvg%27%20viewBox%3D%270%200%2016%2016%27%3E%3Cpath%20d%3D%27m5%206%203-3%203%203M5%2010l3%203%203-3%27%20fill%3D%27none%27%20stroke%3D%27%23737b88%27%20stroke-width%3D%271.5%27%20stroke-linecap%3D%27round%27%20stroke-linejoin%3D%27round%27%2F%3E%3C%2Fsvg%3E");   background-position: right 6px center; background-size: 14px; background-repeat: no-repeat; } .rkb-code-group > .rkb-code-toolbar > select.rkb-code-select:hover \{ background-color: rgb(127 127 127 / 8%); color: var(--rkb-code-current-accent); } .rkb-code-group > .rkb-code-toolbar > select.rkb-code-select:focus-visible \{ outline: 2px solid var(--rkb-code-current-accent); outline-offset: 2px; } .rkb-code-group > .rkb-code-panels, .rkb-code-group > .rkb-code-panels > .rkb-code-panel \{ min-width: 0; max-width: 100%; margin: 0; padding: 0; } .rkb-code-group .rkb-code-caption \{ display: block; margin: 0; padding: 10px 16px 0; font-size: 12px; color: var(--rkb-code-current-muted); } /\* The zero-script fallback shows every example if :has is unavailable. \*/ @supports selector(:has(\*)) \{   .rkb-code-group > .rkb-code-panels > .rkb-code-panel \{ display: none; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="1"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(1 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="2"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(2 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="3"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(3 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="4"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(4 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="5"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(5 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="6"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(6 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="7"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(7 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="8"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(8 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="9"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(9 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="10"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(10 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="11"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(11 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="12"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(12 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="13"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(13 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="14"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(14 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="15"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(15 of .rkb-code-panel) \{ display: block; }   .rkb-code-group:has(> .rkb-code-toolbar > .rkb-code-select > option\[value="16"]:checked) > .rkb-code-panels > .rkb-code-panel:nth-child(16 of .rkb-code-panel) \{ display: block; } } /\* Keep toolbar actions outside the scrolling code viewport. \*/ .rkb-code-group .rkb-code-panel > :is(.code-block, .help-code-block) \{   position: static; min-width: 0; max-width: 100%; margin: 0; padding: 0;   border: 0; border-radius: var(--rkb-code-inner-radius, 12px);   background: transparent; box-shadow: none; overflow: visible; } .rkb-code-group .rkb-code-panel \[data-component-part="code-block-root"] \{   box-sizing: border-box; width: 100%; min-width: 0; max-width: 100%;   max-height: var(--rkb-code-max-height, none); margin: 0; padding: var(--rkb-code-padding, 16px);   border-radius: var(--rkb-code-inner-radius, 12px);   background: var(--rkb-code-current-background) !important; overflow: auto;   font-size: var(--rkb-code-font-size, 14px); line-height: 1.5; } .rkb-code-group .rkb-code-panel pre \{   min-width: 0; margin: 0; border: 0; border-radius: 0;   font-size: var(--rkb-code-font-size, 14px); line-height: 1.5; white-space: pre; overflow-wrap: normal; word-break: normal;   background: transparent !important; } .rkb-code-group .rkb-code-panel pre code \{ font-size: inherit; line-height: inherit; white-space: pre; overflow-wrap: normal; word-break: normal; } .rkb-code-group .rkb-code-panel \[data-component-part="code-block-root"] > div \{ line-height: inherit; } /\* Almond fixes these offsets with !important; override only inside this module. \*/ .rkb-code-group .rkb-code-panel \[data-floating-buttons] \{ position: absolute; top: var(--rkb-code-copy-top, calc(var(--rkb-code-inset, 8px) + (var(--rkb-code-current-toolbar-height) - 28px) / 2)) !important; right: var(--rkb-code-copy-right, calc(var(--rkb-code-inset, 8px) + 10px)) !important; margin: 0; padding: 0; z-index: 2; } .rkb-code-group .rkb-code-panel \[data-floating-buttons] > :not(:has(\[data-testid="copy-code-button"])), .rkb-code-group .rkb-code-panel \[data-fade-overlay] \{ display: none; } .rkb-code-group .rkb-code-panel \[data-floating-buttons] > :has(\[data-testid="copy-code-button"]) \{ opacity: 1; margin: 0; padding: 0 !important; border: 0; background: transparent; box-shadow: none; } .rkb-code-group .rkb-code-panel \[data-testid="copy-code-button"] \{ width: 28px; height: 28px; padding: 0; color: var(--rkb-code-current-muted); background: transparent; opacity: 1; } .rkb-code-group .rkb-code-panel \[data-testid="copy-code-button"]:focus-visible \{ outline: 2px solid var(--rkb-code-current-accent); outline-offset: 2px; } /\* Classic CodeGroup tabs use the same code source and copy adapter as dropdowns. \*/ .rkb-code-group.rkb-code-group-tabs \{   display: flex; flex-wrap: wrap; align-items: stretch;   padding-right: calc(var(--rkb-code-inset, 8px) + 40px); } .rkb-code-group-tabs > input.rkb-code-state \{ position: absolute; width: 1px; height: 1px; margin: 0; padding: 0; border: 0; opacity: 0; clip-path: inset(50%); overflow: hidden; } .rkb-code-group-tabs > label.rkb-code-label \{   order: 0; display: flex; align-items: center; box-sizing: border-box; min-height: var(--rkb-code-current-toolbar-height); max-width: 100%;   margin: 0 4px 0 0; padding: 10px 6px; border: 0; border-bottom: 2px solid transparent;   color: var(--rkb-code-current-muted); background: transparent; font-family: inherit; font-size: 12px; font-weight: 500; line-height: 22px;   overflow-wrap: anywhere; cursor: pointer; } .rkb-code-group-tabs > label.rkb-code-label:first-of-type \{ margin-left: 10px; } .rkb-code-group-tabs > label.rkb-code-label:hover \{ color: var(--rkb-code-current-accent); } .rkb-code-group-tabs > input:checked + label.rkb-code-label \{ color: var(--rkb-code-current-accent); border-bottom-color: currentColor; } .rkb-code-group-tabs > input:focus-visible + label.rkb-code-label \{ outline: 2px solid var(--rkb-code-current-accent); outline-offset: -2px; } .rkb-code-group-tabs > .rkb-code-panel \{ display: none; order: 1; min-width: 0; flex: 0 0 calc(100% + 40px); max-width: calc(100% + 40px); margin: 0 -40px 0 0; } .rkb-code-group-tabs > input:checked + label + .rkb-code-panel \{ display: block; } /\* The portal's own rule uses high specificity. Hide every action except copy in this scope. \*/ .markdown-body .rkb-code-group .rkb-code-panel .help-code-block .code-tools .right-tools > :not(.copy-btn, .help-code-block-success) \{ display: none !important; } /\* Help Center wraps each pre after publication; retain its existing copy handler. \*/ .markdown-body .rkb-code-group .rkb-code-panel .help-code-block \{ position: static; margin: 0; padding: 0; border: 0; background: transparent; overflow: visible; } .markdown-body .rkb-code-group .rkb-code-panel .help-code-block > pre, .markdown-body .rkb-code-group .rkb-code-panel > pre \{   box-sizing: border-box; max-width: 100%; max-height: var(--rkb-code-max-height, none);   margin: 0; padding: var(--rkb-code-padding, 16px); overflow: auto;   border: 0; border-radius: var(--rkb-code-inner-radius, 12px);   font-size: var(--rkb-code-font-size, 14px); line-height: 1.5;   background: var(--rkb-code-current-background) !important; } .markdown-body .rkb-code-group .rkb-code-panel .help-code-block > .code-tools \{   position: absolute; top: var(--rkb-code-copy-top, calc(var(--rkb-code-inset, 8px) + (var(--rkb-code-current-toolbar-height) - 28px) / 2)); right: var(--rkb-code-copy-right, calc(var(--rkb-code-inset, 8px) + 10px)); left: auto; display: flex;   width: auto; height: 28px; margin: 0; padding: 0; border: 0; background: transparent; box-shadow: none; z-index: 2; } .markdown-body .rkb-code-group .rkb-code-panel .code-tools .left-tools, .markdown-body .rkb-code-group .rkb-code-panel .right-tools > :not(.copy-btn, .help-code-block-success) \{ display: none; } .markdown-body .rkb-code-group .rkb-code-panel .code-tools .right-tools \{ display: flex; float: none; align-items: center; gap: 0; margin: 0; padding: 0; } /\* Restyle the existing portal copy control; keep its click handler and success feedback. \*/ .markdown-body .rkb-code-group .rkb-code-panel .help-code-block .code-tools .right-tools .copy-btn \{   display: inline-flex; align-items: center; justify-content: center;   width: 28px; height: 28px; margin: 0; padding: 0;   border: 0; border-radius: 6px; background: transparent;   color: var(--rkb-code-copy-color, #a8a29e); cursor: pointer; } .markdown-body .rkb-code-group .rkb-code-panel .help-code-block .code-tools .right-tools .copy-btn::before \{   content: "" !important; display: block; width: 16px; height: 16px; flex: 0 0 16px;   margin: 0; padding: 0; background-color: currentColor;   mask: url("data:image/svg+xml,%3Csvg%20xmlns%3D%22http%3A%2F%2Fwww\.w3.org%2F2000%2Fsvg%22%20viewBox%3D%220%200%2018%2018%22%3E%3Cpath%20d%3D%22M14.25%205.25H7.25C6.14543%205.25%205.25%206.14543%205.25%207.25V14.25C5.25%2015.3546%206.14543%2016.25%207.25%2016.25H14.25C15.3546%2016.25%2016.25%2015.3546%2016.25%2014.25V7.25C16.25%206.14543%2015.3546%205.25%2014.25%205.25Z%22%20fill%3D%22none%22%20stroke%3D%22black%22%20stroke-width%3D%221.5%22%20stroke-linecap%3D%22round%22%20stroke-linejoin%3D%22round%22%2F%3E%3Cpath%20d%3D%22M2.80103%2011.998L1.77203%205.07397C1.61003%203.98097%202.36403%202.96397%203.45603%202.80197L10.38%201.77297C11.313%201.63397%2012.19%202.16297%2012.528%203.00097%22%20fill%3D%22none%22%20stroke%3D%22black%22%20stroke-width%3D%221.5%22%20stroke-linecap%3D%22round%22%20stroke-linejoin%3D%22round%22%2F%3E%3C%2Fsvg%3E") center / contain no-repeat;   pointer-events: none; } .markdown-body .rkb-code-group .rkb-code-panel .help-code-block .code-tools .right-tools .copy-btn:hover \{   color: var(--rkb-code-current-muted); } .markdown-body .rkb-code-group .rkb-code-panel .help-code-block-success \{ position: absolute; top: -30px; right: 0; white-space: nowrap; } .rkb-code-group > .help-letter-space:empty, .rkb-code-group > .rkb-code-panels > .help-letter-space:empty \{ display: none; } :where(.dark, \[data-theme="dark"]) .rkb-code-group \{   --rkb-code-current-border: var(--rkb-code-border-dark, var(--adoc-color-border, #384151));   --rkb-code-current-header: var(--rkb-code-header-dark, transparent);   --rkb-code-current-background: var(--rkb-code-background-dark, #0b0c0e);   --rkb-code-current-color: var(--rkb-code-color-dark, var(--adoc-color-text, #e6edf3));   --rkb-code-current-muted: var(--rkb-code-muted-dark, var(--adoc-color-text-secondary, #a3aab5));   --rkb-code-current-accent: var(--rkb-code-accent-dark, var(--adoc-color-primary, #8ab4ff));   color-scheme: dark; background: var(--rkb-code-surface-dark, var(--adoc-color-bg, #14171d)); } @media (max-width: 639px) \{   .rkb-code-group \{ --rkb-code-current-toolbar-height: 48px; }   .rkb-code-group > .rkb-code-toolbar > select.rkb-code-select \{ min-height: 32px; }   .rkb-code-group > .rkb-code-toolbar \{ padding-left: 16px; gap: 8px; } } @media print \{   .rkb-code-group \{ border: 0; }   .rkb-code-group.rkb-code-group-tabs \{ display: block; padding: 0; }   .rkb-code-group-tabs > .rkb-code-panel \{ max-width: 100%; margin: 0; }   .rkb-code-group > .rkb-code-toolbar > select.rkb-code-select,   .rkb-code-group \[data-floating-buttons], .markdown-body .rkb-code-group .code-tools \{ display: none; }   .rkb-code-group > .rkb-code-panels > .rkb-code-panel, .rkb-code-group-tabs > .rkb-code-panel \{ display: block !important; }   .rkb-code-group .rkb-code-panel \[data-component-part="code-block-root"],   .markdown-body .rkb-code-group .rkb-code-panel .help-code-block > pre,   .markdown-body .rkb-code-group .rkb-code-panel > pre \{ max-height: none; overflow: visible; } }</style>

Realtime API 支持实时多模态交互、语音识别、语音合成、语音对话和音视频翻译。先查找所需模型支持的接入方式，再根据应用场景选择并进入对应的接入文档。

## 模型与协议支持 <span id="rtov-s02h2" />

<span id="选择模型" />

下表列出各模型和应用支持的协议。点击“支持”查看对应的接入文档。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "15%" }} />

    <col style={{ width: "25%" }} />

    <col style={{ width: "20%" }} />

    <col style={{ width: "20%" }} />

    <col style={{ width: "20%" }} />
  </colgroup>

  <thead>
    <tr>
      <th style={{ verticalAlign: "top" }}>
        <strong>模型/应用类型</strong>
      </th>

      <th style={{ verticalAlign: "top" }}>
        <strong>模型</strong>
      </th>

      <th style={{ verticalAlign: "top" }}>
        <strong>WebSocket</strong>
      </th>

      <th style={{ verticalAlign: "top" }}>
        <strong>WebRTC</strong>
      </th>

      <th style={{ verticalAlign: "top" }}>
        <strong>AOQ</strong>
      </th>
    </tr>
  </thead>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        [实时全模态](/zh/model-studio/omni-realtime-api-directory)
      </td>

      <td style={{ verticalAlign: "top" }}>
        qwen3.8-omni-flash-realtime、qwen3.5-omni-plus-realtime、qwen3.5-omni-flash-realtime
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/omni-realtime-websocket-access)
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/omni-realtime-webrtc-access)
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/omni-realtime-aoq-access)
      </td>
    </tr>

    <tr>
      <td rowSpan={2} style={{ verticalAlign: "top" }}>
        [实时语音合成](/zh/model-studio/realtime-tts-model-apis)
      </td>

      <td style={{ verticalAlign: "top" }}>
        qwen-audio-3.1-tts-plus、qwen-audio-3.1-tts-flash、qwen-audio-3.0-tts-flash、qwen-audio-3.0-tts-plus
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/qwen-audio-tts-websocket-api)
      </td>

      <td style={{ verticalAlign: "top" }}>
        不支持
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/qwen-audio-tts-aoq-access)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        CosyVoice系列模型
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/cosyvoice-websocket-api)
      </td>

      <td style={{ verticalAlign: "top" }}>
        不支持
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/cosyvoice-aoq-access)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        [实时语音识别](/zh/model-studio/realtime-asr-model-apis)
      </td>

      <td style={{ verticalAlign: "top" }}>
        qwen-audio-3.1-asr-flash-message、qwen-audio-3.1-asr-flash-streaming、qwen-audio-3.0-asr-flash-streaming、Fun-ASR-Realtime系列模型
      </td>

      <td style={{ verticalAlign: "top" }}>
        [Qwen-Audio-ASR-Message](/zh/model-studio/qwen-asr-message-websocket-api)

        [Qwen-Audio-ASR-Streaming](/zh/model-studio/qwen-audio-asr-streaming-websocket-api)

        [Fun-ASR-Realtime](/zh/model-studio/fun-asr-realtime-websocket-api)
      </td>

      <td style={{ verticalAlign: "top" }}>
        不支持
      </td>

      <td style={{ verticalAlign: "top" }}>
        [Qwen-Audio-ASR-Message](/zh/model-studio/qwen-asr-message-aoq-access)

        [Qwen-Audio-ASR-Streaming](/zh/model-studio/qwen-audio-asr-streaming-aoq-access)

        [Fun-ASR-Realtime](/zh/model-studio/fun-asr-realtime-aoq-access)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        [实时语音对话](/zh/model-studio/audio-realtime-api-directory)
      </td>

      <td style={{ verticalAlign: "top" }}>
        qwen-audio-3.1-realtime-plus、qwen-audio-3.1-realtime-flash、qwen-audio-3.0-realtime-plus、qwen-audio-3.0-realtime-flash
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/audio-realtime-websocket-access)
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/audio-realtime-webrtc-access)
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/audio-realtime-aoq-access)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        [Qwen-Audio-Live](/zh/model-studio/qwen-audio-live-api-directory)
      </td>

      <td style={{ verticalAlign: "top" }}>
        `qwen-audio-3.1-live`
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/qwen-audio-live-websocket-access)
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/qwen-audio-live-webrtc-access)
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/qwen-audio-live-aoq-access)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        [实时语音翻译](/zh/model-studio/livetranslate-realtime-api-directory)
      </td>

      <td style={{ verticalAlign: "top" }}>
        Qwen-Livetranslate-Realtime 系列模型
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/livetranslate-realtime-websocket-access)
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/livetranslate-realtime-webrtc-access)
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/livetranslate-realtime-aoq-access)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        [多模态开发套件](/zh/model-studio/multimodal-products-overview)
      </td>

      <td style={{ verticalAlign: "top" }}>
        multimodal-dialog
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/multimodal-interaction-protocol)
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/best-practice-webrtc-multimodal-dialog)
      </td>

      <td style={{ verticalAlign: "top" }}>
        [支持](/zh/model-studio/multimodal-aoq-access#aoq)
      </td>
    </tr>
  </tbody>
</table>

<Note>
  模型的名称、上下文、价格、快照版本等信息请参见[阿里云百炼控制台](https://bailian.console.aliyun.com/cn-beijing/)；并发限流条件请参考[限流](/zh/model-studio/rate-limit)。
</Note>

## 按模型查找 WebSocket SDK <span id="websocket-sdk" />

| 模型                          | 开发语言和平台                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| --------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Qwen-Omni-Realtime          | [Python](/zh/model-studio/realtime-websocket-python-sdk-qwen-omni-realtime) · [Java](/zh/model-studio/omni-realtime-java-sdk) · [C#](/zh/model-studio/omni-realtime-csharp-sdk)                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| Qwen-Audio-ASR-Streaming    | [Python](/zh/model-studio/qwen-audio-asr-streaming-websocket-sdk-python) · [Java](/zh/model-studio/qwen-audio-asr-streaming-websocket-sdk-java) · [Node.js](/zh/model-studio/qwen-audio-asr-streaming-websocket-sdk-nodejs) · [C#](/zh/model-studio/qwen-audio-asr-streaming-websocket-sdk-csharp) · [Android](/zh/model-studio/qwen-audio-asr-streaming-websocket-sdk-android) · [iOS](/zh/model-studio/qwen-audio-asr-streaming-websocket-sdk-ios) · [HarmonyOS](/zh/model-studio/qwen-audio-asr-streaming-websocket-sdk-harmonyos) · [Flutter](/zh/model-studio/qwen-audio-asr-streaming-websocket-sdk-flutter) |
| Qwen-Audio-ASR-Message      | [Python](/zh/model-studio/qwen-asr-message-websocket-sdk-python) · [Java](/zh/model-studio/qwen-asr-message-websocket-sdk-java) · [Node.js](/zh/model-studio/qwen-asr-message-websocket-sdk-nodejs) · [C#](/zh/model-studio/qwen-asr-message-websocket-sdk-csharp) · [Android](/zh/model-studio/qwen-asr-message-websocket-sdk-android) · [iOS](/zh/model-studio/qwen-asr-message-websocket-sdk-ios) · [HarmonyOS](/zh/model-studio/qwen-asr-message-websocket-sdk-harmonyos) · [Flutter](/zh/model-studio/qwen-asr-message-websocket-sdk-flutter)                                                                 |
| Fun-ASR-Realtime            | [Python](/zh/model-studio/fun-asr-realtime-websocket-sdk-python) · [Java](/zh/model-studio/fun-asr-realtime-websocket-sdk-java) · [C#](/zh/model-studio/fun-asr-realtime-csharp-sdk) · [Android](/zh/model-studio/fun-asr-realtime-websocket-sdk-android) · [iOS](/zh/model-studio/fun-asr-realtime-websocket-sdk-ios) · [HarmonyOS](/zh/model-studio/fun-asr-realtime-websocket-sdk-harmonyos) · [Flutter](/zh/model-studio/fun-asr-realtime-websocket-sdk-flutter)                                                                                                                                               |
| Qwen-ASR-Realtime           | [Python](/zh/model-studio/realtime-websocket-python-sdk-qwen-asr-realtime) · [Java](/zh/model-studio/qwen-asr-realtime-java-sdk)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| Paraformer                  | [Python](/zh/model-studio/realtime-websocket-python-sdk-paraformer) · [Java](/zh/model-studio/paraformer-real-time-speech-recognition-java-sdk) · [C#](/zh/model-studio/paraformer-realtime-csharp-sdk) · [Android](/zh/model-studio/android-sdk-for-paraformer-real-time-service) · [iOS](/zh/model-studio/ios-sdk-for-paraformer-real-time-service) · [HarmonyOS](/zh/model-studio/harmonyos-sdk-for-paraformer-real-time-service) · [Flutter](/zh/model-studio/realtime-websocket-flutter-sdk-paraformer)                                                                                                       |
| Qwen-Audio-TTS              | [Python](/zh/model-studio/qwen-audio-tts-websocket-sdk-python) · [Java](/zh/model-studio/qwen-audio-tts-websocket-sdk-java) · [Node.js](/zh/model-studio/qwen-audio-tts-nodejs-sdk) · [C#](/zh/model-studio/qwen-audio-tts-websocket-sdk-csharp) · [Android](/zh/model-studio/qwen-audio-tts-websocket-sdk-android) · [iOS](/zh/model-studio/qwen-audio-tts-websocket-sdk-ios) · [HarmonyOS](/zh/model-studio/qwen-audio-tts-websocket-sdk-harmonyos) · [Flutter](/zh/model-studio/qwen-audio-tts-websocket-sdk-flutter)                                                                                           |
| CosyVoice                   | [Python](/zh/model-studio/cosyvoice-websocket-sdk-python) · [Java](/zh/model-studio/cosyvoice-websocket-sdk-java) · [C#](/zh/model-studio/cosyvoice-websocket-sdk-csharp) · [Android](/zh/model-studio/cosyvoice-websocket-sdk-android) · [iOS](/zh/model-studio/cosyvoice-websocket-sdk-ios) · [HarmonyOS](/zh/model-studio/cosyvoice-websocket-sdk-harmonyos) · [Flutter](/zh/model-studio/cosyvoice-websocket-sdk-flutter)                                                                                                                                                                                      |
| Qwen-TTS-Realtime           | [Python](/zh/model-studio/realtime-websocket-python-sdk-qwen-tts-realtime) · [Java](/zh/model-studio/qwen-tts-realtime-java-sdk)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| Sambert                     | [Python](/zh/model-studio/realtime-websocket-python-sdk-sambert) · [Java](/zh/model-studio/sambert-java-sdk) · [C#](/zh/model-studio/sambert-csharp-sdk) · [Android](/zh/model-studio/sambert-android-sdk) · [iOS](/zh/model-studio/sambert-ios-sdk) · [HarmonyOS](/zh/model-studio/sambert-harmonyos-sdk) · [Flutter](/zh/model-studio/realtime-websocket-flutter-sdk-sambert)                                                                                                                                                                                                                                    |
| Qwen-Audio-Realtime         | [Node.js](/zh/model-studio/qwen-audio-realtime-nodejs-sdk) · [C#](/zh/model-studio/qwen-audio-realtime-csharp-sdk) · [Android](/zh/model-studio/android-sdk-for-qwen-audio-realtime-service) · [iOS](/zh/model-studio/ios-sdk-for-qwen-audio-realtime-service) · [HarmonyOS](/zh/model-studio/harmonyos-sdk-for-qwen-audio-realtime-service) · [Flutter](/zh/model-studio/realtime-websocket-flutter-sdk-qwen-audio-realtime)                                                                                                                                                                                      |
| Qwen-LiveTranslate-Realtime | [Python](/zh/model-studio/realtime-websocket-python-sdk-qwen-livetranslate-realtime) · [Java](/zh/model-studio/qwen-livetranslate-java-sdk) · [C#](/zh/model-studio/qwen-livetranslate-csharp-sdk) · [Flutter](/zh/model-studio/realtime-websocket-flutter-sdk-qwen-livetranslate-realtime)                                                                                                                                                                                                                                                                                                                        |

**C# 通用参考**  [SDK简介](/zh/model-studio/csharp-sdk) · [接口与事件](/zh/model-studio/csharp-sdk-methods-and-events)

## 接入方式选择 <span id="rtov-protocol-selection" /> <span id="协议选型" />

Realtime API 支持 WebSocket、WebRTC 和 AOQ（AI over QUIC）三种接入方式。可用方式及输入、输出能力以所选模型的接入文档为准。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "25%" }} />

    <col style={{ width: "25%" }} />

    <col style={{ width: "25%" }} />

    <col style={{ width: "25%" }} />
  </colgroup>

  <thead>
    <tr>
      <th style={{ verticalAlign: "top" }}>
        <strong>维度</strong>
      </th>

      <th style={{ verticalAlign: "top" }}>
        <strong>WebSocket</strong>
      </th>

      <th style={{ verticalAlign: "top" }}>
        <strong>WebRTC</strong>
      </th>

      <th style={{ verticalAlign: "top" }}>
        <strong>AOQ</strong>
      </th>
    </tr>
  </thead>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        适用场景
      </td>

      <td style={{ verticalAlign: "top" }}>
        实时语音和多模态交互、服务端集成、快速原型验证
      </td>

      <td style={{ verticalAlign: "top" }}>
        浏览器实时音视频交互、已有 WebRTC 基础设施的应用
      </td>

      <td style={{ verticalAlign: "top" }}>
        需要弱网优化及音视频、模型事件协同传输的原生应用
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        浏览器兼容性
      </td>

      <td style={{ verticalAlign: "top" }}>
        原生支持；需满足对应接口的鉴权要求
      </td>

      <td style={{ verticalAlign: "top" }}>
        原生支持
      </td>

      <td style={{ verticalAlign: "top" }}>
        当前 AOQ SDK 不提供浏览器接入
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        回声消除/降噪
      </td>

      <td style={{ verticalAlign: "top" }}>
        由客户端使用的音频采集与处理组件提供
      </td>

      <td style={{ verticalAlign: "top" }}>
        由浏览器或 WebRTC 客户端提供，依平台与配置而定
      </td>

      <td style={{ verticalAlign: "top" }}>
        以所用平台的 AOQ SDK 音频配置为准
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        端侧平台支持
      </td>

      <td style={{ verticalAlign: "top" }}>
        全平台（任何支持 WebSocket 的环境）
      </td>

      <td style={{ verticalAlign: "top" }}>
        浏览器、移动端
      </td>

      <td style={{ verticalAlign: "top" }}>
        移动端、桌面端和 Linux，详见 [AOQ SDK 下载](/zh/model-studio/realtime-sdk-download#sdkdl-h2-aoq)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        Token Plan
      </td>

      <td style={{ verticalAlign: "top" }}>
        支持
      </td>

      <td style={{ verticalAlign: "top" }}>
        支持
      </td>

      <td style={{ verticalAlign: "top" }}>
        支持
      </td>
    </tr>
  </tbody>
</table>

- <strong>WebSocket</strong>：适用于实时语音和多模态交互、服务端集成及原型验证。通过 DashScope SDK 可快速实现实时语音对话。
- <strong>WebRTC</strong>：适用于需要浏览器原生支持或已有 WebRTC 基础设施的实时音视频交互。
- <strong>AOQ</strong>：AOQ 基于 QUIC，面向弱网下的实时交互进行优化，支持音视频与模型事件分轨传输，适用于需要集成媒体采集、编解码和播放能力的原生应用。

## 接入准备 <span id="conn-connection-options" />

<span id="接入概览" />

<span id="选择接入方式" />

<span id="接入方式" />

<span id="前提条件" />

<span id="e0343a5555n5u" />

<span id="通过-aoq-接入" />

<span id="conn-aoq-title" />

<span id="conn-aoq-seq-title" />

<span id="conn-aoq-create-title" />

<span id="conn-aoq-audio-title" />

<span id="conn-aoq-token-title" />

<span id="conn-aoq-codec-title" />

<span id="conn-aoq-session-title" />

<span id="conn-aoq-updated-title" />

<span id="conn-aoq-disconnect-title" />

<span id="aoq-接入" />

<span id="通过-webrtc-接入" />

<span id="conn-rtc-title" />

<span id="conn-rtc-seq-title" />

<span id="conn-rtc-connect-title" />

<span id="conn-rtc-config-title" />

<span id="conn-rtc-media-title" />

<span id="conn-rtc-demo-title" />

<span id="conn-rtc-demo-prereq-title" />

<span id="conn-rtc-demo-run-title" />

<span id="conn-rtc-auth-params" />

<span id="conn-rtc-initialize" />

<span id="conn-rtc-media-example" />

<span id="conn-rtc-channel-create" />

<span id="conn-rtc-connect-code" />

<span id="conn-rtc-event-example" />

<span id="conn-rtc-release" />

<span id="conn-rtc-data-channel" />

<span id="conn-rtc-data-code" />

<span id="webrtc-接入" />

<span id="通过-websocket-接入" />

<span id="conn-ws-title" />

<span id="websocket-接入" />

<span id="tkauth-get-apikey-title" />

<span id="步骤-1-开通百炼服务" />

<span id="tkauth-get-apikey-step1-title" />

<span id="步骤-2-创建-api-key" />

<span id="tkauth-get-apikey-step2-title" />

<span id="获取-api-key" />

确认[调用地域和接入域名](/zh/model-studio/regions)，获取该地域和业务空间对应的 [API Key](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)。

<Note>
  首次使用时，按控制台提示开通服务。创建后请立即复制并妥善保存 API Key，通过环境变量管理，勿嵌入客户端或提交到代码仓库。
</Note>

使用 AOQ 时，按客户端平台下载 [AOQ SDK](/zh/model-studio/realtime-sdk-download#sdkdl-h2-aoq)。

### 鉴权方式 <span id="tkauth-authentication-methods" />

Realtime API 使用 API Key 进行身份认证。无论选择 AOQ、WebRTC 还是 WebSocket 协议接入，均通过 HTTP 请求头中的 `Authorization` 字段携带 Bearer Token 完成身份验证。

WebRTC 和 WebSocket 在建连时鉴权；AOQ 在 AppServer 请求连接凭证时使用 API Key 鉴权，客户端随后使用临时 Token 建连。连接建立后的数据传输无需重复鉴权。

### 建连鉴权详解 <span id="tkauth-auth-detail-title" />

<span id="aoq-协议鉴权" />

<span id="tkauth-aoq-title" />

<span id="webrtc-协议鉴权" />

<span id="tkauth-webrtc-title" />

<span id="websocket-协议鉴权" />

<span id="tkauth-websocket-title" />

<Tabs>
  <Tab title="WebSocket">
    WebSocket 在建立连接时通过 HTTP 请求头携带 API Key 进行鉴权，具体要求参见对应模型的接入文档。

    - [Qwen-Omni-Realtime](/zh/model-studio/omni-realtime-websocket-access)
    - [Qwen-Audio-TTS](/zh/model-studio/qwen-audio-tts-websocket-api)
    - [CosyVoice](/zh/model-studio/cosyvoice-websocket-api)
    - [Qwen-Audio-ASR-Message](/zh/model-studio/qwen-asr-message-websocket-api)
    - [Qwen-Audio-ASR-Streaming](/zh/model-studio/qwen-audio-asr-streaming-websocket-api)
    - [Fun-ASR-Realtime](/zh/model-studio/fun-asr-realtime-websocket-api)
    - [Qwen-Audio-Realtime](/zh/model-studio/audio-realtime-websocket-access)
    - [Qwen-LiveTranslate-Realtime](/zh/model-studio/livetranslate-realtime-websocket-access)
    - [多模态开发套件](/zh/model-studio/multimodal-interaction-protocol)
  </Tab>

  <Tab title="WebRTC">
    Qwen-Audio-Live 使用控制 WebSocket 提交 Offer SDP，在建立 WebSocket 连接时鉴权。见 [Qwen-Audio-Live WebRTC 接入](/zh/model-studio/qwen-audio-live-webrtc-access)。

    以下模型通过 HTTP POST 交换 SDP，并在这一阶段鉴权。客户端发送 Offer SDP，服务端返回 Answer SDP。

    - [Qwen-Omni-Realtime](/zh/model-studio/omni-realtime-webrtc-access#authentication)
    - [Qwen-Audio-Realtime](/zh/model-studio/audio-realtime-webrtc-access#authentication)
    - [Qwen-LiveTranslate-Realtime](/zh/model-studio/livetranslate-realtime-webrtc-access#authentication)
  </Tab>

  <Tab title="AOQ">
    AOQ 采用<strong>服务端代理鉴权</strong>模式：API Key 仅在业务 AppServer 侧使用，客户端通过网关返回的临时 Token 建连，避免 API Key 暴露在客户端。

    <span id="参数说明" />

    <span id="响应示例" />

    <span id="响应参数说明" />

    <span id="aoq-client-sdk-连接示例" />

    #### 获取连接凭证 <span id="aoq-token-prefetch" />

    业务需要媒体连接时，由 AppServer 请求连接凭证并返回客户端，客户端随即调用 `connect(config)` 建连。

    如需提前获取凭证，AppServer 可在请求体中设置 `tokenExpiresInSecs`。客户端必须在指定的有效期内完成建连；过期后需重新获取凭证。未设置时，获取凭证后应立即建连。该参数不限制建连后的会话时长。

    <Image src="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/images/6a4b3c2d1e0f90b0.png" alt="AOQ 即时鉴权与媒体建连时序" width={600} />

    #### 请求路径 <span id="aoq-request-paths" />

    <table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
      <colgroup>
        <col style={{ width: "65%" }} />

        <col style={{ width: "35%" }} />
      </colgroup>

      <thead><tr><th style={{ verticalAlign: "top" }}>模型系列</th><th style={{ verticalAlign: "top" }}>建连请求路径</th></tr></thead>

      <tbody>
        <tr><td style={{ verticalAlign: "top" }}>Qwen-Omni-Realtime、Qwen-Audio-Realtime、Qwen-Livetranslate-Realtime</td><td style={{ verticalAlign: "top" }}><code>/api/v1/webrtc/realtime</code></td></tr>
        <tr><td style={{ verticalAlign: "top" }}>Qwen-Audio-TTS、CosyVoice、Qwen-Audio-ASR-Streaming、Qwen-Audio-ASR-Message、Fun-ASR-Realtime</td><td style={{ verticalAlign: "top" }}><code>/api/v1/webrtc/inference</code></td></tr>
      </tbody>
    </table>

    #### 请求说明 <span id="tkauth-aoq-request-fields-title" />

    <table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
      <colgroup>
        <col style={{ width: "25%" }} />

        <col style={{ width: "21%" }} />

        <col style={{ width: "54%" }} />
      </colgroup>

      <thead><tr><th style={{ verticalAlign: "top" }}>参数</th><th style={{ verticalAlign: "top" }}>位置与类型</th><th style={{ verticalAlign: "top" }}>说明</th></tr></thead>

      <tbody>
        <tr>
          <td style={{ verticalAlign: "top" }}>
            `{endpoint}`
          </td>

          <td style={{ verticalAlign: "top" }}>
            URL · `string`
          </td>

          <td style={{ verticalAlign: "top" }}>
            必填。使用所选地域和业务空间的[接入域名](/zh/model-studio/regions)。使用 Token Plan 时，域名中的 `WorkspaceId` 固定为 `token-plan`。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `model`
          </td>

          <td style={{ verticalAlign: "top" }}>
            查询参数 · `string`
          </td>

          <td style={{ verticalAlign: "top" }}>
            必填。待调用的模型 ID，建连路径按上表中的模型系列选择。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `Authorization`
          </td>

          <td style={{ verticalAlign: "top" }}>
            请求头 · `string`
          </td>

          <td style={{ verticalAlign: "top" }}>
            必填。格式为 `Bearer <API_KEY>`，使用与接入域名对应的 API Key。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `Content-Type`
          </td>

          <td style={{ verticalAlign: "top" }}>
            请求头 · `string`
          </td>

          <td style={{ verticalAlign: "top" }}>
            必填。固定为 `application/json`。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `x-dashscope-rtc-transport`
          </td>

          <td style={{ verticalAlign: "top" }}>
            请求头 · `string`
          </td>

          <td style={{ verticalAlign: "top" }}>
            必填。原生 AOQ SDK 使用 `moq`；通过浏览器 WebTransport 接入的 Web SDK 使用 `webtransport`。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `clientIp`
          </td>

          <td style={{ verticalAlign: "top" }}>
            请求体 · `string`
          </td>

          <td style={{ verticalAlign: "top" }}>
            选填。客户端真实公网 IP，用于选择 Relay 接入点；不传时使用请求来源 IP。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `tokenExpiresInSecs`
          </td>

          <td style={{ verticalAlign: "top" }}>
            请求体 · `integer`
          </td>

          <td style={{ verticalAlign: "top" }}>
            选填。建连 Token 的有效期，单位为秒，取值为 1 至 1800 的整数。仅在需要提前获取凭证时设置。类型错误或超出范围会导致请求失败。
          </td>
        </tr>
      </tbody>
    </table>

    在 AppServer 上使用对应的 `{endpoint}` 和环境变量 `DASHSCOPE_API_KEY` 发起请求。以下以 qwen3.8-omni-flash-realtime 为例；调用 Inference 路径的模型时，将路径改为 `/api/v1/webrtc/inference`，并设置对应的 `model`。

    <div className="rkb-code-group rkb-code-group-tabs" role="group" aria-label="获取连接凭证：请求示例">
      <input className="rkb-code-state" type="radio" name="aoq-credential-request" id="aoq-credential-request-native-on-demand" defaultChecked />

      <label className="rkb-code-label" htmlFor="aoq-credential-request-native-on-demand">建连时获取凭证（原生SDK）</label>

      <div className="rkb-code-panel">
        ```bash
        curl -X POST \
          "https://{endpoint}/api/v1/webrtc/realtime?model=qwen3.8-omni-flash-realtime" \
          -H "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
          -H "Content-Type: application/json" \
          -H "x-dashscope-rtc-transport: moq" \
          -d '{}'
        ```
      </div>

      <input className="rkb-code-state" type="radio" name="aoq-credential-request" id="aoq-credential-request-native-advance" />

      <label className="rkb-code-label" htmlFor="aoq-credential-request-native-advance">提前获取凭证（原生SDK）</label>

      <div className="rkb-code-panel">
        ```bash
        curl -X POST \
          "https://{endpoint}/api/v1/webrtc/realtime?model=qwen3.8-omni-flash-realtime" \
          -H "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
          -H "Content-Type: application/json" \
          -H "x-dashscope-rtc-transport: moq" \
          -d '{"tokenExpiresInSecs": 600}'
        ```
      </div>

      <input className="rkb-code-state" type="radio" name="aoq-credential-request" id="aoq-credential-request-web-on-demand" />

      <label className="rkb-code-label" htmlFor="aoq-credential-request-web-on-demand">建连时获取凭证（Web SDK）</label>

      <div className="rkb-code-panel">
        ```bash
        curl -X POST \
          "https://{endpoint}/api/v1/webrtc/realtime?model=qwen3.8-omni-flash-realtime" \
          -H "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
          -H "Content-Type: application/json" \
          -H "x-dashscope-rtc-transport: webtransport" \
          -d '{}'
        ```
      </div>

      <input className="rkb-code-state" type="radio" name="aoq-credential-request" id="aoq-credential-request-web-advance" />

      <label className="rkb-code-label" htmlFor="aoq-credential-request-web-advance">提前获取凭证（Web SDK）</label>

      <div className="rkb-code-panel">
        ```bash
        curl -X POST \
          "https://{endpoint}/api/v1/webrtc/realtime?model=qwen3.8-omni-flash-realtime" \
          -H "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
          -H "Content-Type: application/json" \
          -H "x-dashscope-rtc-transport: webtransport" \
          -d '{"tokenExpiresInSecs": 600}'
        ```
      </div>
    </div>

    #### 返回说明 <span id="tkauth-aoq-response-fields-title" />

    <table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
      <colgroup>
        <col style={{ width: "29%" }} />

        <col style={{ width: "13%" }} />

        <col style={{ width: "58%" }} />
      </colgroup>

      <thead><tr><th style={{ verticalAlign: "top" }}>字段</th><th style={{ verticalAlign: "top" }}>类型</th><th style={{ verticalAlign: "top" }}>说明与 SDK 映射</th></tr></thead>

      <tbody>
        <tr>
          <td style={{ verticalAlign: "top" }}>
            `sid`
          </td>

          <td style={{ verticalAlign: "top" }}>
            `string`
          </td>

          <td style={{ verticalAlign: "top" }}>
            会话唯一标识。原生 SDK 填入 `AoqConnectConfig.sid`；Web SDK 使用该标识配置连接。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `aoqTokenForClient`
          </td>

          <td style={{ verticalAlign: "top" }}>
            `string`
          </td>

          <td style={{ verticalAlign: "top" }}>
            客户端建连使用的临时 Token。原生 SDK 填入 `AoqConnectConfig.token`；Web SDK 使用该 Token 建连。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `clientRelayEndpoints`
          </td>

          <td style={{ verticalAlign: "top" }}>
            `array`
          </td>

          <td style={{ verticalAlign: "top" }}>
            Relay 接入点数组，每项包含 `endpoint`、`port` 和 `route_index`。原生 SDK 将接入点填入 `relayEndpoints`，把 `route_index` 映射为 `routeIndex`；未返回 `route_index` 时使用数组下标。Web SDK 的每个接入点还包含 `certHashes`。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `clientRelayEndpoints[].certHashes`
          </td>

          <td style={{ verticalAlign: "top" }}>
            `array<string>`
          </td>

          <td style={{ verticalAlign: "top" }}>
            仅 Web SDK 请求返回。该接入点的 WebTransport 服务端证书 SHA-256 指纹列表，每个指纹为 64 位小写十六进制字符串。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `clientRelayCertFingerprint`
          </td>

          <td style={{ verticalAlign: "top" }}>
            `string`
          </td>

          <td style={{ verticalAlign: "top" }}>
            仅原生 SDK 请求返回。将 Relay TLS 证书指纹填入 `AoqConnectConfig.certFingerprint`。Web SDK 使用各接入点中的 `certHashes`。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `sidExpiresInSecs`
          </td>

          <td style={{ verticalAlign: "top" }}>
            `integer`
          </td>

          <td style={{ verticalAlign: "top" }}>
            临时建连 Token 的有效期（秒）。仅当请求设置 `tokenExpiresInSecs` 时返回，值与请求一致；未设置时不返回。
          </td>
        </tr>

        <tr>
          <td style={{ verticalAlign: "top" }}>
            `extraInfo.workspaceIdHash`
          </td>

          <td style={{ verticalAlign: "top" }}>
            `string`
          </td>

          <td style={{ verticalAlign: "top" }}>
            业务空间 ID 的哈希值。原生 SDK 填入 `AoqConnectConfig.workspaceIdHash`；Web SDK 按其接入说明使用。
          </td>
        </tr>
      </tbody>
    </table>

    <span id="tkauth-aoq-response-title" />

    以下响应中的接入点、端口和证书指纹均为示例值，请使用接口实际返回的值。

    <div className="rkb-code-group rkb-code-group-tabs" role="group" aria-label="获取连接凭证：响应示例">
      <input className="rkb-code-state" type="radio" name="aoq-credential-response" id="aoq-credential-response-native-on-demand" defaultChecked />

      <label className="rkb-code-label" htmlFor="aoq-credential-response-native-on-demand">建连时获取凭证（原生SDK）</label>

      <div className="rkb-code-panel">
        ```json
        {
          "sid": "<session_id>",
          "aoqTokenForClient": "<token>",
          "clientRelayEndpoints": [
            {"endpoint": "192.0.2.1", "port": 8443, "route_index": 0}
          ],
          "clientRelayCertFingerprint": "sha256/<fingerprint>",
          "extraInfo": {"workspaceIdHash": "<workspace_id_hash>"}
        }
        ```
      </div>

      <input className="rkb-code-state" type="radio" name="aoq-credential-response" id="aoq-credential-response-native-advance" />

      <label className="rkb-code-label" htmlFor="aoq-credential-response-native-advance">提前获取凭证（原生SDK）</label>

      <div className="rkb-code-panel">
        ```json expandable
        {
          "sid": "<session_id>",
          "aoqTokenForClient": "<token>",
          "clientRelayEndpoints": [
            {"endpoint": "192.0.2.1", "port": 8443, "route_index": 0}
          ],
          "clientRelayCertFingerprint": "sha256/<fingerprint>",
          "sidExpiresInSecs": 600,
          "extraInfo": {"workspaceIdHash": "<workspace_id_hash>"}
        }
        ```
      </div>

      <input className="rkb-code-state" type="radio" name="aoq-credential-response" id="aoq-credential-response-web-advance" />

      <label className="rkb-code-label" htmlFor="aoq-credential-response-web-advance">提前获取凭证（Web SDK）</label>

      <div className="rkb-code-panel">
        ```json expandable
        {
          "sid": "<session_id>",
          "aoqTokenForClient": "<token>",
          "clientRelayEndpoints": [
            {
              "endpoint": "192.0.2.1",
              "port": 4443,
              "route_index": 0,
              "certHashes": [
                "7f83b1657ff1fc53b92dc18148a1d65dfc2d4b1fa3d677284addd200126d9069"
              ]
            }
          ],
          "sidExpiresInSecs": 600,
          "extraInfo": {
            "workspaceIdHash": "<workspace_id_hash>"
          }
        }
        ```
      </div>
    </div>

    Web SDK 请求未设置 `tokenExpiresInSecs` 时，也不返回 `sidExpiresInSecs`，其余字段结构不变。

    <span id="tkauth-aoq-sdk-title" />
  </Tab>
</Tabs>

## 开发资源 <span id="0a7555f0aasb3" /> <span id="最佳实践" /> <span id="教程与体验" />

### WebRTC 教程 <span id="conn-rtc-best-practices" />

- [通过WebRTC使用qwen3.8-omni-flash-realtime实现实时通话](/zh/model-studio/best-practice-webrtc-omni-realtime)
- [通过WebRTC使用多模态交互套件实现实时通话](/zh/model-studio/best-practice-webrtc-multimodal-dialog)

### AOQ 教程与 Demo <span id="conn-aoq-best-practices" /> <span id="aoq-教程与-android-demo" />

- [通过AOQ使用qwen3.8-omni-flash-realtime实现实时通话](/zh/model-studio/best-practice-aoq-omni-realtime)
- [使用 AOQ 接入 qwen3.8-omni-flash-realtime 实现按键语音对话](/zh/model-studio/use-aoq-to-access-qwen3-5-omni-plus-realtime-to-realize-key-voice-dialogue)
- [使用 AOQ 接入 qwen-audio-3.1-asr-flash-streaming 实现语音输入法](/zh/model-studio/voice-input-using-aoq-access-qwen-audio-asr)
- [使用 AOQ 接入 qwen3.8-livetranslate-flash-realtime 实现实时语音翻译](/zh/model-studio/real-time-translation-using-aoq-access-qwen-livetranslate)
- [使用 AOQ 接入 qwen-audio-3.1-tts-flash 实现语音合成](/zh/model-studio/speech-synthesis-using-aoq-access-qwen-audio-3-0-tts-flash)
- [使用 AOQ 接入 fun-asr-realtime 实现实时语音识别](/zh/model-studio/real-time-speech-recognition-using-aoq-access-fun-asr-realtime)
- [使用 AOQ 接入 qwen-audio-3.1-realtime-plus 实现实时语音对话](/zh/model-studio/real-time-voice-conversation-using-aoq-access-qwen-audio-3-0-realtime-plus)

<span id="conn-demo-title" />

<span id="体验-demo" />

使用 Android Demo 验证 AOQ 接入效果。扫描二维码下载 APK，安装后配置 API Key 和 `workspaceId`，即可体验 Demo 支持的部分模型。

<Image src="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/images/6a4b3c2d1e0f92cd.png" alt="AOQ Android Demo 下载二维码" width={100} height={100} />
