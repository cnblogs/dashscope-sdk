> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-ASR-Filetrans HTTP API

> 异步提交录音文件转写任务，查询任务状态，并下载包含转写文本和时间戳的 JSON 结果文件。

<meta property="og:title" content="Qwen-Audio-ASR-Filetrans HTTP API" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

<Note>
  示例使用华北2（北京）地域。将 `{WorkspaceId}` 替换为[业务空间 ID](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)，并将环境变量 `DASHSCOPE_API_KEY` 设为该地域的 [API Key](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)。
</Note>

<span id="4a1eca9360nd1" />

## 提交任务 <span id="418f2ac8ecxm4" />

<span id="h2-ep" />

<div className="rkb-api">
  <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">POST</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/asr/transcription</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ### 请求头 <span id="h2-hd" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          使用与请求地址对应的 API Key，格式为 `Bearer <API Key>`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          请求参数的媒体类型，固定为<code>application/json</code>。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>X-DashScope-Async</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          异步任务标识。仅提交任务接口需要传入，固定为<code>enable</code>，请勿遗漏，否则无法提交任务。

          <Note>
            调用独享部署时，如果返回 `current user api does not support asynchronous calls`，将 `X-DashScope-Async` 设为 `disable`，改用同步请求。
          </Note>
        </div>
      </div>

      <div className="rkb-api-group">
        ### 请求参数 <span id="493b0f8f2ap0y" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模型名称。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          输入参数对象。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>file\_urls</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-required">必填</span></div>

              音视频文件 URL 列表，每次提交一个 HTTP 或 HTTPS URL。支持的格式、大小和时长见[音频规格](/zh/model-studio/asr-model#asr_audio_spec02)。

              生产、高并发和压测场景建议使用[阿里云 OSS](https://help.aliyun.com/zh/oss/user-guide/what-is-oss)等稳定存储提供的文件 URL。

              <Note>
                （不推荐使用）仅 HTTP API 支持文件上传接口生成的临时 `oss://` URL。使用时，将请求头 `X-DashScope-OssResourceResolve` 设为 `enable`。临时 URL 有效期为 48 小时，上传凭证接口限流为 100 QPS，不支持扩容。
              </Note>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>context</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-optional">可选</span></div>

              可选的对话上下文。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  上下文消息的角色。

                  - `user`：提供前一轮的用户文本。
                  - `assistant`：提供对应的模型回复。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-required">必填</span></div>

                  消息内容列表。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      上下文内容类型。

                      - `input_text`：用于 `user` 消息，在 `text` 字段中传入用户文本。
                      - `text`：用于 `assistant` 消息，在 `text` 字段中传入模型回复。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      上下文文本可提高专有词汇的识别准确率，使用方法见[上下文增强](/zh/model-studio/improve-asr-accuracy#ctx_enhance_h2)。根据 `type` 填写以下内容。

                      - `input_text`：前几轮用户语音的识别结果，或与当前音频相关的领域词表。
                      - `text`：前几轮对话中的模型回复。

                      <Note>
                        * 消息数量：`input_text` 和 `text` 类型的上下文消息各最多 5 条，超出时保留最近的 5 条。
                        * 文本长度：每轮 `user` 和 `assistant` 的 `text` 字段总长度不超过 400 个字符，每个字符计为 1；超出部分从末尾截断。
                        * 消息顺序：按对话轮次排列，每轮中 `user`（`input_text` 类型）必须在对应的 `assistant`（`text` 类型）之前。
                      </Note>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          必须传入 `parameters`；无需设置参数时传入空对象 `{}`。省略该字段会导致已提交的任务识别失败。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>channel\_id</code><span className="rkb-api-type">array\[integer]</span><span className="rkb-api-optional">可选</span></div>

              指定要识别的音轨索引，从 `0` 开始。默认值为 `[0]`。例如，`[0, 1]` 表示识别前两个音轨，各音轨独立计费。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>diarization\_enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              是否启用说话人分离，默认为 `false`。设为 `true` 时，模型区分不同说话人，并在每句话的转写结果中通过 `speaker_id` 标记发言人。

              <Note>
                说话人分离仅支持单声道音频。建议音频时长不超过 2 小时，以降低识别失败或超时的风险。
              </Note>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>speaker\_count</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

              <Note>
                仅在 `diarization_enabled` 为 `true` 时生效。
              </Note>

              预估的说话人数。可传入 `2` 至 `100` 的整数，省略时由模型自动判断。该值仅作参考，实际识别的人数可能与设定值不同。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>keep\_dialect</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              <Note>
                仅适用于 qwen-audio-3.1-asr-flash-filetrans。
              </Note>

              是否保留方言表达。

              - `false`：将方言转写为普通话文本（默认）。
              - `true`：保留方言表达。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>language\_hints</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-optional">可选</span></div>

              设置待识别语言代码。如果无法提前确定语种，可不设置，模型会自动识别语种。

              最多支持设置 4 个值，超出时仅前 4 个生效。

              <Accordion title="点击查看支持的语言代码">
                - `zh`: 中文
                - `en`: 英文
                - `ja`: 日语
                - `ko`：韩语
                - `vi`：越南语
                - `th`：泰语
                - `id`：印尼语
                - `ms`：马来语
                - `tl`：菲律宾语
                - `hi`：印地语
                - `ar`：阿拉伯语
                - `fr`：法语
                - `de`：德语
                - `es`：西班牙语
                - `pt`：葡萄牙语
                - `ru`：俄语
                - `it`：意大利语
                - `nl`：荷兰语
                - `sv`：瑞典语
                - `da`：丹麦语
                - `fi`：芬兰语
                - `no`：挪威语
                - `el`：希腊语
                - `pl`：波兰语
                - `cs`：捷克语
                - `hu`：匈牙利语
                - `ro`：罗马尼亚语
                - `bg`：保加利亚语
                - `hr`：克罗地亚语
                - `sk`：斯洛伐克语
              </Accordion>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>vocabulary\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              预编译热词列表 ID。

              需预先调用创建热词列表接口生成，识别时传入该 ID 即可使用列表中的热词。

              适用于词汇已知且相对稳定、需要跨请求复用同一词表的场景。

              使用方法请参见[预编译热词](/zh/model-studio/improve-asr-accuracy#hw_precompiled_h3)。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>vocabulary</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

              用[即时热词](/zh/model-studio/improve-asr-accuracy#hw_instant_h3)为当前请求指定词汇，无需预先创建词表。键为热词文本（`string`），值为权重（`integer`），例如 `{"祺元": 5, "洛柯": 5, "璇枢": 5}`。

              热词权重可取以下值：

              - `1～5`：数值越大，模型越倾向于输出该词。
              - `50`：超级热词，可显著提高召回率，最多 50 个。

              <Note>
                同时传入 `vocabulary_id` 和 `vocabulary` 时，系统会合并两类热词。合并后超过 2000 个时，随机选用 2000 个。
              </Note>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>special\_word\_filter</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              <span id="special-word-filter" />

              配置需要替换或移除的词语。参数值为 JSON 字符串，包含以下字段：

              - `filter_with_signed.word_list`：字符串数组，将匹配词替换为等长的 `*`。
              - `filter_with_empty.word_list`：字符串数组，将匹配词从结果中移除。
              - `system_reserved_filter`：布尔值，默认 `true`，控制是否同时使用系统预置词表；设为 `false` 时，自定义规则仍生效。

              未传入该参数时，使用系统内置的[阿里云百炼敏感词表](https://dashscope.oss-cn-beijing.aliyuncs.com/samples/audio/paraformer/%E7%99%BE%E7%82%BC%E6%95%8F%E6%84%9F%E8%AF%8D%E5%88%97%E8%A1%A8_20230716.words.txt)，将匹配词替换为等长的 `*`。

              例如，以等长星号替换“测试”，并移除“开始”，参数值如下：

              ```json
              {
                "special_word_filter": "{\"filter_with_signed\":{\"word_list\":[\"测试\"]},\"filter_with_empty\":{\"word_list\":[\"开始\",\"发生\"]},\"system_reserved_filter\":true}"
              }
              ```
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-group">
        ### 响应参数 <span id="h3-st-rs" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次调用的唯一标识符。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

          提交任务返回的数据。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

              任务ID。该ID在查询任务接口中作为`string`传入。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>task\_status</code><span className="rkb-api-type">string</span></div>

              任务状态。提交成功时返回`PENDING`。
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="普通转写">
          ```bash title="请求示例"
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/asr/transcription" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            -H "X-DashScope-Async: enable" \
            --data '{
            "model": "qwen-audio-3.1-asr-flash-filetrans",
            "input": {
              "file_urls": [
                "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"
              ]
            },
            "parameters": {}
          }'
          ```

          ```json title="响应节选"
          {
            "output": {
              "task_id": "e5e1c28f-b60b-423f-a007-e73e92c4affe",
              "task_status": "PENDING"
            },
            "request_id": "d96ec3fc-d5e9-95d9-9be0-1f01ae5a8af6"
          }
          ```
        </Tab>

        <Tab title="携带上下文">
          ```bash title="请求示例"
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/asr/transcription" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            -H "X-DashScope-Async: enable" \
            --data '{
            "model": "qwen-audio-3.1-asr-flash-filetrans",
            "input": {
              "file_urls": [
                "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"
              ],
              "context": [
                {
                  "role": "user",
                  "content": [
                    {
                      "type": "input_text",
                      "text": "祺元项目、洛柯、璇枢系统。"
                    }
                  ]
                },
                {
                  "role": "assistant",
                  "content": [
                    {
                      "type": "text",
                      "text": "已记录这些项目和人名。"
                    }
                  ]
                }
              ]
            },
            "parameters": {}
          }'
          ```

          ```json title="响应节选"
          {
            "output": {
              "task_id": "17df4461-b143-4a70-a51f-cd44a9ced66c",
              "task_status": "PENDING"
            },
            "request_id": "9d0cb596-3465-9574-b1e6-5094335ea5cf"
          }
          ```
        </Tab>

        <Tab title="说话人分离">
          ```bash title="请求示例"
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/asr/transcription" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            -H "X-DashScope-Async: enable" \
            --data '{
            "model": "qwen-audio-3.1-asr-flash-filetrans",
            "input": {
              "file_urls": [
                "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"
              ]
            },
            "parameters": {
              "diarization_enabled": true
            }
          }'
          ```

          ```json title="响应节选"
          {
            "output": {
              "task_id": "f9368629-ab46-47dc-90f7-730b36a3fa5c",
              "task_status": "PENDING"
            },
            "request_id": "d15aac51-2229-9be3-85d7-34675c50369f"
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 查询任务 <span id="480630e0582sb" />

高并发批量转写建议[配置异步任务回调](/zh/model-studio/async-task-api)，收到完成通知后再用 `task_id` 查询结果。

<span id="012da710f6a6e" />

<Note>
  - 主动轮询时，主账号及其子账号的总查询频率默认不超过 20 QPS。可从每个任务 2～5 秒的查询间隔开始，根据并行任务数调整。
  - 如需批量查询最近 24 小时内提交的任务，或取消 `PENDING` 状态的任务，请参见[管理异步任务](/zh/model-studio/manage-asynchronous-tasks)。
</Note>

<div className="rkb-api">
  <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">GET</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/\{task\_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ### 请求头

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          使用与请求地址对应的 API Key，格式为 `Bearer <API Key>`。
        </div>
      </div>

      <div className="rkb-api-group">
        ### 请求参数 <span id="h3-qt-rq" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          提交任务时返回的 `output.task_id`，填入请求 URL 的 `{task_id}` 路径段。
        </div>
      </div>

      <div className="rkb-api-group">
        ### 响应参数 <span id="h3-qt-rs" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次调用的唯一标识符。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

          查询任务返回的数据。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

              被查询任务的ID。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>task\_status</code><span className="rkb-api-type">string</span></div>

              任务状态。

              - `PENDING`：排队中。
              - `RUNNING`：执行中。
              - `SUCCEEDED`：当任务包含多个子任务时，只要其中一个子任务成功，整个任务的状态就会标记为 `SUCCEEDED`。请查看 `results[].subtask_status` 判断各文件的转写状态。
              - `FAILED`：失败。查看 `code` 和 `message`。
              - `UNKNOWN`：任务不存在或状态未知。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>submit\_time</code><span className="rkb-api-type">string</span></div>

              任务提交时间。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>scheduled\_time</code><span className="rkb-api-type">string</span></div>

              任务被调度执行的时间。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">string</span></div>

              任务结束时间。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>results</code><span className="rkb-api-type">array\[object]</span></div>

              每个待识别音频文件对应的子任务结果列表。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>subtask\_status</code><span className="rkb-api-type">string</span></div>

                  子任务状态。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>file\_url</code><span className="rkb-api-type">string</span></div>

                  文件转写任务中所处理的文件URL。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>transcription\_url</code><span className="rkb-api-type">string</span></div>

                  成功子任务的 JSON 结果文件地址，有效期为 24 小时。下载方式和数据结构见[下载识别结果](#5882b67243tcg)。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span></div>

                  子任务失败的错误码。

                  <Note>
                    仅当子任务失败时返回。
                  </Note>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

                  子任务失败的错误信息。

                  <Note>
                    仅当子任务失败时返回。
                  </Note>
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>task\_metrics</code><span className="rkb-api-type">object</span></div>

              任务整体执行情况统计。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>TOTAL</code><span className="rkb-api-type">integer</span></div>

                  子任务总数。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>SUCCEEDED</code><span className="rkb-api-type">integer</span></div>

                  成功的子任务数。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>FAILED</code><span className="rkb-api-type">integer</span></div>

                  失败的子任务数。
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span></div>

              任务失败时返回的错误码。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

              任务失败时返回的错误信息。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

          用量信息。任务成功后返回。

          <Note>
            - qwen-audio-3.0-asr-flash-filetrans 按识别的语音时长计费（`duration`）。
            - qwen-audio-3.1-asr-flash-filetrans 按输入和输出 Token 计费（`input_tokens`、`output_tokens`），总数见 `total_tokens`。
          </Note>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>duration</code><span className="rkb-api-type">integer</span></div>

              已处理的音频时长，单位为秒。

              <Note>
                qwen-audio-3.0-asr-flash-filetrans 仅对识别为语音的部分计费，静音等非语音片段不计费。
              </Note>
            </div>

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
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="成功">
          ```bash title="请求示例"
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/e5e1c28f-b60b-423f-a007-e73e92c4affe" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY"
          ```

          ```json title="响应节选"
          {
            "request_id": "b0f27e9b-5edf-985b-9d9c-b00261806e85",
            "output": {
              "task_id": "e5e1c28f-b60b-423f-a007-e73e92c4affe",
              "task_status": "SUCCEEDED",
              "submit_time": "2026-11-26 23:40:27.017",
              "scheduled_time": "2026-11-26 23:40:27.065",
              "end_time": "2026-11-26 23:40:27.788",
              "results": [
                {
                  "file_url": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav",
                  "subtask_status": "SUCCEEDED",
                  "transcription_url": "https://example.com/result.json"
                }
              ]
            },
            "usage": {
              "duration": 6,
              "total_tokens": 94,
              "output_tokens": 16,
              "input_tokens": 78
            }
          }
          ```
        </Tab>

        <Tab title="失败">
          ```bash title="请求示例"
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/70c92287-64f1-4bb5-b2fb-5717ff0f5cc0" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY"
          ```

          ```json title="响应节选"
          {
            "request_id": "a7ec39f3-becd-9927-9fac-cc0808100a00",
            "output": {
              "task_id": "70c92287-64f1-4bb5-b2fb-5717ff0f5cc0",
              "task_status": "FAILED",
              "submit_time": "2026-11-26 23:40:27.757",
              "scheduled_time": "2026-11-26 23:40:27.803",
              "end_time": "2026-11-26 23:40:28.418",
              "code": "FILE_403_FORBIDDEN",
              "message": "FILE_403_FORBIDDEN",
              "results": [
                {
                  "file_url": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093-missing.wav",
                  "subtask_status": "FAILED"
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

## 下载识别结果 <span id="5882b67243tcg" />

将 `TRANSCRIPTION_URL` 设为成功子任务返回的 `transcription_url`。下载链接有效期为 24 小时。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>file\_url</code><span className="rkb-api-type">string</span></div>

        输入音视频文件的 URL。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>properties</code><span className="rkb-api-type">object</span></div>

        源音频的属性。

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>audio\_format</code><span className="rkb-api-type">string</span></div>

            源文件中音频的格式。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>channels</code><span className="rkb-api-type">array\[integer]</span></div>

            源文件中音频的音轨索引信息，对单轨音频返回\[0]，对双轨音频返回\[0, 1]，以此类推。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>original\_sampling\_rate</code><span className="rkb-api-type">integer</span></div>

            源文件中音频的采样率（Hz）。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>original\_duration\_in\_milliseconds</code><span className="rkb-api-type">integer</span></div>

            源文件中的原始音频时长（ms）。
          </div>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>transcripts</code><span className="rkb-api-type">array\[object]</span></div>

        各音轨的转写结果。

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>channel\_id</code><span className="rkb-api-type">integer</span></div>

            转写结果的音轨索引，以0为起始。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>content\_duration\_in\_milliseconds</code><span className="rkb-api-type">integer</span></div>

            音轨中识别为语音的时长，单位为毫秒。静音等非语音片段不计入该值，因此该值可能小于原始音频时长。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

            段落级别的语音转写结果。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>sentences</code><span className="rkb-api-type">array\[object]</span></div>

            句子级别的语音转写结果。

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>sentence\_id</code><span className="rkb-api-type">integer</span></div>

                句子编号，从1开始。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>begin\_time</code><span className="rkb-api-type">integer</span></div>

                开始时间戳（ms）。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">integer</span></div>

                结束时间戳（ms）。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                语音转写结果。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>speaker\_id</code><span className="rkb-api-type">integer</span></div>

                当前说话人的索引，以0为起始，用于区分不同的说话人。

                <Note>
                  仅在启用说话人分离功能时，该字段才会显示于识别结果中。
                </Note>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>words</code><span className="rkb-api-type">array\[object]</span></div>

                词级别的语音转写结果。

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>begin\_time</code><span className="rkb-api-type">integer</span></div>

                    开始时间戳（ms）。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">integer</span></div>

                    结束时间戳（ms）。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                    语音转写结果。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>punctuation</code><span className="rkb-api-type">string</span></div>

                    预测出的词之后的标点符号（如有）。
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```bash title="请求示例"
      curl --location --output transcription.json "$TRANSCRIPTION_URL"
      ```

      <Tabs>
        <Tab title="普通转写">
          ```json title="结果文件节选"
          {
            "file_url": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav",
            "properties": {
              "audio_format": "pcm_s16le",
              "channels": [
                0
              ],
              "original_sampling_rate": 16000,
              "original_duration_in_milliseconds": 6228
            },
            "transcripts": [
              {
                "channel_id": 0,
                "content_duration_in_milliseconds": 6050,
                "text": "请把漆远项目的报告发给罗科，下周我们要上线玄枢系统。",
                "sentences": [
                  {
                    "begin_time": 160,
                    "end_time": 6210,
                    "text": "请把漆远项目的报告发给罗科，下周我们要上线玄枢系统。",
                    "sentence_id": 1,
                    "words": [
                      {
                        "begin_time": 160,
                        "end_time": 600,
                        "text": "请把",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 600,
                        "end_time": 840,
                        "text": "漆",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 840,
                        "end_time": 1160,
                        "text": "远",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 1160,
                        "end_time": 1680,
                        "text": "项目的",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 1680,
                        "end_time": 2160,
                        "text": "报告",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 2160,
                        "end_time": 2600,
                        "text": "发给",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 2600,
                        "end_time": 2840,
                        "text": "罗",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 2840,
                        "end_time": 3480,
                        "text": "科",
                        "punctuation": "，"
                      },
                      {
                        "begin_time": 3480,
                        "end_time": 4000,
                        "text": "下周",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 4000,
                        "end_time": 4520,
                        "text": "我们要",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 4520,
                        "end_time": 5160,
                        "text": "上线",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 5160,
                        "end_time": 5440,
                        "text": "玄",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 5440,
                        "end_time": 5680,
                        "text": "枢",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 5680,
                        "end_time": 6210,
                        "text": "系统",
                        "punctuation": "。"
                      }
                    ]
                  }
                ]
              }
            ]
          }
          ```
        </Tab>

        <Tab title="说话人分离">
          ```json title="结果文件节选"
          {
            "file_url": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav",
            "properties": {
              "audio_format": "pcm_s16le",
              "channels": [
                0
              ],
              "original_sampling_rate": 16000,
              "original_duration_in_milliseconds": 6228
            },
            "transcripts": [
              {
                "channel_id": 0,
                "content_duration_in_milliseconds": 6050,
                "text": "请把漆原项目的报告发给罗科，下周我们要上线玄枢系统。",
                "sentences": [
                  {
                    "begin_time": 160,
                    "end_time": 6210,
                    "text": "请把漆原项目的报告发给罗科，下周我们要上线玄枢系统。",
                    "sentence_id": 1,
                    "speaker_id": 0,
                    "words": [
                      {
                        "begin_time": 160,
                        "end_time": 600,
                        "text": "请把",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 600,
                        "end_time": 840,
                        "text": "漆",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 840,
                        "end_time": 1160,
                        "text": "原",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 1160,
                        "end_time": 1680,
                        "text": "项目的",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 1680,
                        "end_time": 2160,
                        "text": "报告",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 2160,
                        "end_time": 2600,
                        "text": "发给",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 2600,
                        "end_time": 2840,
                        "text": "罗",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 2840,
                        "end_time": 3480,
                        "text": "科",
                        "punctuation": "，"
                      },
                      {
                        "begin_time": 3480,
                        "end_time": 4000,
                        "text": "下周",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 4000,
                        "end_time": 4520,
                        "text": "我们要",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 4520,
                        "end_time": 5160,
                        "text": "上线",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 5160,
                        "end_time": 5440,
                        "text": "玄",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 5440,
                        "end_time": 5680,
                        "text": "枢",
                        "punctuation": ""
                      },
                      {
                        "begin_time": 5680,
                        "end_time": 6210,
                        "text": "系统",
                        "punctuation": "。"
                      }
                    ]
                  }
                ]
              }
            ]
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>
