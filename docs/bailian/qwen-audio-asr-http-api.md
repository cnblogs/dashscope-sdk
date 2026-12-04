> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-ASR HTTP API

> 提交音频文件的公网 URL 或 Base64 Data URI，获取转写文本和词级时间戳。支持一次返回结果或通过 SSE 流式返回。

<meta property="og:title" content="Qwen-Audio-ASR HTTP API" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

<span id="h-fl-url" />

<Note>
  示例使用华北2（北京）地域。将 `{WorkspaceId}` 替换为[业务空间 ID](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)，并将环境变量 `DASHSCOPE_API_KEY` 设为该地域的 [API Key](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)。
</Note>

<div className="rkb-api">
  <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">POST</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求头 <span id="h-fl-hd" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          使用与请求地址对应的 API Key，格式为 `Bearer <API Key>`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          请求参数的媒体类型，固定为<code>application/json</code>。
        </div>

        <span id="h-fl-stream-logic" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>X-DashScope-SSE</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          控制结果的返回方式。

          - `enable`：请求流式返回，按响应的 `Content-Type` 选择解析方式。
            - `text/event-stream`：逐个读取 SSE 事件，将 `data:` 后的内容解析为 JSON。
            - `application/json`：按单个 JSON 对象解析整个响应。
          - `disable` 或不传：一次返回最终结果。

          <Note>
            qwen-audio-3.0-asr-flash 在音频时长不少于 1 分钟时才以 SSE 流式方式返回结果。
          </Note>
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求参数 <span id="h-fl-rq" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模型名称。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          输入信息。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>messages</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-required">必填</span></div>

              消息列表。可在待识别音频前添加对话上下文。包含音频的 `user` 消息必须放在最后。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  消息角色。

                  - `user`（必选）：至少一条用户消息须包含待识别的音频。其他用户消息可提供上下文。
                  - `assistant`（可选）：提供之前的模型回复。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-required">必填</span></div>

                  消息内容列表。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      按消息角色选择内容类型。每个请求至少包含一项 `input_audio`。

                      - `input_audio`：`user` 的音频，必填 `input_audio` 对象。
                      - `input_text`：`user` 的上下文，必填 `text` 字段。
                      - `text`：`assistant` 的上下文，必填 `text` 字段。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>input\_audio</code><span className="rkb-api-type">object</span><span className="rkb-api-required">条件必填</span></div>

                      当`type`为`input_audio`时必填。

                      <div className="rkb-api-children">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                          待识别的音频数据，支持两种输入方式。

                          - **公网 URL**：传入可公开访问的音频文件地址，例如 `https://example.com/audio/sample.wav`。
                          - **[Base64 Data URI](https://www.rfc-editor.org/rfc/rfc2397)**：传入与音频格式匹配的 MIME 类型和 Base64 编码的文件内容，例如 `data:audio/wav;base64,{BASE64_ENCODED_DATA}`。MP3 文件可使用 `audio/mpeg`。Base64 编码会增大数据体积，文件大小和时长限制见[音频规格](/zh/model-studio/asr-model#asr_audio_spec02)。

                          <Accordion title="如何生成 Base64 Data URI">
                            以下示例将本地 WAV 文件 `sample.wav` 编码为 Base64 Data URI，输出可直接传给 `input_audio.data`。可使用[示例 WAV 音频](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav)运行示例。

                            <CodeGroup dropdown>
                              ```python
                              import base64
                              from pathlib import Path

                              audio = Path("sample.wav").read_bytes()
                              print("data:audio/wav;base64," + base64.b64encode(audio).decode("ascii"))
                              ```

                              ```java
                              import java.nio.file.Files;
                              import java.nio.file.Paths;
                              import java.util.Base64;

                              public class Main {
                                  public static void main(String[] args) throws Exception {
                                      byte[] audio = Files.readAllBytes(Paths.get("sample.wav"));
                                      System.out.println("data:audio/wav;base64," + Base64.getEncoder().encodeToString(audio));
                                  }
                              }
                              ```
                            </CodeGroup>
                          </Accordion>
                        </div>
                      </div>
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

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

          模型参数。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              填写音频文件的实际格式，例如 `wav`、`mp3` 或 `opus`。支持的格式见[音频规格](/zh/model-studio/asr-model#asr_audio_spec02)。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>sample\_rate</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              音频采样率（Hz）。例如，16 kHz 音频填写 `16000`。支持的采样率见[音频规格](/zh/model-studio/asr-model#asr_audio_spec02)。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>speaker\_diarization\_enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              <Note>
                仅适用于 qwen-audio-3.1-asr-flash。
              </Note>

              是否启用说话人分离，默认值为 `false`。设为 `true` 时，通过响应中的 `speaker_id` 区分说话人，并返回 `output.sentences`。开启后，`keep_dialect` 和 `language_hints` 不生效。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>keep\_dialect</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              <Note>
                仅适用于 qwen-audio-3.1-asr-flash。
              </Note>

              是否保留方言表达。

              - `false`：将方言转写为普通话文本（默认）。
              - `true`：保留方言表达。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>language\_hints</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-optional">可选</span></div>

              指定语种可提高识别准确率。最多传入 4 个语言代码，超出时仅前 4 个生效。无法确定语种时可省略，模型会自动识别。

              <Accordion title="支持的语言代码">
                - `zh`: 中文
                - `en`: 英文
                - `ja`: 日语
                - `ko`: 韩语
                - `vi`: 越南语
                - `th`: 泰语
                - `id`: 印尼语
                - `ms`: 马来语
                - `tl`: 菲律宾语
                - `hi`: 印地语
                - `ar`: 阿拉伯语
                - `fr`: 法语
                - `de`: 德语
                - `es`: 西班牙语
                - `pt`: 葡萄牙语
                - `ru`: 俄语
                - `it`: 意大利语
                - `nl`: 荷兰语
                - `sv`: 瑞典语
                - `da`: 丹麦语
                - `fi`: 芬兰语
                - `no`: 挪威语
                - `el`: 希腊语
                - `pl`: 波兰语
                - `cs`: 捷克语
                - `hu`: 匈牙利语
                - `ro`: 罗马尼亚语
                - `bg`: 保加利亚语
                - `hr`: 克罗地亚语
                - `sk`: 斯洛伐克语

                qwen-audio-3.1-asr-flash 还支持以下语言代码：

                - `tr`: 土耳其语
                - `fa`: 波斯语
                - `mr`: 马拉地语
                - `ml`: 马拉雅拉姆语
                - `ne`: 尼泊尔语
                - `ky`: 吉尔吉斯语
                - `az`: 阿塞拜疆语
                - `ka`: 格鲁吉亚语
                - `hy`: 亚美尼亚语
                - `sl`: 斯洛文尼亚语
                - `sq`: 阿尔巴尼亚语
                - `et`: 爱沙尼亚语
                - `lv`: 拉脱维亚语
                - `lt`: 立陶宛语
                - `ca`: 加泰罗尼亚语
                - `eu`: 巴斯克语
                - `gl`: 加利西亚语
                - `or`: 奥里亚语
                - `dv`: 迪维希语
                - `as`: 阿萨姆语
                - `kmr`: 北库尔德语
                - `tig`: 提格雷语
                - `fy`: 西弗里西亚语
                - `ba`: 巴什基尔语
                - `be`: 白俄罗斯语
                - `tt`: 鞑靼语
                - `ia`: 国际语
                - `mhr`: 草原马里语
                - `tok`: 道本语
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
          </div>
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应参数 <span id="h-fl-rs" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

          输出结果。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>sentence</code><span className="rkb-api-type">object</span></div>

              当前句子的详细信息。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>sentence\_id</code><span className="rkb-api-type">integer</span></div>

                  句子编号，从1开始。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>begin\_time</code><span className="rkb-api-type">integer</span></div>

                  句子开始时间，单位毫秒。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">integer | null</span></div>

                  句子结束时间，单位为毫秒。`sentence_end` 为 `true` 时读取有效值。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                  当前句子的识别文本。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>channel\_id</code><span className="rkb-api-type">integer</span></div>

                  声道编号，从0开始。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>speaker\_id</code><span className="rkb-api-type">integer | null</span></div>

                  <Note>
                    仅 qwen-audio-3.1-asr-flash 支持说话人分离。
                  </Note>

                  开启说话人分离时返回说话人编号；关闭时该字段可能缺省或为 `null`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>sentence\_end</code><span className="rkb-api-type">boolean</span></div>

                  当前句子是否识别完成。

                  - `true`：句子已结束。对 qwen-audio-3.0-asr-flash，此时词级时间戳已固定。
                  - `false`：句子尚未结束，后续事件可能更新文本和时间戳。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>words</code><span className="rkb-api-type">array\[object]</span></div>

                  词级别时间戳列表。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>begin\_time</code><span className="rkb-api-type">integer</span></div>

                      词开始时间，单位毫秒。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">integer</span></div>

                      词结束时间，单位毫秒。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                      词文本。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>punctuation</code><span className="rkb-api-type">string</span></div>

                      词后的标点符号。无标点时为空字符串。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>fixed</code><span className="rkb-api-type">boolean</span></div>

                      词级时间戳是否已固定。使用 qwen-audio-3.1-asr-flash 且未开启说话人分离时，以此字段判断。

                      - `true`：该词的时间戳已固定。
                      - `false`：后续事件可能更新时间戳。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>speaker\_id</code><span className="rkb-api-type">integer | null</span></div>

                      <Note>
                        仅 qwen-audio-3.1-asr-flash 支持说话人分离。
                      </Note>

                      词对应的说话人编号。开启说话人分离时返回编号，未开启时为 `null`。
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

              当前累积的完整识别文本。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>sentences</code><span className="rkb-api-type">array\[object]</span></div>

              <Note>
                仅适用于 qwen-audio-3.1-asr-flash。
              </Note>

              开启说话人分离时返回。包含当前及历史句子的识别结果，每个元素的结构与 `sentence` 相同。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

          当前句子结束时返回用量，中间结果可省略此字段。

          <Note>
            - qwen-audio-3.0-asr-flash 按音频时长（`duration`）计费。
            - qwen-audio-3.1-asr-flash 按输入和输出 Token（`input_tokens`、`output_tokens`）计费，同时返回 `duration` 和 `total_tokens`。
          </Note>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>duration</code><span className="rkb-api-type">integer</span></div>

              已处理的音频时长，单位秒。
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
        <Tab title="非流式">
          ```bash title="请求示例"
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            -H "X-DashScope-SSE: disable" \
            --data '{
            "model": "qwen-audio-3.1-asr-flash",
            "input": {
              "messages": [
                {
                  "role": "user",
                  "content": [
                    {
                      "type": "input_audio",
                      "input_audio": {"data": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"}
                    }
                  ]
                }
              ]
            },
            "parameters": {
              "format": "wav",
              "sample_rate": "16000"
            }
          }'
          ```

          ```json title="响应节选"
          {
            "output": {
              "sentence": {
                "sentence_id": 1,
                "begin_time": 120,
                "end_time": 6228,
                "text": "请把漆园项目的报告发给罗科，下周我们要上线悬枢系统。",
                "channel_id": 0,
                "sentence_end": true,
                "words": [
                  {"begin_time": 120, "end_time": 600, "text": "请把", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 600, "end_time": 840, "text": "漆", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 840, "end_time": 1160, "text": "园", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 1160, "end_time": 1680, "text": "项目的", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 1680, "end_time": 2160, "text": "报告", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 2160, "end_time": 2600, "text": "发给", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 2600, "end_time": 2840, "text": "罗", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 2840, "end_time": 3480, "text": "科", "punctuation": "，", "fixed": true, "speaker_id": null},
                  {"begin_time": 3480, "end_time": 4000, "text": "下周", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 4000, "end_time": 4520, "text": "我们要", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 4520, "end_time": 5160, "text": "上线", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 5160, "end_time": 5360, "text": "悬", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 5360, "end_time": 5680, "text": "枢", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 5680, "end_time": 5880, "text": "系", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 5880, "end_time": 6228, "text": "统", "punctuation": "。", "fixed": true, "speaker_id": null}
                ]
              },
              "text": "请把漆园项目的报告发给罗科，下周我们要上线悬枢系统。"
            },
            "usage": {
              "duration": 6,
              "input_tokens": 78,
              "output_tokens": 16,
              "total_tokens": 94
            },
            "request_id": "2e7a1ccb-766b-9d21-b2e4-762b52bdabab"
          }
          ```
        </Tab>

        <Tab title="流式（SSE）">
          ```bash title="请求示例"
          curl --no-buffer "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            -H "X-DashScope-SSE: enable" \
            --data '{
            "model": "qwen-audio-3.1-asr-flash",
            "input": {
              "messages": [
                {
                  "role": "user",
                  "content": [
                    {
                      "type": "input_audio",
                      "input_audio": {"data": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"}
                    }
                  ]
                }
              ]
            },
            "parameters": {
              "format": "wav",
              "sample_rate": "16000"
            }
          }'
          ```

          ```plaintext title="响应节选"
          data:{"output":{"sentence":{"sentence_id":1,"begin_time":120,"end_time":null,"text":"请把漆园项目的报告发给罗科，下周我们要上线玄枢","channel_id":0,"sentence_end":false,"words":[{"begin_time":120,"end_time":600,"text":"请把","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":600,"end_time":840,"text":"漆","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":840,"end_time":1160,"text":"园","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":1160,"end_time":1680,"text":"项目的","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":1680,"end_time":2160,"text":"报告","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":2160,"end_time":2600,"text":"发给","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":2600,"end_time":2840,"text":"罗","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":2840,"end_time":3480,"text":"科","punctuation":"，","fixed":false,"speaker_id":null},{"begin_time":3480,"end_time":4000,"text":"下周","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":4000,"end_time":4520,"text":"我们要","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":4520,"end_time":5160,"text":"上线","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":5160,"end_time":5360,"text":"玄","punctuation":"","fixed":false,"speaker_id":null},{"begin_time":5360,"end_time":5680,"text":"枢","punctuation":"","fixed":false,"speaker_id":null}]},"text":"请把漆园项目的报告发给罗科，下周我们要上线玄枢"},"request_id":"72ab1a19-770d-90bb-87d5-013aa67cdf5d"}

          data:{"output":{"sentence":{"sentence_id":1,"begin_time":120,"end_time":6228,"text":"请把漆园项目的报告发给罗科，下周我们要上线玄枢系统。","channel_id":0,"sentence_end":true,"words":[{"begin_time":120,"end_time":600,"text":"请把","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":600,"end_time":840,"text":"漆","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":840,"end_time":1160,"text":"园","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":1160,"end_time":1680,"text":"项目的","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":1680,"end_time":2160,"text":"报告","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":2160,"end_time":2600,"text":"发给","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":2600,"end_time":2840,"text":"罗","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":2840,"end_time":3480,"text":"科","punctuation":"，","fixed":true,"speaker_id":null},{"begin_time":3480,"end_time":4000,"text":"下周","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":4000,"end_time":4520,"text":"我们要","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":4520,"end_time":5160,"text":"上线","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":5160,"end_time":5360,"text":"玄","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":5360,"end_time":5680,"text":"枢","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":5680,"end_time":5880,"text":"系","punctuation":"","fixed":true,"speaker_id":null},{"begin_time":5880,"end_time":6228,"text":"统","punctuation":"。","fixed":true,"speaker_id":null}]},"text":"请把漆园项目的报告发给罗科，下周我们要上线玄枢系统。"},"usage":{"duration":6,"input_tokens":78,"output_tokens":16,"total_tokens":94},"request_id":"72ab1a19-770d-90bb-87d5-013aa67cdf5d"}
          ```
        </Tab>

        <Tab title="携带上下文">
          ```bash title="请求示例"
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            -H "X-DashScope-SSE: disable" \
            --data '{
            "model": "qwen-audio-3.1-asr-flash",
            "input": {
              "messages": [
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
                },
                {
                  "role": "user",
                  "content": [
                    {
                      "type": "input_audio",
                      "input_audio": {"data": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"}
                    }
                  ]
                }
              ]
            },
            "parameters": {
              "format": "wav",
              "sample_rate": "16000"
            }
          }'
          ```

          ```json title="响应节选"
          {
            "output": {
              "sentence": {
                "sentence_id": 1,
                "begin_time": 120,
                "end_time": 6228,
                "text": "请把祺元项目的报告发给洛柯，下周我们要上线璇枢系统。",
                "channel_id": 0,
                "sentence_end": true,
                "words": [
                  {"begin_time": 120, "end_time": 600, "text": "请把", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 600, "end_time": 840, "text": "祺", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 840, "end_time": 1160, "text": "元", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 1160, "end_time": 1680, "text": "项目的", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 1680, "end_time": 2160, "text": "报告", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 2160, "end_time": 2600, "text": "发给", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 2600, "end_time": 2840, "text": "洛", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 2840, "end_time": 3480, "text": "柯", "punctuation": "，", "fixed": true, "speaker_id": null},
                  {"begin_time": 3480, "end_time": 4000, "text": "下周", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 4000, "end_time": 4520, "text": "我们要", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 4520, "end_time": 5160, "text": "上线", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 5160, "end_time": 5360, "text": "璇", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 5360, "end_time": 5680, "text": "枢", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 5680, "end_time": 5880, "text": "系", "punctuation": "", "fixed": true, "speaker_id": null},
                  {"begin_time": 5880, "end_time": 6228, "text": "统", "punctuation": "。", "fixed": true, "speaker_id": null}
                ]
              },
              "text": "请把祺元项目的报告发给洛柯，下周我们要上线璇枢系统。"
            },
            "usage": {
              "duration": 6,
              "input_tokens": 100,
              "output_tokens": 16,
              "total_tokens": 116
            },
            "request_id": "062cc295-fa5d-92dd-a3ec-5d56d34a4e1e"
          }
          ```
        </Tab>

        <Tab title="说话人分离">
          ```bash title="请求示例"
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            -H "X-DashScope-SSE: disable" \
            --data '{
            "model": "qwen-audio-3.1-asr-flash",
            "input": {
              "messages": [
                {
                  "role": "user",
                  "content": [
                    {
                      "type": "input_audio",
                      "input_audio": {"data": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"}
                    }
                  ]
                }
              ]
            },
            "parameters": {
              "format": "wav",
              "sample_rate": "16000",
              "speaker_diarization_enabled": true
            }
          }'
          ```

          ```json title="响应节选"
          {
            "output": {
              "sentence": {
                "sentence_id": 1,
                "begin_time": 0,
                "end_time": 6160,
                "text": "请把漆园项目的报告发给罗科，下周我们要上线玄枢系统。",
                "channel_id": 0,
                "speaker_id": 0,
                "sentence_end": true,
                "words": [
                  {"begin_time": 0, "end_time": 473, "text": "请把", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 473, "end_time": 710, "text": "漆", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 710, "end_time": 947, "text": "园", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 947, "end_time": 1658, "text": "项目的", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 1658, "end_time": 2132, "text": "报告", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 2132, "end_time": 2606, "text": "发给", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 2606, "end_time": 2843, "text": "罗", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 2843, "end_time": 3316, "text": "科", "punctuation": "，", "fixed": true, "speaker_id": 0},
                  {"begin_time": 3316, "end_time": 3790, "text": "下周", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 3790, "end_time": 4501, "text": "我们要", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 4501, "end_time": 4975, "text": "上线", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 4975, "end_time": 5212, "text": "玄", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 5212, "end_time": 5449, "text": "枢", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 5449, "end_time": 5686, "text": "系", "punctuation": "", "fixed": true, "speaker_id": 0},
                  {"begin_time": 5686, "end_time": 6160, "text": "统", "punctuation": "。", "fixed": true, "speaker_id": 0}
                ]
              },
              "text": "请把漆园项目的报告发给罗科，下周我们要上线玄枢系统。",
              "sentences": [
                {
                  "sentence_id": 1,
                  "begin_time": 0,
                  "end_time": 6160,
                  "text": "请把漆园项目的报告发给罗科，下周我们要上线玄枢系统。",
                  "channel_id": 0,
                  "speaker_id": 0,
                  "sentence_end": true,
                  "words": [
                    {"begin_time": 0, "end_time": 473, "text": "请把", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 473, "end_time": 710, "text": "漆", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 710, "end_time": 947, "text": "园", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 947, "end_time": 1658, "text": "项目的", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 1658, "end_time": 2132, "text": "报告", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 2132, "end_time": 2606, "text": "发给", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 2606, "end_time": 2843, "text": "罗", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 2843, "end_time": 3316, "text": "科", "punctuation": "，", "fixed": true, "speaker_id": 0},
                    {"begin_time": 3316, "end_time": 3790, "text": "下周", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 3790, "end_time": 4501, "text": "我们要", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 4501, "end_time": 4975, "text": "上线", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 4975, "end_time": 5212, "text": "玄", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 5212, "end_time": 5449, "text": "枢", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 5449, "end_time": 5686, "text": "系", "punctuation": "", "fixed": true, "speaker_id": 0},
                    {"begin_time": 5686, "end_time": 6160, "text": "统", "punctuation": "。", "fixed": true, "speaker_id": 0}
                  ]
                }
              ]
            },
            "usage": {
              "duration": 6,
              "input_tokens": 78,
              "output_tokens": 31,
              "total_tokens": 109
            },
            "request_id": "f224bd86-52f0-95b3-96ca-a58889f08d1f"
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>
