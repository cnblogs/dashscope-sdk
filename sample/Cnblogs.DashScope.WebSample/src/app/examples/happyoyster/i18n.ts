export const strings = {
  zh: {
    'happyoyster.intro':
      'HappyOyster 世界模型：从一段提示词和一张首帧图创建一个可探索的互动世界，构建完成后可以领取「旅行凭证」，模型自动在世界里漫游并生成旅程视频（本页演示 Open API 的 HTTP 部分；实时画面流需要 RTC 接入）。该 API 只由业务空间域名提供，请先在右上角配置业务空间 ID，否则会返回 UnsupportedDomain。',
    'happyoyster.create': '创建世界',
    'happyoyster.inputRequired': '世界主题和首帧图都是必填项，首帧图需为横版的公网可访问图片。',
    'happyoyster.prompt': '世界主题（1~2000 字）',
    'happyoyster.promptPlaceholder': '例如：一个骑士骑着黑色雪地摩托驶向雪山',
    'happyoyster.firstFrame': '首帧图 URL（必填，横版公网可访问图片）',
    'happyoyster.firstFramePlaceholder': 'https://example.com/first-frame.png',
    'happyoyster.creating': '创建中，世界在后台构建，状态每 5 秒刷新…',
    'happyoyster.building': '构建中（{seconds}s）',
    'happyoyster.worlds': '我的世界',
    'happyoyster.worldId': '世界 ID',
    'happyoyster.refresh': '刷新',
    'happyoyster.detail': '世界详情',
    'happyoyster.credential': '领取旅行凭证',
    'happyoyster.credentialDone':
      '凭证已领取，{expiresIn}s 内有效。旅行由 RTC 客户端发起，本页仅演示凭证获取。',
    'happyoyster.delete': '删除',
    'happyoyster.deleteConfirm': '确定删除这个世界吗？',
    'happyoyster.travels': '旅行记录',
    'happyoyster.artifacts': '旅程视频',
    'happyoyster.status': '状态',
    'happyoyster.noItems': '暂无数据',
  },
  en: {
    'happyoyster.intro':
      'The HappyOyster world model: create an explorable interactive world from a prompt and a first frame, then issue a travel ticket — the model roams the world on its own and produces journey videos (this page drives the HTTP Open API; the live video stream needs RTC access). The API is only served on the workspace domain: configure your workspace id in the header first, or the service answers UnsupportedDomain.',
    'happyoyster.create': 'Create world',
    'happyoyster.inputRequired':
      'The world theme and the first frame are both required, the first frame must be a public landscape image.',
    'happyoyster.prompt': 'World theme (1-2000 chars)',
    'happyoyster.promptPlaceholder':
      'e.g. a rider on a black snowmobile heading for snowy mountains',
    'happyoyster.firstFrame': 'First frame URL (required, public landscape image)',
    'happyoyster.firstFramePlaceholder': 'https://example.com/first-frame.png',
    'happyoyster.creating':
      'Creating — the world builds in the background, its status refreshes every 5 seconds…',
    'happyoyster.building': 'building ({seconds}s)',
    'happyoyster.worlds': 'My worlds',
    'happyoyster.worldId': 'World id',
    'happyoyster.refresh': 'Refresh',
    'happyoyster.detail': 'World detail',
    'happyoyster.credential': 'Get travel ticket',
    'happyoyster.credentialDone':
      'Ticket issued, valid for {expiresIn}s. The travel itself is driven by an RTC client; this page only demonstrates ticket issuing.',
    'happyoyster.delete': 'Delete',
    'happyoyster.deleteConfirm': 'Delete this world?',
    'happyoyster.travels': 'Travels',
    'happyoyster.artifacts': 'Journey videos',
    'happyoyster.status': 'Status',
    'happyoyster.noItems': 'Nothing here yet',
  },
} as const;
