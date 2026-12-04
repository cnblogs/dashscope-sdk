> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-LiveTranslate-Realtime 客户端事件

> 本文介绍千问实时语音/音视频翻译 API 的客户端事件，包括事件类型、参数和示例。

<meta property="og:title" content="Qwen-LiveTranslate-Realtime 客户端事件" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   font-size: 14px;   line-height: 1.75;   color: inherit; } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start;   scrollbar-gutter: stable;   overscroll-behavior: contain; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } .rkb-api .rkb-api-examples pre \{ max-height: none; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } .rkb-api .rkb-api-examples \[data-component-part="code-block-root"] \{   height: auto !important;   max-height: none !important; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);     max-height: calc(100vh - var(--rkb-api-top) - 24px);     max-height: calc(100dvh - var(--rkb-api-top) - 24px);     overflow: auto;   } } @media (max-height: 500px) \{   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } } @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } }</style>

<style>.rkb-api .rkb-api-children \{ margin-left: 0; padding-left: 0; border-left: 0; } @container rkb-api (max-width: 719px) \{   .rkb-api details > div \{ margin-left: 8px; margin-right: 8px; }   .rkb-api details > summary \{ padding-left: 8px; padding-right: 8px; } }</style>

> 相关文档：[实时语音/音视频翻译-千问](/zh/model-studio/qwen3-5-livetranslate-flash-realtime)。

<Note>
  本页为 Qwen-LiveTranslate-Realtime 的事件参考，事件定义以 WebSocket 接入为基础。AOQ、WebRTC 通过各自的数据通道收发模型事件，媒体通过媒体轨道传输。请先阅读[WebSocket 接入](/zh/model-studio/livetranslate-realtime-websocket-access)、[WebRTC 接入](/zh/model-studio/livetranslate-realtime-webrtc-access)或[AOQ 接入](/zh/model-studio/livetranslate-realtime-aoq-access)。
</Note>

WebSocket SDK 用法参见 [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-livetranslate-realtime)和 [Java SDK](/zh/model-studio/qwen-livetranslate-java-sdk)。型号与协议选择参见[概述](/zh/model-studio/live-translator-api)。

## session.update <span id="af43722339yva" />

客户端建立 WebSocket 连接后，需首先发送该事件，用于更新会话的默认配置。

服务端收到 `session.update` 事件后，会校验参数。如果参数不合法，则返回错误；如果参数合法，则更新并返回完整的配置。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">(必选)</span></div>

        事件类型，固定为`session.update`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>session</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

        会话配置。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_modalities</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">（可选）</span></div>

              适用于 WebSocket 接入的 `qwen3.8-livetranslate-flash-realtime`。可设为 `["audio"]`（仅音频，默认）或 `["audio", "video"]`（音频和图片）。包含 `video` 时，模型才会处理 `input_image_buffer.append` 发送的图片。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_modalities</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">（可选）</span></div>

              适用于 `qwen3.8-livetranslate-flash-realtime`。输出模态，可设置为 `["text"]`（仅文本）或 `["text", "audio"]`（文本和音频，默认值）。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

              适用于 `qwen3.8-livetranslate-flash-realtime`。音频配置。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span></div>

                    输入音频配置。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                          输入音频格式。

                          <div className="rkb-api-children">
                            <Accordion title="属性">
                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                                音频格式，可选值为 `pcm`（默认）和 `opus`。
                              </div>

                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>sample\_rate</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（可选）</span></div>

                                输入音频的采样率，单位为 Hz，默认为 16000。
                              </div>
                            </Accordion>
                          </div>
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>turn\_detection</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                          语音检测配置。

                          <div className="rkb-api-children">
                            <Accordion title="属性">
                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                                可选值：`speaker_detection`（默认，开启实时说话人分离）、`server_vad`（语音活动检测）。
                              </div>

                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>threshold</code><span className="rkb-api-type">number</span><span className="rkb-api-optional">（可选）</span></div>

                                检测阈值。使用 `speaker_detection` 时，用于区分静音和有效人声，低于阈值的声音会被过滤，不输入模型；取值固定为 `0.5`。
                              </div>
                            </Accordion>
                          </div>
                        </div>
                      </Accordion>
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                    译音配置。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                          译音音色。未启用声音复刻时，默认使用 `Tina`。启用实时声音复刻且 `voice_clone_options.frequency` 为 `once` 或 `always` 时，设为 `default`。
                        </div>
                      </Accordion>
                    </div>
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">（可选）</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime`。

              模型输出模态设置，可选值：

              - \["text"]

                仅输出文本。
              - \["text","audio"]（默认值）

                输出文本与音频。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

              生成音频的音色。未启用声音复刻时，可设置为系统预设音色，可选值参见[支持的音色](/zh/model-studio/qwen3-5-livetranslate-flash-realtime#0a5bde7593gdk)。`qwen3.8-livetranslate-flash-realtime` 和 `qwen3.5-livetranslate-flash-realtime` 的默认音色为 `Tina`。

              3.8 也支持在 `audio` 对象的 `output` 中设置音色。

              > 启用声音复刻（`enable_voice_clone`为`true`）时，`voice`的取值取决于`voice_clone_options.frequency`：当`frequency`为`once`或`always`时，必须设置为`default`；当`frequency`为`never`时，设置为用户预先复刻的音色 ID。此时不可设置为系统预设音色，否则服务端会返回错误。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_voice\_clone</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">（可选）</span></div>

              是否启用声音复刻。默认值为`false`。启用后，可在翻译时实时复刻输入音频的音色，也可使用预先复刻的音色。此时`voice`不再使用系统预设音色，需设置为`default`或用户预先通过[声音复刻 API](/zh/model-studio/qwen-omni-voice-cloning#h2-create)复刻的音色 ID。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice\_clone\_options</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

              声音复刻控制参数，仅在`enable_voice_clone`为`true`时生效。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>frequency</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                    音色复刻频率，可选值：

                    - `never`

                      不在服务端进行音色复刻，使用用户预先复刻好的音色。此时`voice`需设置为用户的复刻音色 ID。
                    - `once`

                      会话开始时基于输入音频进行一次音色复刻，后续输出复用该音色。适合单人演讲场景。此时`voice`需设置为`default`。
                    - `always`

                      每次输出前基于输入音频进行实时音色复刻，音色跟随输入动态变化。适合多人对话场景。此时`voice`需设置为`default`。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>sample\_rate</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（可选）</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime`。

              输入音频的采样率，单位为Hz。可选值：

              - 8000
              - 16000（默认）
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_audio\_transcription</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime`。

              `qwen3.8-livetranslate-flash-realtime` 的 ASR 始终开启，不支持关闭，识别结果免费。

              输入音频相关配置。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string|null</span><span className="rkb-api-optional">（可选）</span></div>

                    语音识别模型，默认值为 `qwen3-asr-flash-realtime`，ASR 默认启用。服务端会在翻译的同时返回输入音频的语音识别结果（源语言原文），通过`conversation.item.input_audio_transcription.text`和`conversation.item.input_audio_transcription.completed`事件返回。如需关闭 ASR，请将此参数显式设置为 `null`。

                    可选值：`qwen3-asr-flash-realtime`（默认，启用 ASR）、`null`（关闭 ASR）。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                    翻译源语种，可选值：[支持的语种](/zh/model-studio/qwen3-5-livetranslate-flash-realtime#4ffd192226f0s)。默认不填写，此时模型会自动识别源语种。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_audio\_format</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime`。

              用户输入音频格式，可选值：

              - `pcm`（默认）

                未压缩的原始音频数据。
              - `opus`

                有损压缩音频编码，支持低延迟传输，适用于网络语音场景。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_audio\_format</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime`。

              输出音频格式，当前仅支持设为`pcm`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>turn\_detection</code><span className="rkb-api-type">object|null</span><span className="rkb-api-optional">（可选）</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime`。

              语音活动检测（VAD，Voice Activity Detection）配置，用于控制语音起止的检测方式：

              - 设为配置对象（默认值）：启用 VAD 模式。服务端自动检测语音起止，自动提交音频缓冲区并触发翻译响应，客户端无需发送`input_audio_buffer.commit`事件。
              - 设为`null`：启用 Manual 模式。由客户端通过`input_audio_buffer.commit`事件手动提交音频缓冲区，服务端收到后自动开始生成翻译响应。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                    VAD 类型，固定为`server_vad`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>threshold</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">（可选）</span></div>

                    VAD 检测灵敏度。值越低，越容易将微弱声音（包括背景噪音）识别为语音；值越高，需要更清晰、音量更大的语音才能触发。

                    取值范围：\[-1.0, 1.0]，默认值为 0.2。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>silence\_duration\_ms</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（可选）</span></div>

                    语音结束后需保持静音的最短时长（毫秒）。超过该时长后判定语音结束，服务端自动提交音频缓冲区并触发翻译响应。

                    取值范围：\[200, 6000]，默认值为 1000。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>translation</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

              翻译配置。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                    翻译目标语种，可选值：[支持的语种](/zh/model-studio/qwen3-5-livetranslate-flash-realtime#4ffd192226f0s)。默认值为`en`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>same\_language\_skip\_options</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                    `qwen3.8-livetranslate-flash-realtime` 不支持此参数。

                    同语种输出配置。当源语种与目标语种相同时，可跳过文本输出、音频输出或两者。仅当翻译目标语种为`zh`或`en`时生效。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>skip\_text</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">（可选）</span></div>

                          是否在源语种与目标语种相同时跳过文本输出。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>skip\_audio</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">（可选）</span></div>

                          是否在源语种与目标语种相同时跳过音频输出。
                        </div>
                      </Accordion>
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>corpus</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                    热词配置，用于提升特定词汇的翻译准确性。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>phrases</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                          热词映射表。key 为源语言词汇，value 为目标语言对应翻译。

                          示例：`{"人工智能": "Artificial Intelligence"}`
                        </div>
                      </Accordion>
                    </div>
                  </div>
                </Accordion>
              </div>
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="qwen3.8-livetranslate-flash-realtime">
          ```json
          {
            "type": "session.update",
            "session": {
              "input_modalities": [
                "audio",
                "video"
              ],
              "output_modalities": [
                "text",
                "audio"
              ],
              "audio": {
                "input": {
                  "format": {
                    "type": "pcm",
                    "sample_rate": 16000
                  },
                  "turn_detection": {
                    "type": "speaker_detection",
                    "threshold": 0.5
                  }
                },
                "output": {
                  "voice": "default"
                }
              },
              "enable_voice_clone": true,
              "voice_clone_options": {
                "frequency": "once"
              },
              "translation": {
                "language": "en",
                "corpus": {
                  "phrases": {
                    "人工智能": "Artificial Intelligence",
                    "机器学习": "Machine Learning"
                  }
                }
              }
            }
          }
          ```
        </Tab>

        <Tab title="qwen3.5-livetranslate-flash-realtime">
          ```json
          {
            "event_id": "event_ToPZqeobitzUJnt3QqtWg",
            "type": "session.update",
            "session": {
              "modalities": [
                "text",
                "audio"
              ],
              "voice": "default",
              "enable_voice_clone": true,
              "voice_clone_options": {
                "frequency": "once"
              },
              "sample_rate": 16000,
              "input_audio_format": "pcm",
              "output_audio_format": "pcm",
              "input_audio_transcription": {
                "model": "qwen3-asr-flash-realtime",
                "language": "zh"
              },
              "turn_detection": {
                "type": "server_vad",
                "threshold": 0.2,
                "silence_duration_ms": 1000
              },
              "translation": {
                "language": "en",
                "same_language_skip_options": {
                  "skip_text": false,
                  "skip_audio": false
                },
                "corpus": {
                  "phrases": {
                    "人工智能": "Artificial Intelligence",
                    "机器学习": "Machine Learning"
                  }
                }
              }
            }
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## input\_audio\_buffer.append <span id="8d11313f2198k" />

WebSocket 接入时，向输入音频缓冲区追加音频字节。服务端使用此缓冲区检测并决定语音提交时机。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">(必选)</span></div>

        事件类型，固定为`input_audio_buffer.append`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">string</span><span className="rkb-api-required">(必选)</span></div>

        Base64 编码的音频数据。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_audio_buffer.append",
          "audio": "xxx"
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.commit <span id="ltcommit001h2" />

提交输入音频缓冲区。仅在 Manual 模式（`turn_detection`设为`null`）下需要发送此事件；VAD 模式下服务端会自动提交，客户端无需发送。

服务端收到该事件后，会返回`input_audio_buffer.committed`事件确认，并自动开始生成翻译响应（无需再发送其他事件触发响应）。若音频缓冲区为空，服务端将返回错误事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">(必选)</span></div>

        事件类型，固定为`input_audio_buffer.commit`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_audio_buffer.commit"
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.clear <span id="ltclear001h2" />

清空输入音频缓冲区中尚未提交的音频数据。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">(必选)</span></div>

        事件类型，固定为`input_audio_buffer.clear`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_audio_buffer.clear"
      }
      ```
    </div>
  </div>
</div>

## input\_image\_buffer.append <span id="e27908854eaht" />

WebSocket 接入时，将图像数据添加到图像缓冲区。图像可来自本地文件，或从视频流实时采集。

使用 `qwen3.8-livetranslate-flash-realtime` 时，先在 [session.update](#af43722339yva) 中将 `session.input_modalities` 设为 `["audio", "video"]`。旧请求省略此字段时仍可上传图片，但模型不会处理。

目前对图片输入有以下限制：

- 图像格式必须为 JPG 或 JPEG。建议分辨率为 480p 或 720p以获得最佳性能，最高不超过 1080p；
- 单张图片大小不大于500KB（Base64编码前）；
- 图片数据需要经过Base64编码；
- 以不超过每秒 2 张的频率向缓冲区添加图像；
- 发送 input\_image\_buffer.append 事件前，至少发送过一次 input\_audio\_buffer.append 事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">(必选)</span></div>

        事件类型，固定为`input_image_buffer.append`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>image</code><span className="rkb-api-type">string</span><span className="rkb-api-required">(必选）</span></div>

        Base64 编码的图像数据。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_image_buffer.append",
          "image": "xxx"
      }
      ```
    </div>
  </div>
</div>

## session.finish <span id="f8075550b26jf" />

用于结束当前会话。发送此事件后，服务端响应流程：

- 已检测到语音：服务端完成剩余翻译；启用原文识别时，通过 [conversation.item.input\_audio\_transcription.completed](/zh/model-studio/live-translator-server-events#asr003comph2) 事件返回完整原文。所有音频翻译完成后，发送 [session.finished](/zh/model-studio/live-translator-server-events#5369266402pgb) 事件作为会话结束标识。
- 未检测到语音：服务端直接发送`session.finished`事件。

客户端监听到 `session.finished` 事件后，如需播放剩余译音，应先完成本地播放，再主动断开连接。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">(必选)</span></div>

        事件类型，固定为`session.finish`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "session.finish"
      }
      ```
    </div>
  </div>
</div>
