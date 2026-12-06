export const strings = {
  zh: {
    'text-generation.prompt': '用户输入',
    'text-generation.promptPlaceholder': '输入任意问题，例如：用一句话介绍你自己',
    'text-generation.thinking': '思维链',
    'text-generation.enableThinking': '开启思考模式',
    'text-generation.temperature': '温度',
    'text-generation.maxTokens': '最大输出 Token',
    'text-generation.usageDetail': '输入 {in} / 输出 {out} / 思考 {reasoning} / 共 {total} tokens',
  },
  en: {
    'text-generation.prompt': 'Prompt',
    'text-generation.promptPlaceholder': 'Ask anything, e.g. introduce yourself in one sentence',
    'text-generation.thinking': 'Thinking',
    'text-generation.enableThinking': 'Enable thinking mode',
    'text-generation.temperature': 'Temperature',
    'text-generation.maxTokens': 'Max output tokens',
    'text-generation.usageDetail':
      'in {in} / out {out} / reasoning {reasoning} / total {total} tokens',
  },
} as const;
