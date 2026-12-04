> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# MiniMax 音色复刻 HTTP API 参考

> 复刻 MiniMax 音色并生成试听音频。

<meta property="og:title" content="MiniMax 音色复刻 HTTP API 参考" />

本接口创建 MiniMax 复刻音色。

先[获取 API Key](/zh/model-studio/get-api-key)并[配置环境变量](/zh/model-studio/get-api-key#20b17d4430qvt)。示例读取 `DASHSCOPE_API_KEY`。

## 接口地址 <span id="h2-mm-endpoint" />

HTTP 请求地址：`POST https://dashscope.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation`

基础地址（`base_url`）：`https://dashscope.aliyuncs.com/api/v1`。

<Note>
  第三方模型（MiniMax）目前仅支持通过 `dashscope.aliyuncs.com` 域名调用，暂不支持专属域名。
</Note>

## 请求头

| 参数            | 类型     | 是否必选 | 说明                                |
| ------------- | ------ | ---- | --------------------------------- |
| Authorization | string | 是    | `Bearer <your_api_key>`           |
| Content-Type  | string | 是    | `application/json; charset=utf-8` |

## 创建音色 <span id="h2-mm-create" />

<Note>
  音色复刻请求会生成一段试听音频，试听音频按所选模型的同步语音合成单价额外计费。
</Note>

<table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        ### 请求体 <span id="h3-cr-rq" /> <span id="h3-mm-rq" />

        <strong>model</strong> `string`（必选）
        指定合成试听音频使用的语音模型。

        支持的模型：

        - MiniMax/speech-2.8-hd
        - MiniMax/speech-02-hd
        - MiniMax/speech-2.8-turbo
        - MiniMax/speech-02-turbo

        <strong>input</strong> `object`（必选）

        <Accordion title="属性">
          <strong>action</strong> `string`（必选）
          固定为 `voice_clone`。

          <strong>text</strong> `string`（必选）

          复刻声音期望试听的内容。限制 1000 字符以内。

          <Note>
            试听将根据字符数正常收取语音合成费用，收费标准参见[MiniMax模型价格](/zh/model-studio/model-pricing#8296764fe3l4x)。
          </Note>

          - 语气词标签：仅当模型选择 `speech-2.8-hd` 或 `speech-2.8-turbo` 时，支持在文本中插入语气词标签。支持的语气词：`(laughs)`（笑声）、`(chuckle)`（轻笑）、`(coughs)`（咳嗽）、`(clear-throat)`（清嗓子）、`(groans)`（呻吟）、`(breath)`（正常换气）、`(pant)`（喘气）、`(inhale)`（吸气）、`(exhale)`（呼气）、`(gasps)`（倒吸气）、`(sniffs)`（吸鼻子）、`(sighs)`（叹气）、`(snorts)`（喷鼻息）、`(burps)`（打嗝）、`(lip-smacking)`（咂嘴）、`(humming)`（哼唱）、`(hissing)`（嘶嘶声）、`(emm)`（嗯）、`(whistles)`（口哨）、`(sneezes)`（喷嚏）、`(crying)`（抽泣）、`(applause)`（鼓掌）

          <strong>audio\_url</strong> `string`（必选）

          需要复刻的音频文件 URL，音频需符合以下规范：

          - 音频格式需为：mp3、m4a、wav 格式
          - 音频的时长最少应不低于 10 秒，最长应不超过 5 分钟
          - 音频文件大小需不超过 20 MB

          <strong>clone\_prompt</strong> `object`（可选）

          音色复刻示例音频，提供本参数将有助于增强语音合成的音色相似度和稳定性。若使用本参数，需准备一小段示例音频。

          <Accordion title="属性">
            <strong>prompt\_audio</strong> `string`（可选）

            示例音频文件 URL，音频需符合以下规范：

            - 音频格式需为：mp3、m4a、wav 格式
            - 音频时长小于 8 秒
            - 音频文件大小需不超过 20 MB

            <strong>prompt\_text</strong> `string`（可选）

            示例音频的对应文本，需确保和音频内容一致，句末需有标点符号做结尾。
          </Accordion>

          <strong>voice\_id</strong> `string`（必选）

          克隆音色的 voice\_id，正确示例："MiniMax001"。用户进行自定义 voice\_id 时需注意：

          - 自定义的 voice\_id 长度范围\[8,256]
          - 首字符必须为英文字母
          - 允许数字、字母、-、\_
          - 末位字符不可为 -、\_
          - voice\_id 不可与已有 id 重复，否则会报错

          <Note>
            该参数全局唯一，建议使用时间戳等个性化信息命名。
          </Note>

          <strong>language\_boost</strong> `enum<string>`（可选）

          默认值：null。

          是否增强对指定的小语种和方言的识别能力。可设置为 `auto` 让模型自主判断。

          <Accordion title="可用选项">
            `Chinese`, `Chinese,Yue`, `English`, `Arabic`, `Russian`, `Spanish`, `French`, `Portuguese`, `German`, `Turkish`, `Dutch`, `Ukrainian`, `Vietnamese`, `Indonesian`, `Japanese`, `Italian`, `Korean`, `Thai`, `Polish`, `Romanian`, `Greek`, `Czech`, `Finnish`, `Hindi`, `Bulgarian`, `Danish`, `Hebrew`, `Malay`, `Persian`, `Slovak`, `Swedish`, `Croatian`, `Filipino`, `Hungarian`, `Norwegian`, `Slovenian`, `Catalan`, `Nynorsk`, `Tamil`, `Afrikaans`,`auto`
          </Accordion>

          <strong>need\_noise\_reduction</strong> `boolean`（可选）

          默认值：false。

          是否开启降噪。

          <strong>need\_volume\_normalization</strong> `boolean`（可选）

          默认值：false。

          是否开启音量归一化。

          <strong>aigc\_watermark</strong> `boolean`（可选）

          默认值：false。

          是否在合成试听音频的末尾添加音频节奏标识。
        </Accordion>
      </td>

      <td style={{ verticalAlign: "top" }}>
        ### 请求示例

        <Tabs>
          <Tab title="MiniMax/speech-2.8-turbo">
            ```bash expandable
            curl -X POST 'https://dashscope.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation' \
              -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
              -H 'Content-Type: application/json; charset=utf-8' \
              -d '{
                "input": {
                  "action": "voice_clone",
                  "voice_id": "bailian-test-voice-22",
                  "audio_url": "https://dashscope.oss-cn-beijing.aliyuncs.com/samples/audio/cosyvoice/cosyvoice-zeroshot-sample.wav",
                  "text": "今天天气怎么样？"
                },
                "model": "MiniMax/speech-2.8-turbo"
              }'
            ```
          </Tab>
        </Tabs>
      </td>
    </tr>
  </tbody>
</table>

<table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        ### 返回体 <span id="h3-cr-rs" /> <span id="h3-mm-rs" />

        <strong>request\_id</strong> `string`

        本次调用的唯一标识符。

        <strong>output</strong> `object`

        <Accordion title="属性">
          <strong>input\_sensitive</strong> `boolean`

          输入音频是否命中风控。

          <strong>input\_sensitive\_type</strong> `integer`

          输入音频命中风控的类型，取值为以下其一：

          - 0：正常
          - 1：严重违规
          - 2：色情
          - 3：广告
          - 4：违禁
          - 5：谩骂
          - 6：暴恐
          - 7：其他

          <strong>demo\_audio</strong> `string`

          链接形式的试听音频。

          <strong>base\_resp</strong> `object`

          <Accordion title="属性">
            <strong>status\_code</strong> `integer`

            状态码

            - 0: 请求结果正常
            - 1000：未知错误
            - 1001：超时
            - 1002：触发限流
            - 1004：鉴权失败
            - 1013：服务内部错误
            - 2013：输入格式信息不正常
            - 2038：无复刻权限，请检查账号认证状态

            <strong>status\_msg</strong> `string`

            状态详情
          </Accordion>
        </Accordion>

        <strong>usage</strong> `object`

        本次请求的字符用量。

        <Accordion title="属性">
          <strong>characters</strong> `integer`

          输入文本的字符数。
        </Accordion>
      </td>

      <td style={{ verticalAlign: "top" }}>
        ### 响应示例

        <Tabs>
          <Tab title="MiniMax/speech-2.8-turbo">
            ```json expandable
            {
                "output": {
                    "base_resp": {
                        "status_code": 0,
                        "status_msg": "success"
                    },
                    "demo_audio": "https://minimax-algeng-chat-tts.oss-cn-wulanchabu.aliyuncs.com/audio%2Feffect%2F05fdf023562aea84632d2a8c01c2366f_1773059375796_1311.mp3?Expires=1773232175&OSSAccessKeyId=YOUR_ACCESS_KEY_ID&Signature=YOUR_SIGNATURE",
                    "input_sensitive": false,
                    "input_sensitive_type": 0
                },
                "usage": {
                    "characters": 18
                },
                "request_id": "b1160386-ebf1-913f-9275-ef176c5e1c91"
            }
            ```
          </Tab>
        </Tabs>
      </td>
    </tr>
  </tbody>
</table>

## 使用与管理音色

将创建请求中的 `voice_id` 用于[语音合成](/zh/model-studio/minimax-synchronous-speech-synthesis-api)。查询可用音色 ID、删除音色请参见[声音管理](/zh/model-studio/sound-management)。

## 错误信息

参见[错误码](/zh/model-studio/error-code)。
