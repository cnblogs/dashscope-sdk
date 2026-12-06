export const strings = {
  zh: {
    'video-generation.prompt': '提示词',
    'video-generation.promptPlaceholder': '描述你想生成的视频，例如：一只猫在草地上奔跑',
    'video-generation.imageUrl': '首帧图片 URL（可选）',
    'video-generation.imageUrlPlaceholder': 'https://example.com/first-frame.jpg，留空则纯文生视频',
    'video-generation.imageHint':
      '填写后任务转为图生视频，建议配合 i2v 模型（如 wan2.7-i2v-2026-04-25）使用。',
    'video-generation.runHint': '视频生成通常需要几分钟，这里最多等待 10 分钟，请耐心等待。',
    'video-generation.creating': '正在创建任务…',
    'video-generation.elapsed': '已等待 {time}',
    'video-generation.status.PENDING': '排队中',
    'video-generation.status.RUNNING': '生成中',
    'video-generation.status.SUCCEEDED': '已完成',
    'video-generation.status.FAILED': '失败',
    'video-generation.status.CANCELED': '任务已取消',
    'video-generation.status.UNKNOWN': '未知状态',
    'video-generation.taskId': '任务 ID',
    'video-generation.noVideo': '任务成功但没有返回视频地址。',
    'video-generation.timeout': '等待超时（10 分钟），任务可能仍在后台执行。',
  },
  en: {
    'video-generation.prompt': 'Prompt',
    'video-generation.promptPlaceholder':
      'Describe the video you want, e.g. a cat running across the grass',
    'video-generation.imageUrl': 'First frame image URL (optional)',
    'video-generation.imageUrlPlaceholder':
      'https://example.com/first-frame.jpg, leave empty for text-to-video',
    'video-generation.imageHint':
      'When provided the task becomes image-to-video; pick an i2v model (e.g. wan2.7-i2v-2026-04-25) for best results.',
    'video-generation.runHint':
      'Video generation usually takes a few minutes; we wait up to 10 minutes, please be patient.',
    'video-generation.creating': 'Creating task…',
    'video-generation.elapsed': 'waited {time}',
    'video-generation.status.PENDING': 'Pending',
    'video-generation.status.RUNNING': 'Running',
    'video-generation.status.SUCCEEDED': 'Succeeded',
    'video-generation.status.FAILED': 'Failed',
    'video-generation.status.CANCELED': 'Task canceled',
    'video-generation.status.UNKNOWN': 'Unknown',
    'video-generation.taskId': 'Task ID',
    'video-generation.noVideo': 'The task succeeded but returned no video url.',
    'video-generation.timeout':
      'Timed out after 10 minutes; the task may still be running on the server.',
  },
} as const;
