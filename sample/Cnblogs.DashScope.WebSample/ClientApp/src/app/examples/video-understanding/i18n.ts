export const strings = {
  zh: {
    'video-understanding.videoUrl': '视频 URL',
    'video-understanding.urlHint':
      '视频文件需公网可访问（mp4 等常见格式），模型从服务端抽帧读取；本地视频可先用 UploadTemporaryFileAsync 上传拿到 oss:// 链接。',
    'video-understanding.fps': '抽帧间隔（fps）',
    'video-understanding.fpsHint': '每隔 1/fps 秒抽取一帧；默认 2，即每 0.5 秒一帧。',
    'video-understanding.maxFrames': '最大帧数（可选）',
    'video-understanding.question': '问题',
    'video-understanding.questionPlaceholder': '例如：这段视频里发生了什么？',
    'video-understanding.answer': '模型回答',
    'video-understanding.usageDetail': '输入 {in} / 输出 {out} / 视频 {video} / 共 {total} tokens',
    'video-understanding.needUrl': '请先填写视频 URL。',
  },
  en: {
    'video-understanding.videoUrl': 'Video URL',
    'video-understanding.urlHint':
      'The video file must be publicly reachable (mp4 etc.), the service samples its frames; upload local videos with UploadTemporaryFileAsync first to get an oss:// link.',
    'video-understanding.fps': 'Frame sampling (fps)',
    'video-understanding.fpsHint':
      'One frame every 1/fps seconds; default 2, i.e. a frame every 0.5 s.',
    'video-understanding.maxFrames': 'Max frames (optional)',
    'video-understanding.question': 'Question',
    'video-understanding.questionPlaceholder': 'e.g. what happens in this video?',
    'video-understanding.answer': 'Answer',
    'video-understanding.usageDetail': 'in {in} / out {out} / video {video} / {total} tokens',
    'video-understanding.needUrl': 'Fill in a video url first.',
  },
} as const;
