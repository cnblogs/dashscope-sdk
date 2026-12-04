> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio 与 CosyVoice 音色复刻 HTTP API 参考

> 创建、查询、更新和删除 Qwen-Audio 与 CosyVoice 复刻音色。

<meta property="og:title" content="Qwen-Audio 与 CosyVoice 音色复刻 HTTP API 参考" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   font-size: 14px;   line-height: 1.75;   color: inherit; } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start;   scrollbar-gutter: stable;   overscroll-behavior: contain; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } .rkb-api .rkb-api-examples pre \{ max-height: none; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } .rkb-api .rkb-api-examples \[data-component-part="code-block-root"] \{   height: auto !important;   max-height: none !important; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);     max-height: calc(100vh - var(--rkb-api-top) - 24px);     max-height: calc(100dvh - var(--rkb-api-top) - 24px);     overflow: auto;   } } @media (max-height: 500px) \{   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } } @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } }</style>

<style>.rkb-api .rkb-api-children \{ margin-left: 0; padding-left: 0; border-left: 0; } @container rkb-api (max-width: 719px) \{   .rkb-api details > div \{ margin-left: 8px; margin-right: 8px; }   .rkb-api details > summary \{ padding-left: 8px; padding-right: 8px; } }</style>

本文适用于 Qwen-Audio-TTS、Qwen-Audio-Realtime、CosyVoice。

先[获取 API Key](/zh/model-studio/get-api-key)并[配置环境变量](/zh/model-studio/get-api-key#20b17d4430qvt)。请求示例读取 `DASHSCOPE_API_KEY`。使用不同 API 管理同一音色时，请使用同一账号。

SDK 定义另见 [Java SDK](/zh/model-studio/voice-clone-java-sdk) 和 [Python SDK](/zh/model-studio/voice-clone-python-sdk)。

## 接口地址 <span id="h2-url" />

<span id="h3-url-enrollment" />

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

## 请求头 <span id="h2-headers" />

<div className="rkb-api">
  <div className="rkb-api-fields">
    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">是否必选: 是</span></div>

      鉴权令牌，格式为`Bearer <your_api_key>`，使用时，将"`<your_api_key>`"替换为实际的API Key。
    </div>

    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">是否必选: 是</span></div>

      固定为 `application/json`。
    </div>
  </div>
</div>

## 音频要求与费用

参考音频要求见[声音复刻用户指南](/zh/model-studio/voice-cloning-user-guide#vc02_audio_h2)。Qwen-Audio-Realtime 的复刻流程见[实时语音对话音色复刻](/zh/model-studio/voice-cloning-user-guide#qar_vc_h3)。Qwen-Audio-Realtime 创建音色免费，模型调用按目标模型计费，详情见[计费说明](/zh/model-studio/voice-cloning-user-guide#vc07_billing_h3)，数量限制见[配额说明](/zh/model-studio/voice-cloning-user-guide#vc07_quota_h2)。

## 请求体 <span id="h2-create" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-create-enrollment" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="1eaa57d82did9" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="create-voice" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-cr-rq" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h2-list" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="401d33226330i" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-ls-rq" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h2-query" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-qr-rq" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h2-update" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-up-rq" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h2-delete" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="c2e73bd5335sz" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="delete-voice" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-dl-rq" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} />

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        固定为 `voice-enrollment`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">（必选）</span></div>

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>action</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

              操作类型：

              - `create_voice`：创建音色。
              - `list_voice`：查询音色列表。
              - `query_voice`：查询音色详情。
              - `update_voice`：更新音色。
              - `delete_voice`：删除音色。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>target\_model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（创建时必选）</span></div>

              后续使用音色的目标模型。必须与后续调用时使用的模型一致，否则调用失败。

              目标模型可选择支持声音复刻的 Qwen-Audio-TTS、Qwen-Audio-Realtime 或 CosyVoice 型号，具体模型与地域见[支持模型](/zh/model-studio/voice-cloning-user-guide#vc01_scope_h2)。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（创建或更新时，未传 `url` 则必选）</span></div>

              创建时提供参考音频，更新时提供新的参考音频。支持公网可访问的 URL 或 Base64 Data URI，例如 `data:audio/wav;base64,...`。

              <Note>
                兼容旧参数 `url`；使用 `url` 时可不传 `audio`。`url` 将逐步废弃，建议改用 `audio`。
              </Note>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>prefix</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（创建时必选，查询列表时可选）</span></div>

              创建时：音色名称前缀，仅允许数字和英文字母，不超过10个字符。生成的音色名格式：`{target_model}-{prefix}-{唯一标识}`。

              查询列表时：按前缀筛选音色。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>language\_hints</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-optional">（创建时可选）</span></div>

              辅助模型识别样本音频的语种，从而更准确地提取音色特征，提升复刻效果。若设置的语种与实际音频语种不符（例如为中文音频设置 `en`），系统将忽略该设置并自动检测语种。

              此参数为数组，长度必须为 1。

              <Note>
                适用于 qwen-audio-3.1-tts-plus、qwen-audio-3.1-tts-flash、qwen-audio-3.0-tts-plus、qwen-audio-3.0-tts-flash、qwen-audio-3.1-realtime-plus、qwen-audio-3.1-realtime-flash、qwen-audio-3.0-realtime-plus、qwen-audio-3.0-realtime-flash、cosyvoice-v3.5-plus、cosyvoice-v3.5-flash、cosyvoice-v3-plus、cosyvoice-v3-flash。
              </Note>

              <div className="rkb-api-children">
                <Accordion title="点击查看各模型支持的语言">
                  - qwen-audio-3.1-tts-plus、qwen-audio-3.1-tts-flash、qwen-audio-3.0-tts-plus、qwen-audio-3.0-tts-flash、qwen-audio-3.1-realtime-plus、qwen-audio-3.1-realtime-flash、qwen-audio-3.0-realtime-plus、qwen-audio-3.0-realtime-flash：

                    - zh：中文
                    - en：英语
                    - fr：法语
                    - de：德语
                    - ja：日语
                    - ko：韩语
                    - ru：俄语
                    - pt：葡萄牙语
                    - th：泰语
                    - id：印尼语
                    - vi：越南语
                    - it：意大利语
                    - es：西班牙语
                    - ms：马来西亚语
                    - fil：菲律宾语
                    - ar：阿拉伯语
                  - cosyvoice-v3-plus：

                    - zh：中文
                    - en：英文
                    - fr：法语
                    - de：德语
                    - ja：日语
                    - ko：韩语
                    - ru：俄语
                  - cosyvoice-v3.5-plus、cosyvoice-v3.5-flash、cosyvoice-v3-flash：

                    - zh：中文
                    - en：英文
                    - fr：法语
                    - de：德语
                    - ja：日语
                    - ko：韩语
                    - ru：俄语
                    - pt：葡萄牙语
                    - th：泰语
                    - id：印尼语
                    - vi：越南语
                </Accordion>
              </div>

              默认值：\["zh"]。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>max\_prompt\_audio\_length</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">（创建时可选）</span></div>

              音频预处理后用于声音复刻的参考音频最大时长（秒）。取值范围：\[3.0, 30.0]。

              默认值：10.0。

              <Note>
                适用于 qwen-audio-3.1-tts-plus、qwen-audio-3.1-tts-flash、qwen-audio-3.0-tts-plus、qwen-audio-3.0-tts-flash、qwen-audio-3.1-realtime-plus、qwen-audio-3.1-realtime-flash、qwen-audio-3.0-realtime-plus、qwen-audio-3.0-realtime-flash、cosyvoice-v3.5-plus、cosyvoice-v3.5-flash、cosyvoice-v3-flash。
              </Note>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_preprocess</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">（创建时可选）</span></div>

              是否开启音频预处理（降噪、音频增强、音量规整）。有背景噪音时建议开启；安静环境建议关闭以最大程度还原音色。

              默认值：false。

              <Note>
                适用于 qwen-audio-3.1-tts-plus、qwen-audio-3.1-tts-flash、qwen-audio-3.0-tts-plus、qwen-audio-3.0-tts-flash、qwen-audio-3.1-realtime-plus、qwen-audio-3.1-realtime-flash、qwen-audio-3.0-realtime-plus、qwen-audio-3.0-realtime-flash、cosyvoice-v3.5-plus、cosyvoice-v3.5-flash、cosyvoice-v3-flash。
              </Note>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_volume\_normalization</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（创建时可选）</span></div>

              是否对用于声音复刻的样本音频进行音量归一化。取值：

              - `"true"`：开启音量归一化。
              - `"false"`：关闭音量归一化。

              开启后，使用所创建音色合成的音频，其音量可能与关闭该参数时创建的音色不同。

              默认值：`"false"`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>page\_index</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（查询列表时可选）</span></div>

              页码索引。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（查询列表时可选）</span></div>

              每页包含数据条数。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（查询详情、更新或删除时必选）</span></div>

              要查询、更新或删除的音色 ID。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ### 请求示例

      <Tabs>
        <Tab title="创建">
          示例使用 `qwen-audio-3.1-tts-plus`，请将 `input` 中的 `target_model` 替换为实际目标模型 ID。

          以下为华北2（北京）地域的配置，调用时请将"\{WorkspaceId}"替换为真实的业务空间ID，各地域的配置不同。

          ```bash expandable
          curl -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
              "model": "voice-enrollment",
              "input": {
                  "action": "create_voice",
                  "target_model": "qwen-audio-3.1-tts-plus",
                  "prefix": "myvoice",
                  "audio": "https://your-audio-url.wav",
                  "language_hints": ["zh"],
                  "enable_volume_normalization": "false"
              }
          }'
          ```

          使用本地 WAV 音频时，可通过以下代码生成 Base64 Data URI，并将 `audio` 的值填入创建或更新请求的 `input` 对象中的 `audio` 字段。将 `sample.wav` 替换为本地音频路径。

          ```python
          import base64
          from pathlib import Path

          audio = "data:audio/wav;base64," + base64.b64encode(
              Path("sample.wav").read_bytes()
          ).decode("ascii")
          ```
        </Tab>

        <Tab title="查询列表">
          以下为华北2（北京）地域的配置，调用时请将"\{WorkspaceId}"替换为真实的业务空间ID，各地域的配置不同。

          ```bash expandable
          curl -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
              "model": "voice-enrollment",
              "input": {
                  "action": "list_voice",
                  "prefix": "myvoice",
                  "page_size": 10,
                  "page_index": 0
              }
          }'
          ```
        </Tab>

        <Tab title="查询详情">
          以下为华北2（北京）地域的配置，调用时请将"\{WorkspaceId}"替换为真实的业务空间ID，各地域的配置不同。

          ```bash expandable
          curl -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
              "model": "voice-enrollment",
              "input": {
                  "action": "query_voice",
                  "voice_id": "yourVoiceId"
              }
          }'
          ```
        </Tab>

        <Tab title="更新">
          以下为华北2（北京）地域的配置，调用时请将"\{WorkspaceId}"替换为真实的业务空间ID，各地域的配置不同。

          ```bash expandable
          curl -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
              "model": "voice-enrollment",
              "input": {
                  "action": "update_voice",
                  "voice_id": "yourVoiceId",
                  "audio": "https://new-audio-url.wav"
              }
          }'
          ```
        </Tab>

        <Tab title="删除">
          以下为华北2（北京）地域的配置，调用时请将"\{WorkspaceId}"替换为真实的业务空间ID，各地域的配置不同。

          ```bash expandable
          curl -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/customization \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
              "model": "voice-enrollment",
              "input": {
                  "action": "delete_voice",
                  "voice_id": "yourVoiceId"
              }
          }'
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 返回体 <span id="h3-cr-rs" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-ls-rs" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-qr-rs" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-up-rs" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} /> <span id="h3-dl-rs" style={{ scrollMarginTop: "calc(var(--topbar-height, 112px) + 40px)" }} />

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

        本次调用的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

        创建、查询列表或查询详情时返回相应字段；更新或删除时返回空对象。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-meta">（创建时返回）</span></div>

              音色 ID。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice\_list</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-meta">（查询列表时返回）</span></div>

              查询到的音色列表。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>voice\_id</code><span className="rkb-api-type">string</span></div>

                    音色 ID。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>target\_model</code><span className="rkb-api-type">string</span></div>

                    驱动音色的目标模型（语音合成或实时语音对话）。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>gmt\_create</code><span className="rkb-api-type">string</span></div>

                    创建时间。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>gmt\_modified</code><span className="rkb-api-type">string</span></div>

                    修改时间。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

                    音色状态，取值参见"音色状态说明"。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>resource\_link</code><span className="rkb-api-type">string</span><span className="rkb-api-meta">（查询详情时返回）</span></div>

              音频文件的URL地址。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>gmt\_create</code><span className="rkb-api-type">string</span><span className="rkb-api-meta">（查询详情时返回）</span></div>

              创建时间。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>gmt\_modified</code><span className="rkb-api-type">string</span><span className="rkb-api-meta">（查询详情时返回）</span></div>

              修改时间。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span><span className="rkb-api-meta">（查询详情时返回）</span></div>

              音色状态，取值参见"音色状态说明"。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>target\_model</code><span className="rkb-api-type">string</span><span className="rkb-api-meta">（查询详情时返回）</span></div>

              驱动音色的目标模型（语音合成或实时语音对话）。
            </div>
          </Accordion>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

        本次请求用量信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>count</code><span className="rkb-api-type">integer</span></div>

              固定为 1。创建音色时，表示创建的音色数量。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ### 响应示例

      <Tabs>
        <Tab title="创建">
          ```json
          {
              "output": {
                  "voice_id": "qwen-audio-3.1-tts-plus-myvoice-xxxxxx"
              },
              "usage": {
                  "count": 1
              },
              "request_id": "xxxx-xxxx-xxxx"
          }
          ```
        </Tab>

        <Tab title="查询列表">
          ```json expandable
          {
              "output": {
                  "voice_list": [
                      {
                          "voice_id": "qwen-audio-3.0-tts-flash-myvoice-xxxxxx",
                          "target_model": "qwen-audio-3.0-tts-flash",
                          "gmt_create": "2024-12-11 13:38:02",
                          "gmt_modified": "2024-12-11 13:38:02",
                          "status": "OK"
                      }
                  ]
              },
              "usage": {
                  "count": 1
              },
              "request_id": "xxxx-xxxx-xxxx"
          }
          ```
        </Tab>

        <Tab title="查询详情">
          ```json expandable
          {
              "output": {
                  "gmt_create": "2024-12-11 13:38:02",
                  "resource_link": "https://yourAudioFileUrl",
                  "target_model": "qwen-audio-3.1-tts-plus",
                  "gmt_modified": "2024-12-11 13:38:02",
                  "status": "OK"
              },
              "usage": {
                  "count": 1
              },
              "request_id": "xxxx-xxxx-xxxx"
          }
          ```
        </Tab>

        <Tab title="更新">
          ```json
          {
              "output": {},
              "usage": {
                  "count": 1
              },
              "request_id": "xxxx-xxxx-xxxx"
          }
          ```
        </Tab>

        <Tab title="删除">
          ```json
          {
              "output": {},
              "usage": {
                  "count": 1
              },
              "request_id": "xxxx-xxxx-xxxx"
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 音色状态说明 <span id="h2-status" />

音色创建后会经过审核流程。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "25%" }} />

    <col style={{ width: "75%" }} />
  </colgroup>

  <thead>
    <tr>
      <th style={{ verticalAlign: "top" }}><strong>状态</strong></th>
      <th style={{ verticalAlign: "top" }}><strong>说明</strong></th>
    </tr>
  </thead>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        DEPLOYING
      </td>

      <td style={{ verticalAlign: "top" }}>
        审核中/处理中。
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        OK
      </td>

      <td style={{ verticalAlign: "top" }}>
        审核通过，可正常使用。
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        UNDEPLOYED
      </td>

      <td style={{ verticalAlign: "top" }}>
        审核未通过，不可使用。
      </td>
    </tr>
  </tbody>
</table>

## 错误信息 <span id="72adf7921b3zg" />

如遇报错问题，请参见[错误码](/zh/model-studio/error-code)进行排查。

<span id="h2-mm-endpoint" />

<span id="h2-mm-create" />

<span id="h3-mm-rq" />

<span id="h3-mm-rs" />

旧版 MiniMax 复刻接口说明已移至 [MiniMax HTTP API](/zh/model-studio/mini-clone-api)。
