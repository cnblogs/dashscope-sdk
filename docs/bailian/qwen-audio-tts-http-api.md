> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-TTS HTTP API

> 将文本合成为音频，获取完整音频文件链接或通过 SSE 接收音频块。

<meta property="og:title" content="Qwen-Audio-TTS HTTP API" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

<Note>
  示例使用华北2（北京）地域。将 `{WorkspaceId}` 替换为[业务空间 ID](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)，并将环境变量 `DASHSCOPE_API_KEY` 设为该地域的 [API Key](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)。
</Note>

<span id="fe508c8badxjg" />

<div className="rkb-api">
  <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">POST</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/SpeechSynthesizer</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求头 <span id="f5b7af17168sz" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          使用与请求地址对应的 API Key，格式为 `Bearer <API Key>`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          请求参数的媒体类型，固定为<code>application/json</code>。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>X-DashScope-SSE</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          选择接收音频的方式。

          - 省略此请求头：合成结束后一次返回 JSON。
          - `enable`：通过 SSE 流式返回合成结果。
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求参数 <span id="2a1c410015otp" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          语音合成模型 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          输入参数对象。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              待合成文本。可直接传入纯文本。传入 SSML 文本时，将 `enable_ssml` 设为 `true`。

              朗读中文数学公式时，可用一对 `$` 将 LaTeX 公式嵌入文本，无需额外设置参数。例如，`$\frac{2}{7}$` 读作“七分之二”。在 JSON 字符串中，反斜杠需写成 `\\`。分数和根式的写法见[LaTeX 标签与符号](/zh/model-studio/ssml-latex-user-guide#sl02_symbols_h3)。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              指定 `model` 合成时使用的音色 ID。

              - 系统音色：从[音色列表](/zh/model-studio/qwen-audio-tts-voice-list)中选择与 `model` 匹配的音色。
              - 自定义音色：填入[音色复刻](/zh/model-studio/voice-clone-design-http-api)或[音色设计](/zh/model-studio/voice-design-api-references)返回的音色 ID。`model` 必须与创建音色时指定的目标模型一致。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              音频编码格式。可选 `mp3`、`pcm`、`wav`、`opus`。

              默认值：`mp3`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>sample\_rate</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

              音频采样率（Hz）。可选 8000、12000、16000、22050、24000、44100、48000。

              默认值：`22050`

              <Note>
                当 `format` 为 `opus` 时，采样率仅支持 8000、12000、16000、24000 和 48000 Hz。
              </Note>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>bit\_rate</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

              <Note>
                仅在 `format` 为 `opus` 时生效。
              </Note>

              音频码率（kbps），取值范围 \[6, 510]。

              默认值：`32`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>volume</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

              音量，取值范围 \[0, 100]。

              默认值：`50`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>rate</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">可选</span></div>

              语速，取值范围 \[0.5, 2.0]。

              默认值：`1.0`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>pitch</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">可选</span></div>

              音调，取值范围 \[0.5, 2.0]。

              默认值：`1.0`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_ssml</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              使用 SSML 时，将 `enable_ssml` 设为 `true`。支持的模型、音色与标签见[SSML](/zh/model-studio/ssml-latex-user-guide#sl01_constraint_h3)。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>word\_timestamp\_enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              <Note>
                仅适用于流式输出。
              </Note>

              是否返回字级时间戳。设为 `true` 时，可从 `output.sentence.words` 读取每个字的起止时间。复刻音色支持此功能。使用系统音色时，请在[音色列表](/zh/model-studio/qwen-audio-tts-voice-list)中查看所选音色是否支持时间戳。

              默认值：`false`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>seed</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

              随机种子，取值范围 \[0, 65535]。模型版本、文本、音色和其他参数相同时，使用相同 seed 可复现相同合成结果。

              默认值：`0`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>language\_hints</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-optional">可选</span></div>

              指定本次合成使用的目标语言。当数字、缩写、符号的读法不符合预期，或小语种文本读得不自然时，可用此参数提示模型按哪种语言朗读。

              例如，英文文本中的 `@` 需要读作“at”时，可传 `["en"]`。每次传入一个语言代码即可，数组中只有第一个值生效。

              <Note>
                使用 qwen-audio-3.1-tts-flash 的多语种与方言音色时，可通过此参数指定语种或方言。具体用法请参见[多语种与方言音色的设置方法](/zh/model-studio/qwen-audio-tts-voice-list#qwen-tts31-language-hints)。
              </Note>

              <Accordion title="支持的语言代码">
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
                - `ms`：马来西亚语
                - `fil`：菲律宾语
                - `ar`：阿拉伯语
                - `other`：其他语种（适用于 qwen-audio-3.1-tts-flash）

                  保加利亚语、荷兰语、匈牙利语、罗马尼亚语、丹麦语、克罗地亚语、希腊语、捷克语、挪威语、瑞典语、印地语、斯洛伐克语、芬兰语、乌尔都语、塞尔维亚语、墨西哥西班牙语、立陶宛语、拉脱维亚语、土耳其语、波斯语、希伯来语、蒙古语、斯洛文尼亚语、阿塞拜疆语、波兰语、加泰罗尼亚语、高棉语、巴西葡萄牙语、老挝语、格鲁吉亚语、南非荷兰语、尼泊尔语、白俄罗斯语、马拉雅拉姆语、卢森堡语、阿尔巴尼亚语、泰米尔语、僧伽罗语、泰卢固语、爱沙尼亚语、宿务语、波斯尼亚语、缅甸语、亚美尼亚语、拉丁语、冰岛语、马耳他语、斯瓦希里语、哈萨克语、塞舌尔克里奥尔语、乌克兰语。
              </Accordion>

              使用复刻音色时，仍应按待合成文本选择目标语言。若需设置复刻样本音频的语言，请在[创建复刻音色](/zh/model-studio/voice-clone-design-http-api#h2-create)时指定。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>instruction</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              控制方言、情感或角色等合成效果的指令。适用模型、音色与写法参见[指令控制](/zh/model-studio/non-realtime-tts-user-guide#nrt_instruct_h3)。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_aigc\_tag</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              是否在 WAV、MP3、Opus 音频中嵌入 AIGC 隐性标识。

              默认值：`false`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>aigc\_propagator</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              <Note>
                仅在 `enable_aigc_tag` 为 `true` 时生效。
              </Note>

              隐性标识的 `ContentPropagator` 字段，用于标识传播者。

              默认值：阿里云 UID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>aigc\_propagate\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              <Note>
                仅在 `enable_aigc_tag` 为 `true` 时生效。
              </Note>

              隐性标识的 `PropagateID` 字段，用于标识本次传播行为。

              默认值：本次请求的 Request ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>hot\_fix</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

              为特定词语调整读法。需要纠正发音时，可为原词指定拼音；需要改读其他文本时，可在合成前替换原词。

              ```json
              {
                "hot_fix": {
                  "pronunciation": [
                    {
                      "天气": "tian1 qi4"
                    }
                  ],
                  "replace": [
                    {
                      "今天": "金天"
                    }
                  ]
                }
              }
              ```

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>pronunciation</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-optional">可选</span></div>

                  为词语指定拼音读法，以键值对表示原词和拼音。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>replace</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-optional">可选</span></div>

                  在合成前替换文本，以键值对表示原词和替换文本。
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_markdown\_filter</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              是否启用 Markdown 过滤。启用后，服务会在合成前将 Markdown 转换成适合朗读的文本。

              默认值：`false`
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应参数 <span id="0e1c44902ea1e" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

          合成结果。流式调用时，将每个 SSE 事件 `data:` 行中的内容解析为 JSON，再读取其中的 `output` 对象。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>finish\_reason</code><span className="rkb-api-type">string</span></div>

              合成任务的停止原因。

              - `"null"`：合成进行中。
              - `"stop"`：合成任务正常结束。流式调用收到此值后即可停止读取事件。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              <Note>
                仅在流式响应的句子事件中返回。
              </Note>

              句子级合成事件的类型。根据取值处理当前句子的文本或音频。

              - `sentence-begin`：开始合成当前句子，可从 `output.original_text` 读取待合成的句子文本。
              - `sentence-synthesis`：返回当前句子的一个音频块，数据位于本事件的 `output.audio.data` 中。同一句的音频可能分多次返回。
              - `sentence-end`：当前句子合成结束，返回句子文本和截至此时的累计用量 `usage`。此时应继续接收事件，直到 `output.finish_reason` 为 `"stop"`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>original\_text</code><span className="rkb-api-type">string</span></div>

              用户输入文本切分后的句子内容；最后一句可能没有此字段。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>sentence</code><span className="rkb-api-type">object</span></div>

              句子信息。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>index</code><span className="rkb-api-type">integer</span></div>

                  句子编号，从 0 开始。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>words</code><span className="rkb-api-type">array\[object]</span></div>

                  句子中的字及其时间戳信息。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                      字。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>begin\_index</code><span className="rkb-api-type">integer</span></div>

                      字在句子中的开始位置，从 0 开始。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>end\_index</code><span className="rkb-api-type">integer</span></div>

                      字在句子中的结束位置，从 1 开始。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>begin\_time</code><span className="rkb-api-type">integer</span></div>

                      字对应音频的开始时间戳（毫秒）。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">integer</span></div>

                      字对应音频的结束时间戳（毫秒）。
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">object</span></div>

              合成音频对象。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">string</span></div>

                  流式合成时，每个 `sentence-synthesis` 事件在此字段中返回一个 Base64 编码的音频块。逐块解码后，将得到的字节按接收顺序追加到同一个音频文件。

                  非流式响应中此字段为空，可通过 `output.audio.url` 下载完整音频。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span></div>

                  完整音频文件的 URL，有效期 24 小时。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

                  合成音频的标识。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>expires\_at</code><span className="rkb-api-type">integer</span></div>

                  `url` 的过期时间戳。
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

          <span id="usage-fields" />

          用量随合成进度累计。流式调用以最后一个事件的用量为准，不要将各事件的用量相加。

          <Note>
            - qwen-audio-3.1-tts-flash：按输入和输出 Token 计费，用量分别对应 `input_tokens` 和 `output_tokens`，合计见 `total_tokens`。
            - qwen-audio-3.1-tts-plus：按字符计费（`characters`），同时返回上述 Token 统计字段。
            - qwen-audio-3.0-tts-plus、qwen-audio-3.0-tts-flash：按字符计费（`characters`）。
          </Note>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_tokens</code><span className="rkb-api-type">integer</span></div>

              本次调用消耗的输入 Token 数。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_tokens</code><span className="rkb-api-type">integer</span></div>

              本次调用消耗的输出 Token 数。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>total\_tokens</code><span className="rkb-api-type">integer</span></div>

              本次调用消耗的总 Token 数，等于 `input_tokens` 与 `output_tokens` 之和。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>characters</code><span className="rkb-api-type">integer</span></div>

              累计字符数。
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="非流式">
          ```bash title="请求示例"
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/SpeechSynthesizer" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            --data '{
            "model": "qwen-audio-3.1-tts-flash",
            "input": {
              "text": "欢迎使用百炼语音合成。",
              "voice": "longanhuan_v3.1",
              "format": "wav",
              "sample_rate": 24000
            }
          }'
          ```

          ```json title="响应节选"
          {
            "output": {
              "audio": {
                "data": "",
                "id": "audio_12d7e9ec-c0c5-9664-b38b-29dabe1f7bb0",
                "expires_at": 1795794025,
                "url": "https://example.com/output.wav"
              },
              "finish_reason": "stop"
            },
            "usage": {
              "input_tokens": 11,
              "output_tokens": 30,
              "total_tokens": 41,
              "characters": 21
            },
            "request_id": "12d7e9ec-c0c5-9664-b38b-29dabe1f7bb0"
          }
          ```
        </Tab>

        <Tab title="流式（SSE）">
          ```bash title="请求示例"
          curl --no-buffer "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/SpeechSynthesizer" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            -H "X-DashScope-SSE: enable" \
            --data '{
            "model": "qwen-audio-3.1-tts-flash",
            "input": {
              "text": "欢迎使用百炼语音合成。",
              "voice": "longanhuan_v3.1",
              "format": "wav",
              "sample_rate": 24000
            }
          }'
          ```

          ```plaintext title="响应节选"
          event:result
          data:{"output":{"type":"sentence-begin","original_text":"欢迎使用百炼语音合成。","normalized_text":"欢迎使用百炼语音合成。","audio":{"data":"","id":"audio_e0fa6dd4-0efc-98e1-9479-55bb28619f14","expires_at":1795794066},"finish_reason":"null","sentence":{"index":0,"words":[]}},"request_id":"e0fa6dd4-0efc-98e1-9479-55bb28619f14"}

          event:result
          data:{"output":{"type":"sentence-synthesis","audio":{"data":"<base64 audio chunk>","id":"audio_e0fa6dd4-0efc-98e1-9479-55bb28619f14","expires_at":1795794066},"finish_reason":"null","sentence":{"index":0,"words":[]}},"request_id":"e0fa6dd4-0efc-98e1-9479-55bb28619f14"}

          event:result
          data:{"output":{"type":"sentence-end","original_text":"欢迎使用百炼语音合成。","normalized_text":"欢迎使用百炼语音合成。","audio":{"data":"","id":"audio_e0fa6dd4-0efc-98e1-9479-55bb28619f14","expires_at":1795794066},"finish_reason":"null","sentence":{"index":0,"words":[]}},"usage":{"input_tokens":11,"output_tokens":30,"total_tokens":41,"characters":21},"request_id":"e0fa6dd4-0efc-98e1-9479-55bb28619f14"}

          event:result
          data:{"output":{"audio":{"data":"","id":"audio_e0fa6dd4-0efc-98e1-9479-55bb28619f14","expires_at":1795794066,"url":"https://example.com/output.wav"},"finish_reason":"stop"},"usage":{"input_tokens":11,"output_tokens":30,"total_tokens":41,"characters":21},"request_id":"e0fa6dd4-0efc-98e1-9479-55bb28619f14"}
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>
