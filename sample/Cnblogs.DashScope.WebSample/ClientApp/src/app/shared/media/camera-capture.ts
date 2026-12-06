/**
 * Captures the camera as jpeg frames (base64), one frame per second, downscaled so a frame
 * stays well below the 256 KB realtime API limit. Returns a stop function.
 */
export interface CameraCapture {
  /** The MediaStream video track, for previewing in a <video> element. */
  readonly stream: MediaStream;
  stop(): void;
}

export async function startCameraCapture(
  onFrame: (jpegBase64: string) => void,
  intervalMs = 1000,
): Promise<CameraCapture> {
  const stream = await navigator.mediaDevices.getUserMedia({
    video: { width: { ideal: 768 }, height: { ideal: 576 }, facingMode: 'user' },
  });
  const video = document.createElement('video');
  video.srcObject = stream;
  video.muted = true;
  await video.play();

  const canvas = document.createElement('canvas');
  const context = canvas.getContext('2d')!;
  const timer = setInterval(() => {
    if (video.videoWidth === 0) {
      return;
    }

    canvas.width = video.videoWidth;
    canvas.height = video.videoHeight;
    context.drawImage(video, 0, 0);
    const dataUrl = canvas.toDataURL('image/jpeg', 0.6);
    onFrame(dataUrl.slice(dataUrl.indexOf(',') + 1));
  }, intervalMs);

  return {
    stream,
    stop(): void {
      clearInterval(timer);
      video.pause();
      video.srcObject = null;
      stream.getTracks().forEach((track) => track.stop());
    },
  };
}
