> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 音频打标 HTTP API

> 提交录音文件，异步获取按时间标注的语音、音效和背景声，以及整段录音的场景描述。

<Note>
  将 `{WorkspaceId}` 替换为[业务空间 ID](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)，并将环境变量 `DASHSCOPE_API_KEY` 设为该地域的 [API Key](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)。 各模型支持地域请参见[音频打标](/zh/model-studio/audio-tagging#支持的模型)。
</Note>

## 提交任务 <span id="submit-task" />

提交一个音频或视频文件，创建异步任务，进行音频标注或音轨分离。

<div className="rkb-api">
  <Tabs>
    <Tab title="华北2（北京）">
      <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">POST</span>`https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/asr/transcription`</div>
    </Tab>
  </Tabs>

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
              <div className="rkb-api-field-head"><code>captioner\_enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              是否启用音频标注。默认为 `true`。设为 `false` 时关闭音频标注。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio\_separation\_enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              是否开启音轨分离。默认为 `false`。设为 `true` 时，可将说话人或歌唱人声与背景音分离。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio\_separation\_max\_spk</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

              启用音轨分离时允许的最大说话人数。可按预计说话人数设置或适当调高，例如 `3`。检测到的人数超过此值时，服务跳过分离；开启音频标注时仍返回标注结果。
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
          curl --request POST "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/asr/transcription" \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
            --header "Content-Type: application/json" \
            --header "X-DashScope-Async: enable" \
            --data '{
              "model": "qwen-audio-3.1-captioner",
              "input": {
                "file_url": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"
              },
              "parameters": {"channel_id": [0], "captioner_enabled": true}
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
          curl --request POST "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/asr/transcription" \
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
                "captioner_enabled": true,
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

根据任务 ID 查询处理状态。任务成功后，响应中包含结果文件的下载地址。

<div className="rkb-api">
  <Tabs>
    <Tab title="华北2（北京）">
      <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">GET</span>`https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/{task_id}`</div>
    </Tab>
  </Tabs>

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

              文件处理状态。`SUCCEEDED` 表示该文件已处理成功。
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
      curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/${TASK_ID}" \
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

将 `TRANSCRIPTION_URL` 设为任务成功后返回的 `output.transcription_url`。以下以启用音频标注的结果为例，将结果保存为 `annotation.json`，其中包含原始音频属性、各声道的标注及 Token 用量。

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

        启用音频标注时，解析结果文件中的 `transcripts[].text` 后，可读取以下字段。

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
