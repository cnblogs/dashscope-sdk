export const strings = {
  zh: {
    'code-interpreter.question': '用户输入',
    'code-interpreter.questionPlaceholder': '问一个需要精确计算的问题，例如：123的21次方是多少？',
    'code-interpreter.enableThinking': '开启思考模式',
    'code-interpreter.code': '模型编写并运行的代码',
    'code-interpreter.answer': '最终回答',
    'code-interpreter.usageDetail': '输入 {in} / 输出 {out} / 思考 {reasoning} / 共 {total} tokens',
    'code-interpreter.pluginCalls': '代码解释器调用 {calls} 次',
  },
  en: {
    'code-interpreter.question': 'Prompt',
    'code-interpreter.questionPlaceholder':
      'Ask something that needs exact computation, e.g. What is 123 to the power of 21?',
    'code-interpreter.enableThinking': 'Enable thinking mode',
    'code-interpreter.code': 'Code the model wrote and ran',
    'code-interpreter.answer': 'Final answer',
    'code-interpreter.usageDetail':
      'in {in} / out {out} / reasoning {reasoning} / total {total} tokens',
    'code-interpreter.pluginCalls': 'code interpreter ran {calls} time(s)',
  },
} as const;
