/** Example-local UI strings of the prefix completion page. */
export const strings = {
  zh: {
    'prefix-completion.prompt': '用户指令',
    'prefix-completion.promptPlaceholder': '请补全这个 C# 函数，不要添加其他内容',
    'prefix-completion.prefix': '续写前缀（assistant 消息，partial = true）',
    'prefix-completion.prefixPlaceholder': 'public int Fibonacci(int n)',
    'prefix-completion.output': '续写结果（前缀 + 续写内容）',
    'prefix-completion.usageDetail': '输入 {in} / 输出 {out} / 共 {total} tokens',
  },
  en: {
    'prefix-completion.prompt': 'User instruction',
    'prefix-completion.promptPlaceholder': 'Complete this C# function, add nothing else',
    'prefix-completion.prefix': 'Prefix to continue (assistant message, partial = true)',
    'prefix-completion.prefixPlaceholder': 'public int Fibonacci(int n)',
    'prefix-completion.output': 'Result (prefix + continuation)',
    'prefix-completion.usageDetail': 'in {in} / out {out} / total {total} tokens',
  },
} as const;
