> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 版本管理

> 上传、查询和下载 Skill 版本。

<meta property="og:title" content="版本管理" />

版本管理接口用于为自定义 Skill 上传新版本，查询版本列表和详情，以及获取版本 ZIP 包的下载地址。

| 接口                                                      | 方法                                                         | 说明              |
| ------------------------------------------------------- | ---------------------------------------------------------- | --------------- |
| [创建版本](/zh/model-studio/skill-api/version/create)       | POST `/api/v1/skills/{skill_id}/versions`                  | 上传新版本 ZIP 包     |
| [列出版本](/zh/model-studio/skill-api/version/list)         | GET `/api/v1/skills/{skill_id}/versions`                   | 分页查询版本          |
| [获取版本详情](/zh/model-studio/skill-api/version/get)        | GET `/api/v1/skills/{skill_id}/versions/{version}`         | 查询指定版本          |
| [下载版本 ZIP](/zh/model-studio/skill-api/version/download) | GET `/api/v1/skills/{skill_id}/versions/{version}/content` | 获取 ZIP 包的临时下载地址 |

版本号格式为 `major.minor`，由服务端递增，不能指定。旧版本保留。挂载到智能体时必须指定具体版本，后续上传新版本不影响已挂载的智能体。
