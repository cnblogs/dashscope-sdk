export const strings = {
  zh: {
    'image-generation.prompt': '提示词',
    'image-generation.promptPlaceholder':
      '描述你想生成的图像，例如：一只坐着的橘黄色的猫，水彩风格',
    'image-generation.size': '尺寸',
    'image-generation.count': '数量',
    'image-generation.runHint': '图像任务一般 10~30 秒内完成，这里最多等待 5 分钟。',
    'image-generation.creating': '正在创建任务…',
    'image-generation.elapsed': '已等待 {seconds} 秒',
    'image-generation.status.PENDING': '排队中',
    'image-generation.status.RUNNING': '生成中',
    'image-generation.status.SUCCEEDED': '已完成',
    'image-generation.status.FAILED': '失败',
    'image-generation.status.CANCELED': '任务已取消',
    'image-generation.status.UNKNOWN': '未知状态',
    'image-generation.taskId': '任务 ID',
    'image-generation.imageFailed': '图片加载失败',
    'image-generation.noResult': '任务成功但没有返回图片。',
    'image-generation.timeout': '等待超时（5 分钟），任务可能仍在后台执行。',
  },
  en: {
    'image-generation.prompt': 'Prompt',
    'image-generation.promptPlaceholder':
      'Describe the image you want, e.g. an orange cat sitting by the window, watercolor style',
    'image-generation.size': 'Size',
    'image-generation.count': 'Count',
    'image-generation.runHint':
      'Image tasks usually finish within 10-30 seconds; we wait up to 5 minutes.',
    'image-generation.creating': 'Creating task…',
    'image-generation.elapsed': 'waited {seconds}s',
    'image-generation.status.PENDING': 'Pending',
    'image-generation.status.RUNNING': 'Running',
    'image-generation.status.SUCCEEDED': 'Succeeded',
    'image-generation.status.FAILED': 'Failed',
    'image-generation.status.CANCELED': 'Task canceled',
    'image-generation.status.UNKNOWN': 'Unknown',
    'image-generation.taskId': 'Task ID',
    'image-generation.imageFailed': 'Failed to load the image',
    'image-generation.noResult': 'The task succeeded but returned no images.',
    'image-generation.timeout':
      'Timed out after 5 minutes; the task may still be running on the server.',
  },
} as const;
