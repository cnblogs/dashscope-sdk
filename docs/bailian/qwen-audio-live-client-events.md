> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-Live 客户端事件

> 配置会话、发送音频并回传任务结果。

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

通过控制 WebSocket 发送 JSON 事件。连接和鉴权见 [WebSocket 接入](/zh/model-studio/qwen-audio-live-websocket-access)。

## session.update <span id="live-session-update" />

发送此事件可配置会话，包括前台模型、对话指令和音频传输方式。省略 `session.transport` 时，音频通过控制 WebSocket 收发。服务通过 [`session.updated`](/zh/model-studio/qwen-audio-live-server-events#live-session-updated) 确认配置已生效。仅用 WebSocket 时，收到确认后即可发送音频。使用 WebRTC 或 AOQ 时，还需等待媒体连接就绪。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.update`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>session</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        会话配置。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            会话使用的前台语音模型 ID。可选 `qwen-audio-4.0-realtime-preview` 或 `qwen-audio-3.1-realtime-flash`。

            双工对话使用 `qwen-audio-4.0-realtime-preview`，并将 `turn_detection.type` 设为 `duplex`。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

            初次配置会话时，如果省略 `session.instructions`，前台模型使用内置提示词。填写后，您提供的提示词会覆盖内置提示词。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

            输出模态。默认包含 `audio` 和 `text`。
          </div>

          <div className="rkb-api-field" id="live-session-voice">
            <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

            前台模型使用的系统音色 ID。默认值为 `yunshu`。

| 音色名称 | 音色 ID     |
| ---- | --------- |
| 云舒   | `yunshu`  |
| 小满   | `xiaoman` |
| 晚风   | `wanfeng` |
| 青柚   | `qingyou` |
| 破晓   | `poxiao`  |
| 麦芽   | `maiya`   |
| 乌龙   | `wulong`  |
| 雪松   | `xuesong` |
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>turn\_detection</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

            轮次检测配置。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                使用双工对话时设为 `duplex`，前台模型选择 `qwen-audio-4.0-realtime-preview`。
              </div>
            </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>input\_audio\_format</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

            输入格式。纯 WebSocket 使用 `pcm`，默认 16 kHz、单声道 PCM16LE。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>output\_audio\_format</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

            输出格式。纯 WebSocket 使用 `pcm`，默认 24 kHz、单声道 PCM16LE。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-optional">可选</span></div>

            应用可以执行的前台函数。默认为空数组。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                工具类型。自定义函数填 `function`。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

                函数名。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

                函数用途。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span></div>

                使用 JSON Schema 描述函数参数。

                <Accordion title="查看子字段">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                    参数结构类型。对象填 `object`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>properties</code><span className="rkb-api-type">object</span></div>

                    按参数名定义参数的类型和约束。键名由应用定义。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>required</code><span className="rkb-api-type">array\[string]</span></div>

                    必填参数的名称列表。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>additionalProperties</code><span className="rkb-api-type">boolean | object</span></div>

                    控制是否允许传入未声明的参数。设为 `false` 时拒绝未声明参数。
                  </div>
                </Accordion>
              </div>
            </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>delegation</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

            任务执行方式。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                `client` 由应用执行任务。`responses` 由服务调用后台 Responses 模型。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>responses</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">条件必填</span></div>

                Responses 模式必填。百炼将此处列出的配置传给后台模型。工具定义的格式见 [Responses API](/zh/model-studio/qwen-api-via-openai-responses)。

                <Accordion title="查看子字段">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                    处理委派任务的后台 Responses 模型 ID，例如 `qwen4-max`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                    Responses 模式下的后台任务提示词由您配置。省略时，百炼不提供内置的后台提示词。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-optional">可选</span></div>

                    声明供后台模型使用的工具。 工具元素通过 `type` 选择结构。以下字段适用于自定义函数（`type` 为 `function`）。

                    <Accordion title="查看子字段">
                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                        工具类型。自定义函数填 `function`。
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

                        函数名。
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

                        函数用途。
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span></div>

                        使用 JSON Schema 描述函数参数。

                        <Accordion title="查看子字段">
                          <div className="rkb-api-field">
                            <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                            参数结构类型。对象填 `object`。
                          </div>

                          <div className="rkb-api-field">
                            <div className="rkb-api-field-head"><code>properties</code><span className="rkb-api-type">object</span></div>

                            按参数名定义参数的类型和约束。键名由应用定义。
                          </div>

                          <div className="rkb-api-field">
                            <div className="rkb-api-field-head"><code>required</code><span className="rkb-api-type">array\[string]</span></div>

                            必填参数的名称列表。
                          </div>

                          <div className="rkb-api-field">
                            <div className="rkb-api-field-head"><code>additionalProperties</code><span className="rkb-api-type">boolean | object</span></div>

                            控制是否允许传入未声明的参数。设为 `false` 时拒绝未声明参数。
                          </div>
                        </Accordion>
                      </div>
                    </Accordion>
                  </div>
                </Accordion>
              </div>
            </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>transport</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

            省略或传空对象时使用 WebSocket。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">条件必填</span></div>

                显式选择传输方式时填写。`websocket` 使用 WebSocket，`rtc` 使用 WebRTC，`aoq` 使用 AOQ。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>sdp</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">条件必填</span></div>

                当 `type` 为 `rtc` 时必填。传入客户端生成的 Offer SDP。见 [WebRTC 接入](/zh/model-studio/qwen-audio-live-webrtc-access)。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>aoq</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

                AOQ 配置。

                <Accordion title="查看子字段">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>ws\_audio</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                    是否通过 WebSocket 附加一份下行音频。默认 `false`。
                  </div>
                </Accordion>
              </div>
            </Accordion>
          </div>
        </Accordion>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="Client 模式">
          ```json expandable
          {
            "type": "session.update",
            "event_id": "evt_update_client",
            "session": {
              "model": "qwen-audio-4.0-realtime-preview",
              "modalities": [
                "text",
                "audio"
              ],
              "turn_detection": {
                "type": "duplex"
              },
              "delegation": {
                "type": "client"
              }
            }
          }
          ```
        </Tab>

        <Tab title="Responses 模式">
          ```json expandable
          {
            "type": "session.update",
            "event_id": "evt_update_responses",
            "session": {
              "model": "qwen-audio-4.0-realtime-preview",
              "modalities": [
                "text",
                "audio"
              ],
              "turn_detection": {
                "type": "duplex"
              },
              "delegation": {
                "type": "responses",
                "responses": {
                  "model": "qwen4-max"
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

## session.input\_audio.append <span id="live-input-audio-append" />

仅用 WebSocket 接入时，通过此事件发送一帧音频。使用 WebRTC 时，通过 WebRTC 媒体轨道发送音频。使用 AOQ 时，通过 AOQ 媒体连接发送音频。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.input_audio.append`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        Base64 编码的 16 kHz、16 位、单声道 PCM16LE。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.input_audio.append",
        "audio": "AAAAAA=="
      }
      ```
    </div>
  </div>
</div>

## session.input\_audio.mute <span id="live-input-audio-mute" />

将输入静音。服务返回 `session.input_audio.muted`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.input_audio.mute`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.input_audio.mute",
        "event_id": "evt_mute"
      }
      ```
    </div>
  </div>
</div>

## session.input\_audio.unmute <span id="live-input-audio-unmute" />

恢复音频输入。服务返回 `session.input_audio.unmuted`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.input_audio.unmute`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.input_audio.unmute",
        "event_id": "evt_unmute"
      }
      ```
    </div>
  </div>
</div>

## session.item.create <span id="live-item-create" />

输入用户文本，或回传前台函数结果。应用对同一 `call_id` 只执行一次函数。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.item.create`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">按用途填写</span></div>

        待写入的会话内容。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            填 `message` 或 `function_call_output`。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按类型填写</span></div>

            消息发送者的角色。下方的用户文本示例使用 `user`。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">按类型填写</span></div>

            `message` 的内容。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                文本输入填 `input_text`。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                用户文本。
              </div>
            </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>call\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按类型填写</span></div>

            `function_call_output` 对应的前台函数调用 ID。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按类型填写</span></div>

            `function_call_output` 的字符串结果。
          </div>
        </Accordion>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="回传函数结果">
          ```json
          {
            "type": "session.item.create",
            "event_id": "evt_function_result",
            "item": {
              "type": "function_call_output",
              "call_id": "call_stock",
              "output": "{\"stock\":7}"
            }
          }
          ```
        </Tab>

        <Tab title="输入文本">
          ```json expandable
          {
            "type": "session.item.create",
            "event_id": "evt_user_message",
            "item": {
              "role": "user",
              "type": "message",
              "content": [
                {
                  "type": "input_text",
                  "text": "请查询雨伞库存。"
                }
              ]
            }
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## session.thinking.append <span id="live-thinking-append" />

更新任务进度。服务返回 `session.thinking.appended`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.thinking.append`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delegation\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        使用当前连接收到的 `session.delegation.created` 中的 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        任务进度。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>start\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-optional">可选</span></div>

        会话时间线上的开始时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>end\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-optional">可选</span></div>

        结束时间，单位为毫秒。与 `start_ms` 成对提供。两者须为有限非负数，结束时间不得早于开始时间。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.thinking.append",
        "event_id": "evt_thinking",
        "delegation_id": "task_stock",
        "content": "正在查询库存。"
      }
      ```
    </div>
  </div>
</div>

## session.instruction.append <span id="live-instruction-append" />

提供需要用户补充的问题。服务返回 `session.instructions.appended`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.instruction.append`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delegation\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        使用当前连接收到的 `session.delegation.created` 中的 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        通常省略。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        需要用户补充的信息。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>start\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-optional">可选</span></div>

        会话时间线上的开始时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>end\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-optional">可选</span></div>

        结束时间，单位为毫秒。与 `start_ms` 成对提供。两者须为有限非负数，结束时间不得早于开始时间。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.instruction.append",
        "event_id": "evt_instruction",
        "delegation_id": "task_stock",
        "content": "请问要查哪种商品的库存？"
      }
      ```
    </div>
  </div>
</div>

## session.commentary.append <span id="live-commentary-append" />

回传本连接受理的任务结果，也可提交用户文本。服务返回 `session.commentary.appended`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.commentary.append`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delegation\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">任务回传时必填</span></div>

        使用当前连接收到的 `session.delegation.created` 中的 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        任务结果或用户文本。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>start\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-optional">可选</span></div>

        会话时间线上的开始时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>end\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-optional">可选</span></div>

        结束时间，单位为毫秒。与 `start_ms` 成对提供。两者须为有限非负数，结束时间不得早于开始时间。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

        任务错误信息。
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="回传任务结果">
          ```json
          {
            "type": "session.commentary.append",
            "event_id": "evt_stock_result",
            "delegation_id": "task_stock",
            "content": "库存还有七把雨伞。"
          }
          ```
        </Tab>

        <Tab title="输入文本">
          ```json
          {
            "type": "session.commentary.append",
            "event_id": "evt_user_text",
            "content": "请查询雨伞库存。"
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## response.item.create <span id="live-response-item-create" />

在 Responses 模式中添加后台输入。随后发送 `response.create` 启动生成。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `response.item.create`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        后台输入。支持 `message` 和 `function_call_output`。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            输入项类型。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按类型填写</span></div>

            消息发送者的角色。下方的用户文本示例使用 `user`。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">按类型填写</span></div>

            用户消息内容。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                文本输入填 `input_text`。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                用户文本。
              </div>
            </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>call\_id</code><span className="rkb-api-type">string</span></div>

            `function_call_output` 的函数调用 ID。使用后台事件返回的 `call_id`。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">string</span></div>

            `function_call_output` 的函数结果，格式为字符串。
          </div>
        </Accordion>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="输入文本">
          ```json expandable
          {
            "type": "response.item.create",
            "event_id": "evt_backend_item",
            "item": {
              "role": "user",
              "type": "message",
              "content": [
                {
                  "type": "input_text",
                  "text": "请查询雨伞库存。"
                }
              ]
            }
          }
          ```
        </Tab>

        <Tab title="回传后台函数结果">
          ```json expandable
          {
            "type": "response.item.create",
            "event_id": "evt_backend_output",
            "item": {
              "type": "function_call_output",
              "call_id": "call_stock_001",
              "output": "{\"stock\":7}"
            }
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## response.create <span id="live-response-create" />

应用通过此事件发起后台任务后，直接从 `response.event` 读取后台事件。只有前台模型自动委派任务时，服务才会发送 `session.delegation.created`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `response.create`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

        传入后台生成配置。配置格式参见 [Responses API](/zh/model-studio/qwen-api-via-openai-responses)。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "response.create",
        "event_id": "evt_backend_create"
      }
      ```
    </div>
  </div>
</div>

## session.close <span id="live-session-close" />

结束会话。服务返回 `session.closed`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.close`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        客户端事件 ID。非空，最长 128 字符。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.close",
        "event_id": "evt_close"
      }
      ```
    </div>
  </div>
</div>
