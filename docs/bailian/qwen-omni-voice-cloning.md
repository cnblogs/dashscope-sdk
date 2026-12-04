> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Omni 与 LiveTranslate 音色复刻 HTTP API 参考

> 创建、查询和删除 Omni 复刻音色，以及创建和删除 LiveTranslate 预建音色。

<meta property="og:title" content="Qwen-Omni 与 LiveTranslate 音色复刻 HTTP API 参考" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   font-size: 14px;   line-height: 1.75;   color: inherit; } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start;   scrollbar-gutter: stable;   overscroll-behavior: contain; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } .rkb-api .rkb-api-examples pre \{ max-height: none; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } .rkb-api .rkb-api-examples \[data-component-part="code-block-root"] \{   height: auto !important;   max-height: none !important; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);     max-height: calc(100vh - var(--rkb-api-top) - 24px);     max-height: calc(100dvh - var(--rkb-api-top) - 24px);     overflow: auto;   } } @media (max-height: 500px) \{   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } } @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } }</style>

<style>.rkb-api .rkb-api-children \{ margin-left: 0; padding-left: 0; border-left: 0; } @container rkb-api (max-width: 719px) \{   .rkb-api details > div \{ margin-left: 8px; margin-right: 8px; }   .rkb-api details > summary \{ padding-left: 8px; padding-right: 8px; } }</style>

本文适用于 Qwen-Omni、Qwen-Omni-Realtime 和 Qwen-LiveTranslate-Realtime 的 `qwen-voice-enrollment` 接口。

| 目标模型                         | 本文提供的操作          |
| ---------------------------- | ---------------- |
| Qwen-Omni、Qwen-Omni-Realtime | 创建音色、查询音色列表、删除音色 |
| Qwen-LiveTranslate-Realtime  | 创建预建音色、删除预建音色    |

先[获取 API Key](/zh/model-studio/get-api-key)并[配置环境变量](/zh/model-studio/get-api-key#20b17d4430qvt)。请求示例读取 `DASHSCOPE_API_KEY`。使用不同 API 管理同一音色时，请使用同一账号。

## 接口地址 <span id="h2-url" />

### Qwen-Omni、Qwen-Omni-Realtime <span id="h3-url-enrollment" />

<Tabs>
  <Tab title="华北2（北京）">
    `POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization`
  </Tab>

  <Tab title="新加坡">
    `POST https://{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com/api/v1/services/audio/tts/customization`
  </Tab>
</Tabs>

将 `{WorkspaceId}` 替换为真实的[Workspace ID](/zh/model-studio/regions#h2_migrate_domain)，可在百炼控制台的**业务空间详情**页面查看。北京和新加坡的 API Key 不同。

<Tip>
  阿里云百炼为华北2（北京）、新加坡地域推出了业务空间专属域名，能够为推理请求提供卓越的性能和更高的稳定性，建议迁移至新域名：

  - 华北2（北京）地域：从 `dashscope.aliyuncs.com` 迁移至 `{WorkspaceId}.cn-beijing.maas.aliyuncs.com`。
  - 新加坡地域：从 `dashscope-intl.aliyuncs.com` 迁移至 `{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com`。

  现有域名仍可正常使用。
</Tip>

### Qwen-LiveTranslate-Realtime

华北2（北京）地域：

`POST https://dashscope.aliyuncs.com/api/v1/services/audio/tts/customization`

## 请求头 <span id="h2-headers" />

<div className="rkb-api">
  <div className="rkb-api-fields">
    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

      鉴权令牌，格式为`Bearer <your_api_key>`，使用时，将"`<your_api_key>`"替换为实际的API Key。
    </div>

    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

      固定为 `application/json`。
    </div>
  </div>
</div>

## 音频要求与费用

Qwen-Omni、Qwen-Omni-Realtime：输入音频支持 WAV（16bit）、MP3、M4A，推荐 10～20 秒，最长 60 秒，文件小于 10 MB，采样率不低于 24 kHz，且为单声道。音频必须包含至少 3 秒连续清晰朗读，停顿不超过 2 秒；整段音频应避免背景音乐、噪音或其他人声。请使用正常说话音频，不要上传歌曲或唱歌音频。支持的语种与方言见下方 `language` 参数；录制建议见[音频要求](/zh/model-studio/qwen-omni-voice-cloning-user-guide#fe3daa6c3f7jw)。

复刻步骤、完整示例与费用见[声音复刻用户指南](/zh/model-studio/qwen-omni-voice-cloning-user-guide)。

Qwen-LiveTranslate-Realtime：支持 `qwen3.8-livetranslate-flash-realtime` 和 `qwen3.5-livetranslate-flash-realtime`。本节介绍提前创建音色；翻译过程中实时提取输入音色的方式见[音色配置](/zh/model-studio/livetranslate-realtime-voice-cloning-api)。提前创建音色另行计费，模型调用仍按 Token 用量计费，见[计费说明](/zh/model-studio/qwen3-5-livetranslate-flash-realtime#e02a82e668y2c)。参考音频使用公网可访问的 URL。

## 请求体 <span id="h2-create" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-create-enrollment" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="1eaa57d82did9" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="create-voice" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-cr-rq" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h2-list" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="401d33226330i" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-ls-rq" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h2-delete" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="c2e73bd5335sz" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="delete-voice" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-dl-rq" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} />

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        固定为 `qwen-voice-enrollment`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">（必选）</span></div>

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>action</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

              操作类型：

              - `create`：创建音色。
              - `list`：查询音色列表（仅 Qwen-Omni、Qwen-Omni-Realtime）。
              - `delete`：删除音色。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>target\_model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（创建时必选）</span></div>

              后续使用音色的目标模型。必须与后续调用时使用的模型一致，否则调用失败。

              Qwen-Omni、Qwen-Omni-Realtime：驱动音色的全模态模型：

              - qwen3.8-omni-flash-realtime
              - qwen3.5-omni-plus-realtime
              - qwen3.5-omni-flash-realtime
              - qwen3.5-omni-plus
              - qwen3.5-omni-flash
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">object</span><span className="rkb-api-required">（创建时必选）</span></div>

              参考音频对象。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

                    Qwen-Omni、Qwen-Omni-Realtime：用于复刻的音频（录制时需遵循[录音操作指南](/zh/model-studio/qwen-omni-voice-cloning-user-guide#8d342f3949vge)，音频需满足[音频要求](/zh/model-studio/qwen-omni-voice-cloning-user-guide#fe3daa6c3f7jw)）。

                    Qwen-Omni、Qwen-Omni-Realtime 可通过以下两种方式提交音频数据：

                    1. [Data URL](https://www.rfc-editor.org/rfc/rfc2397)

                       格式：`data:<mediatype>;base64,<data>`

                       - `<mediatype>`：MIME类型

                         - WAV：`audio/wav`
                         - MP3：`audio/mpeg`
                         - M4A：`audio/mp4`
                       - `<data>`：音频转成的Base64编码的字符串

                         Base64编码会增大体积，请控制原文件大小，确保编码后仍小于10MB
                       - 示例：`data:audio/wav;base64,SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjU4LjI5LjEwMAAAAAAAAAAAAAAA//PAxABQ/BXRbMPe4IQAhl9`

                    2. 音频URL（推荐将音频[上传至OSS](https://help.aliyun.com/zh/oss/user-guide/simple-upload#a632b50f190j8)）

                       - 文件大小不超过10MB
                       - URL必须公网可访问且无需鉴权

                    <div className="rkb-api-children">
                      <Accordion title="Data URL 编码示例">
                        <CodeGroup dropdown>
                          ```python
                          import base64, pathlib

                          # input.mp3为用于声音复刻的本地音频文件，请替换为自己的音频文件路径，确保其符合音频要求
                          file_path = pathlib.Path("input.mp3")
                          base64_str = base64.b64encode(file_path.read_bytes()).decode()
                          data_uri = f"data:audio/mpeg;base64,{base64_str}"
                          ```

                          ```java expandable
                          import java.nio.file.*;
                          import java.util.Base64;

                          public class Main {
                              /**
                               * filePath为用于声音复刻的本地音频文件，请替换为自己的音频文件路径，确保其符合音频要求
                               */
                              public static String toDataUrl(String filePath) throws Exception {
                                  byte[] bytes = Files.readAllBytes(Paths.get(filePath));
                                  String encoded = Base64.getEncoder().encodeToString(bytes);
                                  return "data:audio/mpeg;base64," + encoded;
                              }

                              // 使用示例
                              public static void main(String[] args) throws Exception {
                                  System.out.println(toDataUrl("input.mp3"));
                              }
                          }
                          ```
                        </CodeGroup>
                      </Accordion>
                    </div>

                    Qwen-LiveTranslate-Realtime：参考音频的公网 URL。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>preferred\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（创建时必选）</span></div>

              Qwen-Omni、Qwen-Omni-Realtime：为音色指定一个便于识别的名称（仅允许数字、大小写字母和下划线，不超过16个字符）。

              > 该关键字会在复刻的音色名中出现，例如关键字为“guanyu”，最终音色名为“qwen-omni-vc-guanyu-voice-20250812105009984-838b”

              Qwen-LiveTranslate-Realtime：音色名称中的标识。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（创建时可选）</span></div>

              Qwen-Omni、Qwen-Omni-Realtime：与`audio` 对象中的 `data`音频内容相匹配的文本。

              传入该参数后，服务端会对比音频与该文本的差异，若差异过大，将返回Audio.PreprocessError。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（创建时可选）</span></div>

              适用于 Qwen-Omni、Qwen-Omni-Realtime。

              `audio` 对象中的 `data`音频对应的语种。

              支持`zh`（中文）、`en`（英文）、`de`（德语）、`it`（意大利语）、`pt`（葡萄牙语）、`es`（西班牙语）、`ja`（日语）、`ko`（韩语）、`fr`（法语）、`ru`（俄语）、`th`（泰语）、`id`（印尼语）、`ar`（阿拉伯语）、`cs`（捷克语）、`da`（丹麦语）、`nl`（荷兰语）、`fi`（芬兰语）、`he`（希伯来语）、`hi`（印地语）、`is`（冰岛语）、`ms`（马来语）、`no`（挪威语）、`fa`（波斯语）、`pl`（波兰语）、`sv`（瑞典语）、`tl`（他加禄语）、`tr`（土耳其语）、`ur`（乌尔都语）、`vi`（越南语）。

              中文方言：`Dongbei`（东北话）、`Shannxi`（陕西话）、`Sichuan`（四川话）、`Henan`（河南话）、`Changsha`（长沙话）、`Tianjin`（天津话）、`Hangzhou`（杭州话）、`Liaoning`（辽宁话）、`Shenyang`（沈阳话）、`Anshan`（鞍山话）。

              若使用该参数，设置的语种要和实际用于复刻的音频的语种一致。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>page\_index</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（查询列表时可选）</span></div>

              页码索引。

              默认值为 `0`，取值范围：\[0, 1000000]。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（查询列表时可选）</span></div>

              每页包含数据条数。

              默认值为 `10`，取值范围：\[0, 1000000]。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（删除时必选）</span></div>

              待删除的复刻音色或预建音色 ID。

              Qwen-Omni、Qwen-Omni-Realtime 删除音色后会释放对应的音色额度。
            </div>
          </Accordion>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span><span className="rkb-api-required">（创建时条件必选）</span></div>

        适用于 Qwen-Omni、Qwen-Omni-Realtime。

        配置参数对象。使用 qwen3.8-omni 系列模型时，须通过此对象传入 `voice_clone_mode`。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice\_clone\_mode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（条件必选）</span></div>

              声音复刻模式。使用qwen3.8-omni系列模型时必传，不传时默认回退到qwen3.5-omni talker system instruct模式（兼容旧服务）。

              可选值：

              - `normal`：普通模式
              - `dialect`：方言模式
              - `crosslingual`：跨语言模式
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>skip\_audio\_process</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">（可选）</span></div>

              默认值：`false`。

              是否跳过音频预处理。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ### 请求示例

      <Tabs>
        <Tab title="创建">
          <Tabs>
            <Tab title="qwen3.8-omni-flash-realtime">
              cURL 示例使用音频 URL，请将 `https://xxx.wav` 替换为实际地址。Python 和 Java 示例读取本地音频，请将 `input.mp3` 替换为实际文件路径。

              <CodeGroup dropdown>
                ```bash cURL expandable
                # 未配置环境变量时，将下方 $DASHSCOPE_API_KEY 替换为实际 API Key。
                # ======= 重要提示 =======
                # 以下为华北2（北京）地域的URL。请将 {WorkspaceId} 替换为您的百炼业务空间ID，各地域的URL不同。
                # 新加坡地域和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
                # === 执行时请删除该注释 ===

                curl -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -H "Content-Type: application/json" \
                -d '{
                    "model": "qwen-voice-enrollment",
                    "input": {
                        "action": "create",
                        "target_model": "qwen3.8-omni-flash-realtime",
                        "preferred_name": "chinese",
                        "audio": {
                            "data": "https://xxx.wav"
                        }
                    },
                    "parameters": {
                        "skip_audio_process": false,
                        "voice_clone_mode": "normal"
                    }
                }'
                ```

                ```python Python expandable
                import os
                import requests
                import base64, pathlib

                target_model = "qwen3.8-omni-flash-realtime"
                preferred_name = "guanyu"
                audio_mime_type = "audio/mpeg"

                file_path = pathlib.Path("input.mp3")
                base64_str = base64.b64encode(file_path.read_bytes()).decode()
                data_uri = f"data:{audio_mime_type};base64,{base64_str}"

                # 新加坡和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
                # 若没有配置环境变量，请用百炼API Key将下行替换为：api_key = "sk-xxx"
                api_key = os.getenv("DASHSCOPE_API_KEY")
                # 以下为华北2（北京）地域的URL。请将 {WorkspaceId} 替换为您的百炼业务空间ID，各地域的URL不同。
                url = "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization"

                payload = {
                    "model": "qwen-voice-enrollment", # 不要修改这个值
                    "parameters": {"voice_clone_mode": "normal"},
                    "input": {
                        "action": "create",
                        "target_model": target_model,
                        "preferred_name": preferred_name,
                        "audio": {
                            "data": data_uri
                        }
                    }
                }

                headers = {
                    "Authorization": f"Bearer {api_key}",
                    "Content-Type": "application/json"
                }

                # 发送 POST 请求
                resp = requests.post(url, json=payload, headers=headers)

                if resp.status_code == 200:
                    data = resp.json()
                    voice = data["output"]["voice"]
                    print(f"生成的 voice 参数为: {voice}")
                else:
                    print("请求失败:", resp.status_code, resp.text)
                ```

                ```java Java expandable
                import com.google.gson.Gson;
                import com.google.gson.JsonObject;

                import java.io.*;
                import java.net.HttpURLConnection;
                import java.net.URL;
                import java.nio.file.*;
                import java.util.Base64;

                public class Main {
                    private static final String TARGET_MODEL = "qwen3.8-omni-flash-realtime";
                    private static final String PREFERRED_NAME = "guanyu";
                    private static final String AUDIO_FILE = "input.mp3";
                    private static final String AUDIO_MIME_TYPE = "audio/mpeg";

                    public static String toDataUrl(String filePath) throws Exception {
                        byte[] bytes = Files.readAllBytes(Paths.get(filePath));
                        String encoded = Base64.getEncoder().encodeToString(bytes);
                        return "data:" + AUDIO_MIME_TYPE + ";base64," + encoded;
                    }

                    public static void main(String[] args) {
                        // 新加坡和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
                        // 若没有配置环境变量，请用百炼API Key将下行替换为：String apiKey = "sk-xxx";
                        String apiKey = System.getenv("DASHSCOPE_API_KEY");
                        // 以下为华北2（北京）地域的URL。请将 {WorkspaceId} 替换为您的百炼业务空间ID，各地域的URL不同。
                        String apiUrl = "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization";

                        try {
                            // 构造 JSON 请求体（注意内部的引号需转义）
                            String jsonPayload =
                                    "{"
                                            + "\"model\": \"qwen-voice-enrollment\"," // 不要修改该值
                                            + "\"parameters\": {\"voice_clone_mode\": \"normal\"},"
                                            + "\"input\": {"
                                            +     "\"action\": \"create\","
                                            +     "\"target_model\": \"" + TARGET_MODEL + "\","
                                            +     "\"preferred_name\": \"" + PREFERRED_NAME + "\","
                                            +     "\"audio\": {"
                                            +         "\"data\": \"" + toDataUrl(AUDIO_FILE) + "\""
                                            +     "}"
                                            + "}"
                                            + "}";

                            HttpURLConnection con = (HttpURLConnection) new URL(apiUrl).openConnection();
                            con.setRequestMethod("POST");
                            con.setRequestProperty("Authorization", "Bearer " + apiKey);
                            con.setRequestProperty("Content-Type", "application/json");
                            con.setDoOutput(true);

                            // 发送请求体
                            try (OutputStream os = con.getOutputStream()) {
                                os.write(jsonPayload.getBytes("UTF-8"));
                            }

                            int status = con.getResponseCode();
                            InputStream is = (status >= 200 && status < 300)
                                    ? con.getInputStream()
                                    : con.getErrorStream();

                            StringBuilder response = new StringBuilder();
                            try (BufferedReader br = new BufferedReader(new InputStreamReader(is, "UTF-8"))) {
                                String line;
                                while ((line = br.readLine()) != null) {
                                    response.append(line);
                                }
                            }

                            System.out.println("HTTP 状态码: " + status);
                            System.out.println("返回内容: " + response.toString());

                            if (status == 200) {
                                // 解析 JSON
                                Gson gson = new Gson();
                                JsonObject jsonObj = gson.fromJson(response.toString(), JsonObject.class);
                                String voice = jsonObj.getAsJsonObject("output").get("voice").getAsString();
                                System.out.println("生成的 voice 参数为: " + voice);
                            }

                        } catch (Exception e) {
                            e.printStackTrace();
                        }
                    }
                }
                ```
              </CodeGroup>
            </Tab>

            <Tab title="qwen3.8-livetranslate-flash-realtime">
              ```http
              POST https://dashscope.aliyuncs.com/api/v1/services/audio/tts/customization
              Authorization: Bearer <your_api_key>
              Content-Type: application/json
              ```

              ```bash expandable
              curl -X POST 'https://dashscope.aliyuncs.com/api/v1/services/audio/tts/customization' \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -H 'Content-Type: application/json' \
                -d '{
                  "model": "qwen-voice-enrollment",
                  "input": {
                    "action": "create",
                    "target_model": "qwen3.8-livetranslate-flash-realtime",
                    "preferred_name": "tmtest381103",
                    "audio": {
                      "data": "https://dashscope.oss-cn-beijing.aliyuncs.com/samples/audio/cosyvoice/cosyvoice-zeroshot-sample.wav"
                    }
                  }
                }'
              ```
            </Tab>
          </Tabs>
        </Tab>

        <Tab title="查询列表">
          <Tabs>
            <Tab title="Qwen-Omni">
              <CodeGroup dropdown>
                ```bash cURL expandable
                # 未配置环境变量时，将下方 $DASHSCOPE_API_KEY 替换为实际 API Key。
                # ======= 重要提示 =======
                # 以下为华北2（北京）地域的URL。请将 {WorkspaceId} 替换为您的百炼业务空间ID，各地域的URL不同。
                # 新加坡地域和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
                # === 执行时请删除该注释 ===

                curl --location --request POST 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization' \
                --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
                --header 'Content-Type: application/json' \
                --data '{
                    "model": "qwen-voice-enrollment",
                    "input": {
                        "action": "list",
                        "page_size": 10,
                        "page_index": 0
                    }
                }'
                ```

                ```python Python expandable
                import os
                import requests

                # 新加坡和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
                # 若没有配置环境变量，请用百炼API Key将下行替换为：api_key = "sk-xxx"
                api_key = os.getenv("DASHSCOPE_API_KEY")
                # 以下为华北2（北京）地域的URL。请将 {WorkspaceId} 替换为您的百炼业务空间ID，各地域的URL不同。
                url = "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization"

                payload = {
                    "model": "qwen-voice-enrollment", # 不要修改该值
                    "input": {
                        "action": "list",
                        "page_size": 10,
                        "page_index": 0
                    }
                }

                headers = {
                    "Authorization": f"Bearer {api_key}",
                    "Content-Type": "application/json"
                }

                response = requests.post(url, json=payload, headers=headers)

                print("HTTP 状态码:", response.status_code)

                if response.status_code == 200:
                    data = response.json()
                    voice_list = data["output"]["voice_list"]

                    print("查询到的音色列表：")
                    for item in voice_list:
                        print(f"- 音色: {item['voice']}  创建时间: {item['gmt_create']}  模型: {item['target_model']}")
                else:
                    print("请求失败:", response.text)
                ```

                ```java Java expandable
                import com.google.gson.Gson;
                import com.google.gson.JsonArray;
                import com.google.gson.JsonObject;

                import java.io.BufferedReader;
                import java.io.InputStreamReader;
                import java.io.OutputStream;
                import java.net.HttpURLConnection;
                import java.net.URL;

                public class Main {
                    public static void main(String[] args) {
                        // 新加坡和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
                        // 若没有配置环境变量，请用百炼API Key将下行替换为：String apiKey = "sk-xxx";
                        String apiKey = System.getenv("DASHSCOPE_API_KEY");
                        // 以下为华北2（北京）地域的URL。请将 {WorkspaceId} 替换为您的百炼业务空间ID，各地域的URL不同。
                        String apiUrl = "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization";

                        // JSON 请求体（旧版本 Java 无 """ 多行字符串）
                        String jsonPayload =
                                "{"
                                        + "\"model\": \"qwen-voice-enrollment\"," // 不要修改该值
                                        + "\"input\": {"
                                        +     "\"action\": \"list\","
                                        +     "\"page_size\": 10,"
                                        +     "\"page_index\": 0"
                                        + "}"
                                        + "}";

                        try {
                            HttpURLConnection con = (HttpURLConnection) new URL(apiUrl).openConnection();
                            con.setRequestMethod("POST");
                            con.setRequestProperty("Authorization", "Bearer " + apiKey);
                            con.setRequestProperty("Content-Type", "application/json");
                            con.setDoOutput(true);

                            try (OutputStream os = con.getOutputStream()) {
                                os.write(jsonPayload.getBytes("UTF-8"));
                            }

                            int status = con.getResponseCode();
                            BufferedReader br = new BufferedReader(new InputStreamReader(
                                    status >= 200 && status < 300 ? con.getInputStream() : con.getErrorStream(), "UTF-8"));

                            StringBuilder response = new StringBuilder();
                            String line;
                            while ((line = br.readLine()) != null) {
                                response.append(line);
                            }
                            br.close();

                            System.out.println("HTTP 状态码: " + status);
                            System.out.println("返回 JSON: " + response.toString());

                            if (status == 200) {
                                Gson gson = new Gson();
                                JsonObject jsonObj = gson.fromJson(response.toString(), JsonObject.class);
                                JsonArray voiceList = jsonObj.getAsJsonObject("output").getAsJsonArray("voice_list");

                                System.out.println("\n 查询到的音色列表：");
                                for (int i = 0; i < voiceList.size(); i++) {
                                    JsonObject voiceItem = voiceList.get(i).getAsJsonObject();
                                    String voice = voiceItem.get("voice").getAsString();
                                    String gmtCreate = voiceItem.get("gmt_create").getAsString();
                                    String targetModel = voiceItem.get("target_model").getAsString();

                                    System.out.printf("- 音色: %s  创建时间: %s  模型: %s\n",
                                            voice, gmtCreate, targetModel);
                                }
                            }

                        } catch (Exception e) {
                            e.printStackTrace();
                        }
                    }
                }
                ```
              </CodeGroup>
            </Tab>
          </Tabs>
        </Tab>

        <Tab title="删除">
          <Tabs>
            <Tab title="Qwen-Omni">
              将 `yourVoice` 替换为要删除的音色名称。

              <CodeGroup dropdown>
                ```bash cURL expandable
                # 未配置环境变量时，将下方 $DASHSCOPE_API_KEY 替换为实际 API Key。
                # ======= 重要提示 =======
                # 以下为华北2（北京）地域的URL。请将 {WorkspaceId} 替换为您的百炼业务空间ID，各地域的URL不同。
                # 新加坡地域和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
                # === 执行时请删除该注释 ===

                curl --location --request POST 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization' \
                --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
                --header 'Content-Type: application/json' \
                --data '{
                    "model": "qwen-voice-enrollment",
                    "input": {
                        "action": "delete",
                        "voice": "yourVoice"
                    }
                }'
                ```

                ```python Python expandable
                import os
                import requests

                # 新加坡和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
                # 若没有配置环境变量，请用百炼API Key将下行替换为：api_key = "sk-xxx"
                api_key = os.getenv("DASHSCOPE_API_KEY")
                # 以下为华北2（北京）地域的URL。请将 {WorkspaceId} 替换为您的百炼业务空间ID，各地域的URL不同。
                url = "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization"

                voice_to_delete = "yourVoice"  # 要删除的音色（替换为真实值）

                payload = {
                    "model": "qwen-voice-enrollment", # 不要修改该值
                    "input": {
                        "action": "delete",
                        "voice": voice_to_delete
                    }
                }

                headers = {
                    "Authorization": f"Bearer {api_key}",
                    "Content-Type": "application/json"
                }

                response = requests.post(url, json=payload, headers=headers)

                print("HTTP 状态码:", response.status_code)

                if response.status_code == 200:
                    data = response.json()
                    request_id = data["request_id"]

                    print(f"删除成功")
                    print(f"Request ID: {request_id}")
                else:
                    print("请求失败:", response.text)
                ```

                ```java Java expandable
                import com.google.gson.Gson;
                import com.google.gson.JsonObject;

                import java.io.BufferedReader;
                import java.io.InputStreamReader;
                import java.io.OutputStream;
                import java.net.HttpURLConnection;
                import java.net.URL;

                public class Main {
                    public static void main(String[] args) {
                        // 新加坡和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
                        // 若没有配置环境变量，请用百炼API Key将下行替换为：String apiKey = "sk-xxx";
                        String apiKey = System.getenv("DASHSCOPE_API_KEY");
                        // 以下为华北2（北京）地域的URL。请将 {WorkspaceId} 替换为您的百炼业务空间ID，各地域的URL不同。
                        String apiUrl = "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization";
                        String voiceToDelete = "yourVoice"; // 要删除的音色（替换为真实值）

                        // 构造 JSON 请求体（字符串拼接，兼容 Java 8）
                        String jsonPayload =
                                "{"
                                        + "\"model\": \"qwen-voice-enrollment\"," // 不要修改该值
                                        + "\"input\": {"
                                        +     "\"action\": \"delete\","
                                        +     "\"voice\": \"" + voiceToDelete + "\""
                                        + "}"
                                        + "}";

                        try {
                            // 建立 POST 连接
                            HttpURLConnection con = (HttpURLConnection) new URL(apiUrl).openConnection();
                            con.setRequestMethod("POST");
                            con.setRequestProperty("Authorization", "Bearer " + apiKey);
                            con.setRequestProperty("Content-Type", "application/json");
                            con.setDoOutput(true);

                            // 发送请求体
                            try (OutputStream os = con.getOutputStream()) {
                                os.write(jsonPayload.getBytes("UTF-8"));
                            }

                            int status = con.getResponseCode();
                            BufferedReader br = new BufferedReader(new InputStreamReader(
                                    status >= 200 && status < 300 ? con.getInputStream() : con.getErrorStream(), "UTF-8"));

                            StringBuilder response = new StringBuilder();
                            String line;
                            while ((line = br.readLine()) != null) {
                                response.append(line);
                            }
                            br.close();

                            System.out.println("HTTP 状态码: " + status);
                            System.out.println("返回 JSON: " + response.toString());

                            if (status == 200) {
                                Gson gson = new Gson();
                                JsonObject jsonObj = gson.fromJson(response.toString(), JsonObject.class);
                                String requestId = jsonObj.get("request_id").getAsString();

                                System.out.println("删除成功");
                                System.out.println("Request ID: " + requestId);
                            }

                        } catch (Exception e) {
                            e.printStackTrace();
                        }
                    }
                }
                ```
              </CodeGroup>
            </Tab>

            <Tab title="LiveTranslate">
              ```bash
              curl -X POST 'https://dashscope.aliyuncs.com/api/v1/services/audio/tts/customization' \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -H 'Content-Type: application/json' \
                -d '{
                  "model": "qwen-voice-enrollment",
                  "input": {"action": "delete", "voice": "VOICE_ID"}
                }'
              ```
            </Tab>
          </Tabs>
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 返回体 <span id="h3-cr-rs" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-ls-rs" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-dl-rs" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} />

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

        本次调用的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

        创建和查询列表时返回；删除时无此字段。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（创建时返回）</span></div>

              Qwen-Omni、Qwen-Omni-Realtime：音色名称，可用于后续 Omni 接口的 `voice` 参数。

              Qwen-LiveTranslate-Realtime：创建的音色 ID，在后续翻译会话的 `voice` 中使用。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>target\_model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（创建时返回）</span></div>

              Qwen-Omni、Qwen-Omni-Realtime：驱动音色的全模态模型：

              - qwen3.8-omni-flash-realtime

              - qwen3.5-omni-plus-realtime

              - qwen3.5-omni-flash-realtime

              - qwen3.5-omni-plus

              - qwen3.5-omni-flash

              必须与后续调用全模态接口时使用的模型一致，否则合成会失败。

              Qwen-LiveTranslate-Realtime：创建音色时指定的目标模型。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice\_list</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-required">（查询列表时返回）</span></div>

              查询到的音色列表。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>gmt\_create</code><span className="rkb-api-type">string</span></div>

                    创建时间。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span></div>

                    音色名称，可用于后续 Omni 接口的 `voice` 参数。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>target\_model</code><span className="rkb-api-type">string</span></div>

                    驱动音色的全模态模型：

                    - qwen3.8-omni-flash-realtime

                    - qwen3.5-omni-plus-realtime

                    - qwen3.5-omni-flash-realtime

                    - qwen3.5-omni-plus

                    - qwen3.5-omni-flash

                    必须与后续调用全模态接口时使用的模型一致，否则合成会失败。
                  </div>
                </Accordion>
              </div>
            </div>
          </Accordion>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

        适用于 Qwen-Omni、Qwen-Omni-Realtime。本次请求用量信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>count</code><span className="rkb-api-type">integer</span></div>

              本次请求实际计入费用的“创建音色”次数，本次请求的费用为 count × 0.01<span>元</span>。

              创建音色时为 1；查询或删除音色不计费，为 0。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ### 响应示例

      <Tabs>
        <Tab title="创建">
          <Tabs>
            <Tab title="qwen3.8-omni-flash-realtime">
              <Tabs>
                <Tab title="响应结构">
                  ```json expandable
                  {
                      "output": {
                          "voice": "yourVoice",
                          "target_model": "qwen3.8-omni-flash-realtime"
                      },
                      "usage": {
                          "count": 1
                      },
                      "request_id": "yourRequestId"
                  }
                  ```
                </Tab>

                <Tab title="返回示例">
                  ```json
                  {"output":{"target_model":"qwen3.8-omni-flash-realtime","voice":"qwen-omni-vc-chinese-voice-20260911161744020-3f9d"},"usage":{"count":1},"request_id":"7a36a3cb-be34-9be8-a127-df2449d51ab2"}
                  ```
                </Tab>
              </Tabs>
            </Tab>

            <Tab title="qwen3.8-livetranslate-flash-realtime">
              以下响应示例为节选。

              ```json
              {
                "output": {
                  "voice": "VOICE_ID",
                  "target_model": "qwen3.8-livetranslate-flash-realtime"
                },
                "request_id": "REQUEST_ID"
              }
              ```
            </Tab>
          </Tabs>
        </Tab>

        <Tab title="查询列表">
          <Tabs>
            <Tab title="Qwen-Omni">
              ```json expandable
              {
                  "output": {
                      "voice_list": [
                          {
                              "voice": "yourVoice1",
                              "gmt_create": "2025-08-11 17:59:32",
                              "target_model": "qwen3.5-omni-plus-realtime"
                          },
                          {
                              "voice": "yourVoice2",
                              "gmt_create": "2025-08-11 17:38:10",
                              "target_model": "qwen3.5-omni-plus-realtime"
                          }
                      ]
                  },
                  "usage": {
                      "count": 0
                  },
                  "request_id": "yourRequestId"
              }
              ```
            </Tab>
          </Tabs>
        </Tab>

        <Tab title="删除">
          <Tabs>
            <Tab title="Qwen-Omni">
              ```json
              {
                  "usage": {
                      "count": 0
                  },
                  "request_id": "yourRequestId"
              }
              ```
            </Tab>
          </Tabs>
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 错误信息 <span id="72adf7921b3zg" />

如遇报错问题，请参见[错误码](/zh/model-studio/error-code)进行排查。

## 在模型调用中使用音色

- [Qwen-Omni、Qwen-Omni-Realtime 复刻流程与完整示例](/zh/model-studio/qwen-omni-voice-cloning-user-guide#bb60d81324wsu)。
- [Qwen-LiveTranslate-Realtime 音色配置](/zh/model-studio/livetranslate-realtime-voice-cloning-api)。
