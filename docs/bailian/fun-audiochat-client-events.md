> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-Realtime 客户端事件

> Qwen-Audio-Realtime API 的客户端事件参考。

<meta property="og:title" content="Qwen-Audio-Realtime 客户端事件" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   font-size: 14px;   line-height: 1.75;   color: inherit; } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start;   scrollbar-gutter: stable;   overscroll-behavior: contain; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } .rkb-api .rkb-api-examples pre \{ max-height: none; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } .rkb-api .rkb-api-examples \[data-component-part="code-block-root"] \{   height: auto !important;   max-height: none !important; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);     max-height: calc(100vh - var(--rkb-api-top) - 24px);     max-height: calc(100dvh - var(--rkb-api-top) - 24px);     overflow: auto;   } } @media (max-height: 500px) \{   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } } @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } }</style>

<style>.rkb-api .rkb-api-children \{ margin-left: 0; padding-left: 0; border-left: 0; } @container rkb-api (max-width: 719px) \{   .rkb-api details > div \{ margin-left: 8px; margin-right: 8px; }   .rkb-api details > summary \{ padding-left: 8px; padding-right: 8px; } }</style>

<strong>用户指南</strong>：[实时语音对话（Qwen-Audio-Realtime）](https://help.aliyun.com/zh/model-studio/fun-audiochat-realtime)。如需了解事件交互时序，请参见[WebSocket 接入](/zh/model-studio/audio-realtime-websocket-access)。

<Note>
  本页为 Qwen-Audio-Realtime 的事件参考，事件定义以 WebSocket 接入为基础。AOQ、WebRTC 通过各自的数据通道收发模型事件，媒体通过媒体轨道传输。请先阅读[WebSocket 接入](/zh/model-studio/audio-realtime-websocket-access)、[WebRTC 接入](/zh/model-studio/audio-realtime-webrtc-access)或[AOQ 接入](/zh/model-studio/audio-realtime-aoq-access)。
</Note>

WebSocket SDK 用法参见 [Android SDK](/zh/model-studio/android-sdk-for-qwen-audio-realtime-service)、[iOS SDK](/zh/model-studio/ios-sdk-for-qwen-audio-realtime-service)和 [HarmonyOS SDK](/zh/model-studio/harmonyos-sdk-for-qwen-audio-realtime-service)。型号与协议选择参见[概述](/zh/model-studio/voice-conversation-api-references)。

## session.update <span id="fc65a1b2c3d5f" />

<strong>说明</strong>：建立连接后，发送此事件更新会话的默认配置。仅包含需要变更的字段，未传字段保持原值。服务端收到后校验参数，若参数不合法则返回错误，若参数合法则应用更改并返回完整配置。

<Note>
  `turn_detection` 仅在首次发送音频之前（IDLE 状态）允许修改。
</Note>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        事件类型，固定为 `session.update`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>session</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

        会话配置。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">（可选）</span></div>

              模型输出模态设置，可选值：

              - `["text"]`

                仅输出文本。
              - `["audio", "text"]`（默认值）

                同时输出文本和音频。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

              TTS 音色名称。3.1 Plus/Flash 的默认值为 `longanqian_v3.1`，3.0 Plus/Flash 的默认值为 `longanqian`。支持系统音色和声音复刻音色，仅可在第一次 `session.update` 中设置，后续传入将被忽略。

              - <strong>3.1 Plus/Flash 系统音色</strong>：可选值包括 `longanqian_v3.1` 和 3.1 TTS Plus/Flash 音色列表中的全部音色，完整范围请参见[音色配置](/zh/model-studio/qwen-audio-realtime-user-guides#fc60h311)。
              - <strong>3.0 Plus/Flash 系统音色</strong>：可选值：`longanqian`、`longanlingxin`、`longanlingxi`、`longanxiaoxin`、`longanlufeng`。
              - <strong>声音复刻音色</strong>：通过[声音复刻 API](/zh/model-studio/voice-clone-design-http-api#h3-create-enrollment)创建，将返回的 `voice_id` 填入此参数。详见[音色配置](https://help.aliyun.com/zh/model-studio/fun-audiochat-realtime#fc60h311)。

              连接 `qwen-audio-3.1-realtime-plus` 或 `qwen-audio-3.1-realtime-flash` 后，在首次 `session.update` 中设置音色，例如：

              ```json
              {
                  "type": "session.update",
                  "session": {
                      "voice": "longanqian_v3.1"
                  }
              }
              ```
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>speech\_rate</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">（可选）</span></div>

              模型音频输出语速。取值范围：`[0.5, 2.0]`，默认值：`1.0`。值越小，语速越慢；值越大，语速越快。适用于 `qwen-audio-3.1-realtime-plus`、`qwen-audio-3.1-realtime-flash`、`qwen-audio-3.0-realtime-plus`、`qwen-audio-3.0-realtime-flash`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_speech\_emotion</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">（可选）</span></div>

              是否开启情绪增强功能。开启后，回复音色的情绪变化更明显。默认值：`true`。可选值：`true`、`false`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

              系统指令，用于设定模型的角色身份、回答风格和行为偏好。对整个会话生效。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_audio\_format</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

              输入音频格式。当前仅支持 `pcm`（16kHz 16bit 单声道），为默认值。仅在首次发送音频之前（IDLE 状态）允许修改。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_audio\_format</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

              输出音频格式。当前仅支持 `pcm`（24kHz 16bit 单声道），为默认值。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_audio\_transcription</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

              输入音频转写配置。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                    输入音频的源语种。适用于 `qwen-audio-3.1-realtime-plus` 和 `qwen-audio-3.1-realtime-flash`。省略此字段时，即时热词仍然生效。

                    可选值：

                    - `zh`：中文
                    - `en`：英语
                    - `ja`：日语
                    - `ko`：韩语
                    - `vi`：越南语
                    - `th`：泰语
                    - `id`：印尼语
                    - `ar`：阿拉伯语
                    - `fr`：法语
                    - `de`：德语
                    - `es`：西班牙语
                    - `pt`：葡萄牙语
                    - `ru`：俄语
                    - `it`：意大利语
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>corpus</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                    输入音频转写的即时热词配置。适用于 `qwen-audio-3.0-realtime-plus`、`qwen-audio-3.0-realtime-flash`、`qwen-audio-3.1-realtime-plus` 和 `qwen-audio-3.1-realtime-flash`。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>vocabulary</code><span className="rkb-api-type">object</span></div>

                          以对象传入热词，键为词语，值为整数权重。普通热词权重为 1–5，值越大，转写时越倾向识别为该词。权重为 50 的词条为超级热词，最多配置 50 个。每次最多传入 2000 个热词。

                          在同一会话中再次传入 `vocabulary` 时，新词表整体覆盖原词表。传入空对象 `{}` 可清空热词。
                        </div>
                      </Accordion>
                    </div>
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_audio</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

              输出音频配置。适用于 `qwen-audio-3.1-realtime-plus` 和 `qwen-audio-3.1-realtime-flash`。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                    输出音频的目标语种。

                    该参数作用于语音合成（TTS）：会尽可能让语音输出使用目标语种，但不保证一定生效，也不会改变模型回复文本的语种。如需模型生成目标语种的文本，请在提示词中明确要求，例如通过 `instructions` 指定回答语言。

                    可选值：

                    - `zh`：中文
                    - `en`：英语
                    - `fr`：法语
                    - `de`：德语
                    - `ja`：日语
                    - `ko`：韩语
                    - `ru`：俄语
                    - `pt`：葡萄牙语
                    - `th`：泰语
                    - `id`：印尼语
                    - `vi`：越南语
                    - `es`：西班牙语
                    - `it`：意大利语
                    - `ar`：阿拉伯语
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>max\_history\_turns</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（可选）</span></div>

              允许单次请求的最大历史 QA 轮数。取值范围为 1-50，默认值为 20。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_search</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">（可选）</span></div>

              <strong>适用于 qwen-audio-3.1-realtime-plus、qwen-audio-3.1-realtime-flash、qwen-audio-3.0-realtime-plus 和 qwen-audio-3.0-realtime-flash 模型。</strong>

              是否开启联网搜索。默认值：`false`。开启后，模型可根据实时问题自主判断是否进行联网搜索。

              可在同一会话中将 `enable_search` 设为 `true`，并通过 `tools` 配置 Function Calling 工具。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>search\_options</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

              联网搜索配置，仅在 `enable_search` 为 `true` 时生效。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>enable\_source</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">（可选）</span></div>

                    是否返回搜索结果来源。设置为 `true` 时返回。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">（可选）</span></div>

              Function Calling 工具定义列表。配置后模型可根据用户输入自主决定是否调用工具。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

                    固定为 `function`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>function</code><span className="rkb-api-type">object</span></div>

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

                          工具函数名称。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                          对工具函数功能的描述，模型据此判断是否调用该工具。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                          对工具函数入参的描述，模型据此提取所需入参。若函数无需入参，可不指定。

                          <div className="rkb-api-children">
                            <Accordion title="属性">
                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

                                固定为 `object`。
                              </div>

                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>properties</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                                描述各入参的名称、数据类型与说明。
                              </div>

                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>required</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">（可选）</span></div>

                                指定哪些入参为必填项。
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

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>turn\_detection</code><span className="rkb-api-type">object|null</span><span className="rkb-api-optional">（可选）</span></div>

              以下轮次检测字段说明适用于 `qwen-audio-3.1-realtime-plus`、`qwen-audio-3.1-realtime-flash`、`qwen-audio-3.0-realtime-plus` 和 `qwen-audio-3.0-realtime-flash`。

              轮次检测配置。设为 `null` 可切换为 push-to-talk 模式（手动提交音频并触发推理）。若不提供此字段，系统将使用默认参数启用 VAD。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                    VAD 类型，可选值：

                    - `server_vad`（默认值）：基于声学特征检测语音起止，自动触发推理。
                    - `smart_turn`：融合声学感知与语义理解的智能轮次检测，通过声学与语义双重判断轮次边界。无语义的声音（如”嗯”、”啊”）不会触发对话轮或打断模型播报。
                    - `smart_turn_v2`（推荐使用）：在 `smart_turn` 基础上增强对话上下文理解，更好地判断多人场景中的交互意图。减少旁人说话或无关插话造成的误回复、误打断。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>threshold</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">（可选）</span></div>

                    VAD 灵敏度。适用于 `server_vad`、`smart_turn` 和 `smart_turn_v2`。值越低，越容易将微弱声音（包括背景噪音）识别为语音；值越高，越需要清晰、响亮的语音才能触发检测。

                    取值范围为\[-1.0, 1.0]，默认值为 0.5。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>silence\_duration\_ms</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（可选）</span></div>

                    语音结束后的最短静音时间（毫秒）。仅在 server\_vad 模式下生效（smart\_turn / smart\_turn\_v2 模式下无效）。静音达到该时长后，触发模型响应。值越低，响应越快，但短暂停顿也可能误触发。

                    取值范围为\[200, 6000]，默认值为 800。对话场景推荐 400-800。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>voiceprint\_audio\_urls</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">（可选）</span></div>

                    <strong>仅在 smart\_turn / smart\_turn\_v2 模式下生效。</strong>目标用户预录音频的公网可访问 URL 列表，用于说话人增强。模型通过这些音频在双工对话中锁定目标说话人，忽略旁人声音和背景噪声。最多支持 5 个 URL。音频格式要求：16kHz PCM 或 WAV。

                    <Tip>
                      该参数仅在<strong>第一次</strong>发送 `session.update` 事件时可配置，后续传入该字段将被忽略。
                    </Tip>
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
        <Tab title="基础配置">
          以下示例适用于 `qwen-audio-3.1-realtime-plus` 和 `qwen-audio-3.1-realtime-flash`，显式选择系统音色 `longanqian_v3.1`。

          ```json
          {
              "type": "session.update",
              "session": {
                  "modalities": [
                      "text",
                      "audio"
                  ],
                  "voice": "longanqian_v3.1",
                  "speech_rate": 1.2,
                  "turn_detection": {
                      "type": "server_vad",
                      "threshold": 0.5,
                      "silence_duration_ms": 800
                  }
              }
          }
          ```
        </Tab>

        <Tab title="语言配置">
          <strong>语言配置（qwen-audio-3.1-realtime-plus / qwen-audio-3.1-realtime-flash）</strong>

          连接 `qwen-audio-3.1-realtime-plus` 或 `qwen-audio-3.1-realtime-flash` 后，可发送以下 `session.update` 事件，分别将输入音频源语种设置为中文、输出音频目标语种设置为英语。

          ```json
          {
              "type": "session.update",
              "session": {
                  "input_audio_transcription": {
                      "language": "zh"
                  },
                  "output_audio": {
                      "language": "en"
                  }
              }
          }
          ```
        </Tab>

        <Tab title="即时热词">
          ```json
          {
              "type": "session.update",
              "session": {
                  "input_audio_transcription": {
                      "corpus": {
                          "vocabulary": {
                              "祺元": 50
                          }
                      }
                  }
              }
          }
          ```
        </Tab>

        <Tab title="Function Calling">
          Function Calling：

          ```json height="500" expandable
          {
              "type": "session.update",
              "session": {
                  "modalities": [
                      "text",
                      "audio"
                  ],
                  "voice": "longanqian_v3.1",
                  "tools": [
                      {
                          "type": "function",
                          "function": {
                              "name": "get_weather",
                              "description": "查询指定城市天气",
                              "parameters": {
                                  "type": "object",
                                  "properties": {
                                      "city": {
                                          "type": "string",
                                          "title": "城市"
                                      }
                                  },
                                  "required": ["city"]
                              }
                          }
                      }
                  ],
                  "turn_detection": {
                      "type": "server_vad",
                      "threshold": 0.5,
                      "silence_duration_ms": 800
                  }
              }
          }
          ```
        </Tab>

        <Tab title="声纹注册">
          声纹注册（voiceprint\_audio\_urls）：

          ```json
          {
              "type": "session.update",
              "session": {
                  "turn_detection": {
                      "type": "smart_turn_v2",
                      "voiceprint_audio_urls": [
                          "https://example.com/speaker1.pcm",
                          "https://example.com/speaker2.wav"
                      ]
                  }
              }
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## input\_audio\_buffer.append <span id="fc65b1c3d4e6g" />

<strong>说明</strong>：WebSocket 接入时，追加音频数据到输入缓冲区。应持续、高频发送（如每 20\~40 ms 一帧）。此事件无服务端确认回包。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        事件类型，固定为 `input_audio_buffer.append`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        Base64 编码的音频数据。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "type": "input_audio_buffer.append",
          "audio": "<base64 编码的音频数据>"
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.commit <span id="fc65b2c4d5e7h" />

<strong>说明</strong>：<strong>仅 push-to-talk 模式。</strong>将缓冲区音频提交为一条用户消息。提交后不会自动触发推理，需要发送 `response.create` 手动触发。

server\_vad / smart\_turn / smart\_turn\_v2 模式下此事件被忽略。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        事件类型，固定为 `input_audio_buffer.commit`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "type": "input_audio_buffer.commit"
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.clear <span id="fc65b3c5d6e8i" />

<strong>说明</strong>：<strong>WebSocket 接入时仅在 push-to-talk 模式生效。</strong>清空缓冲区中尚未提交的音频。server\_vad / smart\_turn / smart\_turn\_v2 模式下此事件被忽略。服务端以 `input_audio_buffer.cleared` 事件响应。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        事件类型，固定为 `input_audio_buffer.clear`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "type": "input_audio_buffer.clear"
      }
      ```
    </div>
  </div>
</div>

## conversation.item.create <span id="fc65c1d2e3f5h" />

<strong>说明</strong>：手动向对话上下文插入一条对话项。可用于注入历史上下文、补充文本信息，或写回 Function Calling 的工具执行结果。

<Note>
  若 `item.id` 已存在于对话中，会返回错误并拒绝创建。
</Note>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        事件类型，固定为 `conversation.item.create`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>previous\_item\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

        指定新项插入到哪条对话项之后。不传时追加到对话末尾。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span><span className="rkb-api-required">（必选）</span></div>

        要创建的对话项。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

              对话项的唯一标识符。不传时由服务端自动生成。若指定的 ID 已存在于对话中，会返回错误。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

              对话项类型，可选值：

              - `message`：普通对话消息。
              - `function_call`：函数调用请求。通常由服务端生成，客户端也可用于补充历史上下文。
              - `function_call_output`：工具执行结果。客户端收到 `function_call` 后执行工具，并用该类型写回结果。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（`message` 类型必选）</span></div>

              消息角色，可选值：`system`、`user`、`assistant`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span><span className="rkb-api-required">（`message` 类型必选）</span></div>

              消息内容列表。每个元素包含 `type` 和对应的数据字段。

              <div className="rkb-api-children">
                <Accordion title="各 role 支持的 content 类型">
                  <strong>system</strong>

                  `input_text`：系统消息，必填字段 `text`。

                  <strong>user</strong>

                  - `input_text`：用户文本输入，必填字段 `text`。
                  - `input_audio`：用户音频输入，必填字段 `audio`（Base64 编码）。

                  <strong>assistant</strong>

                  `output_text`：助手文本输出，必填字段 `text`。
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>call\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（`function_call` / `function_call_output` 类型必选）</span></div>

              函数调用的唯一标识符，用于关联请求和结果。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（`function_call` 类型必选）</span></div>

              要调用的函数名称。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>arguments</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（`function_call` 类型必选）</span></div>

              函数调用参数，JSON 字符串格式。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（`function_call_output` 类型必选）</span></div>

              工具执行结果，JSON 字符串格式。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="用户文本消息">
          注入用户文本消息：

          ```json
          {
              "type": "conversation.item.create",
              "previous_item_id": "item_xxx",
              "item": {
                  "id": "my_item_001",
                  "type": "message",
                  "role": "user",
                  "content": [
                      {
                          "type": "input_text",
                          "text": "请帮我总结一下上次的对话"
                      }
                  ]
              }
          }
          ```
        </Tab>

        <Tab title="Function Calling 结果">
          写回 Function Calling 结果：

          ```json
          {
              "type": "conversation.item.create",
              "item": {
                  "type": "function_call_output",
                  "call_id": "call_xxx",
                  "output": "{\"temperature\":18,\"condition\":\"晴\"}"
              }
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## conversation.item.retrieve <span id="fc65c2d3e4f6h" />

<strong>说明</strong>：查询服务端存储的某条对话项。返回的音频类型 content 仅包含转写文本（`transcript`），不包含原始音频数据。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        事件类型，固定为 `conversation.item.retrieve`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        要查询的对话项 ID。服务端以 `conversation.item.retrieved` 事件返回查询结果。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "type": "conversation.item.retrieve",
          "item_id": "item_xxx"
      }
      ```
    </div>
  </div>
</div>

## conversation.item.delete <span id="fc65c3d4e5f7h" />

<strong>说明</strong>：从对话上下文中删除指定对话项。服务端以 `conversation.item.deleted` 事件确认。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        事件类型，固定为 `conversation.item.delete`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        要删除的对话项 ID。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "type": "conversation.item.delete",
          "item_id": "item_xxx"
      }
      ```
    </div>
  </div>
</div>

## response.create <span id="fc65d1e2f3g5i" />

<strong>说明</strong>：显式触发一次模型推理。各模式下的行为如下：

- <strong>push-to-talk 模式</strong>：必须手动调用，需先通过 `input_audio_buffer.commit` 提交缓冲区音频或写入 `function_call_output` 后触发。当前有响应正在生成时不允许重复触发。
- <strong>server\_vad 模式</strong>：通常由服务端自动触发。当前无响应正在生成时，客户端也允许手动调用；有响应正在生成时不允许重复触发。
- <strong>smart\_turn / smart\_turn\_v2 模式</strong>：等待用户下一轮输入时允许调用。当前处于一个 turn 内时（收到 `input_audio_buffer.speech_started` 到 `response.done` 期间）不允许重复触发。

`response` 字段可选，用于覆盖本轮推理的会话默认配置。Function Calling 场景下，客户端写入 `function_call_output` 后也通过该事件触发二轮推理。

<Note>
  server\_vad / smart\_turn / smart\_turn\_v2 模式下，手动触发的推理仍可能被新语音打断。
</Note>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        事件类型，固定为 `response.create`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

        用于覆盖本轮推理的会话默认配置。不传时使用当前会话配置。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">（可选）</span></div>

              覆盖本轮的输出模态设置。可选值与 `session.update` 中的 `modalities` 一致。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

              覆盖本轮的 TTS 音色。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "type": "response.create",
          "response": {
              "modalities": ["audio", "text"]
          }
      }
      ```
    </div>
  </div>
</div>

## response.cancel <span id="fc65d2e3f4g6i" />

<strong>说明</strong>：取消当前正在进行的推理。已输出的部分文本会写入 item 链表，服务端返回 `status=cancelled` 的 `response.done`。

若当前无进行中的推理，返回错误。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        事件类型，固定为 `response.cancel`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "type": "response.cancel"
      }
      ```
    </div>
  </div>
</div>
