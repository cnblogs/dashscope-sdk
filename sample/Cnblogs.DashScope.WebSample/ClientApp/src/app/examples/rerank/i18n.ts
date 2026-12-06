export const strings = {
  zh: {
    'rerank.query': '查询',
    'rerank.queryPlaceholder': '输入用于排序的查询',
    'rerank.documents': '候选文档（每行一条）',
    'rerank.documentsPlaceholder': '每行一条文档',
    'rerank.needInput': '请输入查询和至少一条文档。',
    'rerank.resultsHeader': '{count} 条结果 · 按相关度降序',
    'rerank.score': '相关度',
    'rerank.usageDetail': '共 {total} tokens',
  },
  en: {
    'rerank.query': 'Query',
    'rerank.queryPlaceholder': 'The query to rank the documents against',
    'rerank.documents': 'Documents (one per line)',
    'rerank.documentsPlaceholder': 'One document per line',
    'rerank.needInput': 'Enter a query and at least one document.',
    'rerank.resultsHeader': '{count} results · sorted by relevance descending',
    'rerank.score': 'Relevance',
    'rerank.usageDetail': 'total {total} tokens',
  },
} as const;
