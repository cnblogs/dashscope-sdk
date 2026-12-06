export const strings = {
  zh: {
    'embedding.text1': '第一段文本',
    'embedding.text2': '第二段文本',
    'embedding.textPlaceholder': '输入要向量化的文本',
    'embedding.similarity': '余弦相似度',
    'embedding.vectorHeader': '第 {index} 段 · {dimensions} 维 · 前 8 维预览',
    'embedding.dimension': '维度',
    'embedding.value': '数值',
    'embedding.needTwoTexts': '请输入两段文本再运行。',
    'embedding.usageDetail': '输入 {in} / 共 {total} tokens',
  },
  en: {
    'embedding.text1': 'First text',
    'embedding.text2': 'Second text',
    'embedding.textPlaceholder': 'Text to embed',
    'embedding.similarity': 'Cosine similarity',
    'embedding.vectorHeader': 'Text #{index} · {dimensions} dims · first 8 shown',
    'embedding.dimension': 'Dim',
    'embedding.value': 'Value',
    'embedding.needTwoTexts': 'Enter both texts before running.',
    'embedding.usageDetail': 'in {in} / total {total} tokens',
  },
} as const;
