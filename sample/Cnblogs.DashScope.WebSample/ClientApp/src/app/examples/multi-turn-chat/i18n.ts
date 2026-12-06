/** Example-local UI strings of the multi-turn chat playground. */
export const strings = {
  zh: {
    'multi-turn-chat.systemPrompt': '系统提示（可选）',
    'multi-turn-chat.systemPromptPlaceholder': '你是一个乐于助人的助手。',
    'multi-turn-chat.thinking': '开启思考模式（仅思考模型生效）',
    'multi-turn-chat.inputPlaceholder': '用一句话介绍你自己',
    'multi-turn-chat.message': '消息',
    'multi-turn-chat.send': '发送',
    'multi-turn-chat.newConversation': '新对话',
    'multi-turn-chat.empty': '开始你的对话吧，历史消息会随每一轮一并发送。',
    'multi-turn-chat.thinkingLabel': '思维链',
    'multi-turn-chat.usageDetail': '输入 {in} / 输出 {out} / 共 {total} tokens',
  },
  en: {
    'multi-turn-chat.systemPrompt': 'System prompt (optional)',
    'multi-turn-chat.systemPromptPlaceholder': 'You are a helpful assistant.',
    'multi-turn-chat.thinking': 'Enable thinking (thinking models only)',
    'multi-turn-chat.inputPlaceholder': 'Introduce yourself in one sentence',
    'multi-turn-chat.message': 'Message',
    'multi-turn-chat.send': 'Send',
    'multi-turn-chat.newConversation': 'New conversation',
    'multi-turn-chat.empty': 'Start the conversation — the whole history is sent on every turn.',
    'multi-turn-chat.thinkingLabel': 'Thinking',
    'multi-turn-chat.usageDetail': 'in {in} / out {out} / total {total} tokens',
  },
} as const;
