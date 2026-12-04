> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 音频打标 HTTP API

> 提交录音文件，异步获取按时间标注的语音、音效和背景声，以及整段录音的场景描述。

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

<style>.rkb-api-layout .rkb-api-group > :is(p, \[data-as="p"]), .rkb-api-layout .rkb-api-examples :is(p, \[data-as="p"]) \{ font-size: var(--rkb-api-body-size); line-height: var(--rkb-api-body-line-height); }</style>

<Note>
  示例使用华北2（北京）地域。将 `WORKSPACE_ID` 设为[业务空间 ID](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)，将 `DASHSCOPE_API_KEY` 设为该地域的 [API Key](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)。
</Note>

## 提交任务 <span id="submit-task" />

提交一个音频或视频文件，创建异步标注任务。

<div className="rkb-api">
  <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">POST</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/asr/transcription</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ### 请求头

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `Bearer $DASHSCOPE_API_KEY`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `application/json`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>X-DashScope-Async</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          固定为 `enable`，以异步方式处理文件。
        </div>
      </div>

      <div className="rkb-api-group">
        ### 请求体

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          音频标注模型 ID，例如 `qwen-audio-3.1-captioner`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>file\_url</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              单个音频或视频文件的 HTTP(S) 下载地址。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>channel\_id</code><span className="rkb-api-type">array\[integer]</span><span className="rkb-api-optional">可选</span></div>

              要处理的输入声道编号，从 0 开始。多声道录音可传入多个编号。

              <Note>
                音轨分离仅支持单声道输入，声道编号为 `0`。
              </Note>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio\_separation\_enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              是否开启音轨分离。默认为 `false`，仅返回标注。设为 `true` 时，可将说话人或歌唱人声与背景音分离。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio\_separation\_max\_spk</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

              启用音轨分离时允许的最大说话人数。可按预计说话人数设置或适当调高，例如 `3`。检测到的人数超过此值时，服务跳过分离，仍返回标注结果。
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-group">
        ### 返回参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

              服务端生成的任务 ID。保存此值，用于查询任务。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>task\_status</code><span className="rkb-api-type">string</span></div>

              任务状态。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的 ID，用于排查错误。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="普通打标">
          **提交请求**

          ```bash
          curl --request POST "https://${WORKSPACE_ID}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/asr/transcription" \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
            --header "Content-Type: application/json" \
            --header "X-DashScope-Async: enable" \
            --data '{
              "model": "qwen-audio-3.1-captioner",
              "input": {
                "file_url": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"
              },
              "parameters": {"channel_id": [0]}
            }'
          ```

          **提交响应（节选）**

          ```json
          {
            "output": {
              "task_id": "12345678-abcd-4abc-8123-123456789abc",
              "task_status": "PENDING"
            },
            "request_id": "01234567-abcd-4abc-8234-123456789abc"
          }
          ```
        </Tab>

        <Tab title="音轨分离">
          **提交请求**

          ```bash
          curl --request POST "https://${WORKSPACE_ID}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/asr/transcription" \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
            --header "Content-Type: application/json" \
            --header "X-DashScope-Async: enable" \
            --data '{
              "model": "qwen-audio-3.1-captioner",
              "input": {
                "file_url": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"
              },
              "parameters": {
                "channel_id": [0],
                "audio_separation_enabled": true,
                "audio_separation_max_spk": 3
              }
            }'
          ```

          **提交响应（节选）**

          ```json
          {
            "output": {
              "task_id": "12345678-abcd-4abc-8123-123456789abc",
              "task_status": "PENDING"
            },
            "request_id": "01234567-abcd-4abc-8234-123456789abc"
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 查询任务 <span id="query-task" />

根据任务 ID 查询处理状态。任务成功后，响应中包含标注结果的下载地址。

<div className="rkb-api">
  <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">GET</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/\{task\_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ### 路径参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          提交时返回的任务 ID。
        </div>
      </div>

      <div className="rkb-api-group">
        ### 返回参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的 ID，用于排查错误。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

              服务端生成的任务 ID。保存此值，用于查询任务。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>task\_status</code><span className="rkb-api-type">string</span></div>

              任务状态：

              - `PENDING`：排队中，稍后再查询。
              - `RUNNING`：处理中，稍后再查询。
              - `SUCCEEDED`：任务成功，检查文件状态并下载结果。
              - `FAILED`：任务失败。
              - `CANCELED`：任务已取消。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>submit\_time</code><span className="rkb-api-type">string</span></div>

              提交任务的时间。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>scheduled\_time</code><span className="rkb-api-type">string</span></div>

              任务开始调度的时间。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">string</span></div>

              任务结束的时间。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>file\_url</code><span className="rkb-api-type">string</span></div>

              提交的文件地址。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>subtask\_status</code><span className="rkb-api-type">string</span></div>

              文件处理状态。`SUCCEEDED` 表示该文件已生成标注结果。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>transcription\_url</code><span className="rkb-api-type">string</span></div>

              成功后返回的结果文件下载地址，有效期为 24 小时。使用完整 URL 下载，包括查询字符串。
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      **查询任务状态**

      ```bash
      curl "https://${WORKSPACE_ID}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/${TASK_ID}" \
        --header "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      **任务成功时的响应**

      ```json expandable
      {
        "request_id": "01234567-abcd-4abc-8234-123456789abc",
        "output": {
          "task_id": "12345678-abcd-4abc-8123-123456789abc",
          "task_status": "SUCCEEDED",
          "submit_time": "2026-11-23 11:00:00.000",
          "scheduled_time": "2026-11-23 11:00:01.000",
          "end_time": "2026-11-23 11:00:08.000",
          "file_url": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav",
          "subtask_status": "SUCCEEDED",
          "transcription_url": "https://example.com/result.json?signature=..."
        }
      }
      ```
    </div>
  </div>
</div>

## 下载并解析结果 <span id="download-result" />

将 `TRANSCRIPTION_URL` 设为任务成功后返回的 `output.transcription_url`。以下命令将标注结果保存为 `annotation.json`，其中包含原始音频属性、各声道的标注及 Token 用量。

```bash
curl --fail "$TRANSCRIPTION_URL" -o annotation.json
```

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ### 结果文件

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_url</code><span className="rkb-api-type">string</span></div>

          输入文件的地址。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>properties</code><span className="rkb-api-type">object</span></div>

          输入音频的属性。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio\_format</code><span className="rkb-api-type">string</span></div>

              音频编码格式，例如 `pcm_s16le`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>channels</code><span className="rkb-api-type">array\[integer]</span></div>

              声道编号列表。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>original\_sampling\_rate</code><span className="rkb-api-type">integer</span></div>

              原始音频采样率，单位为 Hz。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>original\_duration\_in\_milliseconds</code><span className="rkb-api-type">integer</span></div>

              原始音频时长，单位为毫秒。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>transcripts</code><span className="rkb-api-type">array\[object]</span></div>

          每个元素对应一个声道。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>channel\_id</code><span className="rkb-api-type">integer</span></div>

              声道编号。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content\_duration\_in\_milliseconds</code><span className="rkb-api-type">integer</span></div>

              该声道的标注时长，单位为毫秒。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

              包含该声道标注结果的 JSON 字符串。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>sentences</code><span className="rkb-api-type">array\[object]</span></div>

              该声道的分段标注。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>begin\_time</code><span className="rkb-api-type">integer</span></div>

                  片段起始位置，单位为毫秒。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">integer</span></div>

                  片段结束位置，单位为毫秒。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                  该片段的标注文本。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>speaker\_id</code><span className="rkb-api-type">integer</span></div>

                  说话人编号（如返回）。
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>audio\_files</code><span className="rkb-api-type">array\[string]</span></div>

          输出音频文件的下载地址列表。

          <Note>
            仅在开启音轨分离（`audio_separation_enabled` 为 `true`）时返回。
          </Note>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

          本次任务的 Token 用量。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_tokens</code><span className="rkb-api-type">integer</span></div>

              输入 Token 数。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_tokens</code><span className="rkb-api-type">integer</span></div>

              输出 Token 数。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>total\_tokens</code><span className="rkb-api-type">integer</span></div>

              输入和输出 Token 总数。
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-group">
        ### 标注内容

        解析结果文件中的 `transcripts[].text` 后，可读取以下字段。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sound\_segments</code><span className="rkb-api-type">array\[object]</span></div>

          音效和声音事件。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>start\_time</code><span className="rkb-api-type">string</span></div>

              相对于当前音频片段起点的开始时间，格式为 `MM:SS.cc`（分:秒.百分秒）。跨段时可以为负值。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">string</span></div>

              相对于当前片段起点的结束时间，格式为 `MM:SS.cc`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>tag</code><span className="rkb-api-type">array\[string]</span></div>

              声音事件标签。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

              声音描述，无描述时为空字符串。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>speech\_segments</code><span className="rkb-api-type">array\[object]</span></div>

          人声片段。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>start</code><span className="rkb-api-type">string</span></div>

              相对于当前音频片段起点的开始时间，格式为 `MM:SS.cc`（分:秒.百分秒）。跨段时可以为负值。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>end</code><span className="rkb-api-type">string</span></div>

              相对于当前片段起点的结束时间，格式为 `MM:SS.cc`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">array\[string]</span></div>

              语种及口音标签，无人声时为空列表。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

              转写文本，可包含说话人、语气和句内声音事件的标注。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>para</code><span className="rkb-api-type">object</span></div>

              片段的表达方式和说话人信息。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>speech\_mode</code><span className="rkb-api-type">string</span></div>

                  表达方式。取值：

                  - `唱歌`
                  - `说唱`
                  - `朗诵`
                  - `播报`
                  - `解说`
                  - `讲解`
                  - `演讲`
                  - `讲故事`
                  - `访谈`
                  - `闲聊`
                  - `独白`
                  - `无人声`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>speed</code><span className="rkb-api-type">string</span></div>

                  语速。无人声时为空字符串。其他取值：

                  - `极慢`
                  - `偏慢`
                  - `中速`
                  - `偏快`
                  - `极快`
                  - `短促`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>volume</code><span className="rkb-api-type">string</span></div>

                  音量。无人声时为空字符串。其他取值：

                  - `轻声`
                  - `中等`
                  - `偏大`
                  - `高亢`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>intonation</code><span className="rkb-api-type">string</span></div>

                  描述语调、重音、情绪及其变化。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>speaker</code><span className="rkb-api-type">array\[string]</span></div>

                  片段中的说话人角色。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>speaker\_index</code><span className="rkb-api-type">array\[string]</span></div>

                  片段中的说话人编号，用于关联整段录音的说话人信息。
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>background\_segments</code><span className="rkb-api-type">array\[object]</span></div>

          背景音乐、持续的环境声或安静时段。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>start\_time</code><span className="rkb-api-type">string</span></div>

              相对于当前音频片段起点的开始时间，格式为 `MM:SS.cc`（分:秒.百分秒）。跨段时可以为负值。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">string</span></div>

              相对于当前片段起点的结束时间，格式为 `MM:SS.cc`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">array\[string]</span></div>

              背景声描述。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>speech\_globals</code><span className="rkb-api-type">object</span></div>

          整段录音的说话人信息。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>speakers</code><span className="rkb-api-type">array\[object]</span></div>

              按说话人汇总的描述。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>speaker\_index</code><span className="rkb-api-type">string</span></div>

                  说话人编号，例如 `SPK_0`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

                  说话人的角色描述。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>gender</code><span className="rkb-api-type">string</span></div>

                  对声音性别特征的描述。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>age</code><span className="rkb-api-type">string</span></div>

                  听感上的年龄段。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

                  可识别时返回的姓名。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

                  对说话人的综合描述。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">object</span></div>

                  声音特征。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>nature</code><span className="rkb-api-type">array\[string]</span></div>

                      声音气质标签。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>texture</code><span className="rkb-api-type">array\[string]</span></div>

                      音色质感标签。
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>global</code><span className="rkb-api-type">object</span></div>

          整段录音的场景与情绪描述。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>scene</code><span className="rkb-api-type">object</span></div>

              整体场景。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

                  场景描述。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">array\[string]</span></div>

                  内容形式。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>topic</code><span className="rkb-api-type">array\[string]</span></div>

                  内容主题。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>style</code><span className="rkb-api-type">array\[string]</span></div>

                  风格标签。
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>emotion</code><span className="rkb-api-type">object</span></div>

              情绪及变化。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>overall</code><span className="rkb-api-type">array\[string]</span></div>

                  整体情绪标签。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>flow</code><span className="rkb-api-type">array\[array\[string]]</span></div>

                  情绪变化阶段。每项依次包含阶段标题和变化描述。
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-group">
        ### 音轨分离结果

        开启音轨分离后，解析 `transcripts[0].text` 可读取以下字段。分离成功时，语音、音效和背景声片段中的 `stem` 表示该片段在输出 WAV 文件中的声道编号，从 0 开始。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>noise\_stem</code><span className="rkb-api-type">integer</span></div>

          背景音轨的声道编号，从 0 开始。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>assignment</code><span className="rkb-api-type">object</span></div>

          说话人 ID 与音轨的映射。例如，`assignment.SPK_0.stem` 为 `0` 表示该说话人对应 WAV 的第一个声道。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>separated</code><span className="rkb-api-type">boolean</span></div>

          是否已分离音轨。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>stems\_wav</code><span className="rkb-api-type">string</span></div>

          分离后的多声道 WAV 文件的临时签名 URL。`separated` 为 `true` 时，从此地址下载并转存文件。所有音轨保存在同一个文件中，每个声道对应一条音轨。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>n\_stems</code><span className="rkb-api-type">integer</span></div>

          WAV 文件中的音轨总数，包含背景音轨。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>n\_speakers</code><span className="rkb-api-type">integer</span></div>

          检测到的说话人数。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>reason</code><span className="rkb-api-type">string</span></div>

          未执行分离的原因，例如检测到的说话人数超过设置的上限。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="普通打标">
          **解析后的标注结果（节选）**

          ```json expandable
          {
            "sound_segments": [
              {
                "start_time": "00:00.00",
                "end_time": "00:06.08",
                "tag": [
                  "合成语音"
                ],
                "description": "吐字清晰，全程音量稳定。"
              }
            ],
            "speech_segments": [
              {
                "start": "00:00.00",
                "end": "00:06.08",
                "language": [
                  "中文-普通话"
                ],
                "text": "[说话人:职场女职员]请把七元项目的报告发给罗科，下周我们要上线玄书系统。",
                "para": {
                  "speech_mode": "播报",
                  "speed": "中速",
                  "volume": "中等",
                  "intonation": "语气正式平稳",
                  "speaker": [
                    "职场女职员"
                  ],
                  "speaker_index": [
                    "SPK_0"
                  ]
                }
              }
            ],
            "background_segments": [
              {
                "start_time": "00:00.00",
                "end_time": "00:06.08",
                "description": [
                  "背景环境安静"
                ]
              }
            ],
            "speech_globals": {
              "speakers": [
                {
                  "speaker_index": "SPK_0",
                  "role": "职场女职员",
                  "description": "声音清亮，语速平稳。",
                  "voice": {
                    "nature": [
                      "干练",
                      "正式"
                    ],
                    "texture": [
                      "清亮"
                    ]
                  }
                }
              ]
            },
            "global": {
              "scene": {
                "description": "说话人正在交代工作安排。",
                "format": [
                  "工作指令传达"
                ],
                "topic": [
                  "项目工作安排",
                  "系统上线筹备"
                ],
                "style": [
                  "正式商务"
                ]
              },
              "emotion": {
                "overall": [
                  "中性正式"
                ],
                "flow": [
                  [
                    "指令传达",
                    "语调平稳。"
                  ]
                ]
              }
            }
          }
          ```

          **读取语音和背景声片段**

          ```python expandable
          import json

          with open("annotation.json", encoding="utf-8") as f:
              result = json.load(f)

          for channel in result["transcripts"]:
              annotation = json.loads(channel["text"])
              for segment in annotation["speech_segments"]:
                  print(channel["channel_id"], segment["start"], segment["end"], segment["text"])
              for segment in annotation["background_segments"]:
                  print(segment["start_time"], segment["end_time"], segment["description"])
          ```
        </Tab>

        <Tab title="音轨分离">
          以下是同一段双人录音的标注结果节选。

          **分离成功**：声道 0 和 1 分别对应两位说话人，声道 2 对应背景音。

          ```json
          {
            "noise_stem": 2,
            "assignment": {
              "SPK_1": {"stem": 1},
              "SPK_0": {"stem": 0}
            },
            "separated": true,
            "stems_wav": "https://example.com/tracks.wav?signature=...",
            "n_stems": 3,
            "n_speakers": 2
          }
          ```

          **跳过分离**：人数上限设为 1，录音中检测到 2 位说话人。

          ```json
          {
            "reason": "speaker 数 2 > 1, 默认不分离",
            "n_speakers": 2,
            "separated": false
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>
