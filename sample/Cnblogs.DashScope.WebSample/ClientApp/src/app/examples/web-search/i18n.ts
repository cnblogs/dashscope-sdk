/** Example-local UI strings of the web search page. */
export const strings = {
  zh: {
    'web-search.question': '问题',
    'web-search.questionPlaceholder': '今天杭州的天气怎么样？',
    'web-search.strategy': '搜索策略',
    'web-search.strategyHint': 'turbo / standard / max 控制搜索条目的多少，按搜索次数计费。',
    'web-search.answer': '回答',
    'web-search.sources': '搜索来源',
    'web-search.noSources': '本次回答没有返回搜索来源。',
    'web-search.searchCount': '本次回答搜索 {count} 次',
    'web-search.usageDetail': '输入 {in} / 输出 {out} / 共 {total} tokens',
  },
  en: {
    'web-search.question': 'Question',
    'web-search.questionPlaceholder': 'How is the weather in Hangzhou today?',
    'web-search.strategy': 'Search strategy',
    'web-search.strategyHint':
      'turbo / standard / max controls how many results are fetched, billed per search.',
    'web-search.answer': 'Answer',
    'web-search.sources': 'Search sources',
    'web-search.noSources': 'The answer came back without search sources.',
    'web-search.searchCount': '{count} searches for this answer',
    'web-search.usageDetail': 'in {in} / out {out} / total {total} tokens',
  },
} as const;
