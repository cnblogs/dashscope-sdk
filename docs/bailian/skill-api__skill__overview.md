> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Skill 管理

> 创建、查询和删除 Skill。

<meta property="og:title" content="Skill 管理" />

Skill 管理接口用于创建自定义 Skill、查询 Skill 详情和列表，以及删除自定义 Skill。

| 接口                                                  | 方法                                 | 说明                  |
| --------------------------------------------------- | ---------------------------------- | ------------------- |
| [创建 Skill](/zh/model-studio/skill-api/skill/create) | POST `/api/v1/skills`              | 上传 ZIP 包创建自定义 Skill |
| [获取 Skill](/zh/model-studio/skill-api/skill/get)    | GET `/api/v1/skills/{skill_id}`    | 查询单个 Skill          |
| [列出 Skill](/zh/model-studio/skill-api/skill/list)   | GET `/api/v1/skills`               | 分页查询自定义和官方 Skill    |
| [删除 Skill](/zh/model-studio/skill-api/skill/delete) | DELETE `/api/v1/skills/{skill_id}` | 删除自定义 Skill 及其全部版本  |

<Note>
  状态为 `active` 时才能挂载到智能体；安全扫描未完成时状态为 `checking`。挂载方式见 Agent 的 [`skills` 字段](/zh/model-studio/agent-create)。
</Note>
