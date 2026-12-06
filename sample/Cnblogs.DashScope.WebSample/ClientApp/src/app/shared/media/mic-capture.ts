/**
 * Captures the microphone as 16-bit little endian mono PCM chunks (base64), resampled to the
 * requested sample rate. Returns a stop function that releases the device.
 */

const WORKLET_CODE = `
class CaptureProcessor extends AudioWorkletProcessor {
  process(inputs) {
    const channel = inputs[0]?.[0];
    if (channel) {
      this.port.postMessage(channel.slice(0));
    }
    return true;
  }
}
registerProcessor('capture-processor', CaptureProcessor);
`;

export interface MicCapture {
  stop(): void;
}

export async function startMicCapture(
  onChunk: (pcmBase64: string) => void,
  sampleRate = 16000,
): Promise<MicCapture> {
  const stream = await navigator.mediaDevices.getUserMedia({
    audio: { channelCount: 1, echoCancellation: true, noiseSuppression: true },
  });

  const context = new AudioContext({ sampleRate });
  await context.audioWorklet.addModule(
    URL.createObjectURL(new Blob([WORKLET_CODE], { type: 'application/javascript' })),
  );
  const source = context.createMediaStreamSource(stream);
  const processor = new AudioWorkletNode(context, 'capture-processor');
  processor.port.onmessage = (event) => {
    const float32 = event.data as Float32Array;
    onChunk(floatToPcmBase64(float32));
  };
  source.connect(processor);
  // The worklet output is not needed, but the node must reach the destination to be pulled.
  const mute = context.createGain();
  mute.gain.value = 0;
  processor.connect(mute).connect(context.destination);

  return {
    stop(): void {
      processor.port.onmessage = null;
      processor.disconnect();
      source.disconnect();
      stream.getTracks().forEach((track) => track.stop());
      void context.close();
    },
  };
}

function floatToPcmBase64(samples: Float32Array): string {
  const pcm = new Int16Array(samples.length);
  for (let i = 0; i < samples.length; i++) {
    const clamped = Math.max(-1, Math.min(1, samples[i]));
    pcm[i] = clamped < 0 ? clamped * 0x8000 : clamped * 0x7fff;
  }

  const bytes = new Uint8Array(pcm.buffer, pcm.byteOffset, pcm.byteLength);
  let binary = '';
  const step = 0x8000;
  for (let offset = 0; offset < bytes.length; offset += step) {
    binary += String.fromCharCode(...bytes.subarray(offset, offset + step));
  }

  return btoa(binary);
}

/** Plays a continuous stream of PCM chunks (base64, 16-bit LE mono) through WebAudio. */
export class PcmStreamPlayer {
  private context?: AudioContext;
  private gain?: GainNode;
  private scheduledUntil = 0;

  constructor(private readonly sampleRate = 24000) {}

  play(base64Pcm: string): void {
    if (this.context === undefined) {
      this.context = new AudioContext({ sampleRate: this.sampleRate });
      this.gain = this.context.createGain();
      this.gain.connect(this.context.destination);
    }

    const binary = atob(base64Pcm);
    const bytes = new Uint8Array(binary.length);
    for (let i = 0; i < binary.length; i++) {
      bytes[i] = binary.charCodeAt(i);
    }

    const pcm = new Int16Array(bytes.buffer);
    const audioBuffer = this.context.createBuffer(1, pcm.length, this.sampleRate);
    const channel = audioBuffer.getChannelData(0);
    for (let i = 0; i < pcm.length; i++) {
      channel[i] = pcm[i] / (pcm[i] < 0 ? 0x8000 : 0x7fff);
    }

    const source = this.context.createBufferSource();
    source.buffer = audioBuffer;
    source.connect(this.gain!);
    const now = this.context.currentTime;
    const startAt = Math.max(now, this.scheduledUntil);
    source.start(startAt);
    this.scheduledUntil = startAt + audioBuffer.duration;
  }

  /** Drop everything scheduled and reset the timeline, e.g. after an interruption. */
  reset(): void {
    this.scheduledUntil = 0;
    void this.context?.suspend().then(() => this.context?.resume());
  }

  stop(): void {
    void this.context?.close();
    this.context = undefined;
    this.gain = undefined;
    this.scheduledUntil = 0;
  }
}
