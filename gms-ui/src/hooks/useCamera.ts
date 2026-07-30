import { useState, useRef, useCallback, useEffect } from 'react';

type CameraStatus = 'idle' | 'requesting' | 'streaming' | 'captured' | 'error';

interface UseCameraReturn {
  status: CameraStatus;
  error: string | null;
  videoRef: React.RefObject<HTMLVideoElement | null>;
  canvasRef: React.RefObject<HTMLCanvasElement | null>;
  capturedImage: string | null;
  requestCamera: () => Promise<void>;
  capture: () => void;
  retake: () => void;
  stopCamera: () => void;
}

export function useCamera(): UseCameraReturn {
  const [status, setStatus] = useState<CameraStatus>('idle');
  const [error, setError] = useState<string | null>(null);
  const [capturedImage, setCapturedImage] = useState<string | null>(null);
  const streamRef = useRef<MediaStream | null>(null);
  const videoRef = useRef<HTMLVideoElement | null>(null);
  const canvasRef = useRef<HTMLCanvasElement | null>(null);

  const stopCamera = useCallback(() => {
    if (streamRef.current) {
      streamRef.current.getTracks().forEach((t) => t.stop());
      streamRef.current = null;
    }
    if (videoRef.current) {
      videoRef.current.srcObject = null;
    }
    setStatus('idle');
  }, []);

  const requestCamera = useCallback(async () => {
    setError(null);
    setStatus('requesting');
    try {
      const stream = await navigator.mediaDevices.getUserMedia({ video: { facingMode: 'user', width: { ideal: 1280 }, height: { ideal: 720 } } });
      streamRef.current = stream;
      if (videoRef.current) {
        videoRef.current.srcObject = stream;
      }
      setStatus('streaming');
    } catch (err: any) {
      const msg = err?.name === 'NotAllowedError' ? 'Camera access denied. Please allow camera access in your browser settings.' :
                  err?.name === 'NotFoundError' ? 'No camera found on this device.' :
                  'Could not access the camera. Please try uploading a picture instead.';
      setError(msg);
      setStatus('error');
    }
  }, []);

  const capture = useCallback(() => {
    const video = videoRef.current;
    const canvas = canvasRef.current;
    if (!video || !canvas) return;
    canvas.width = video.videoWidth;
    canvas.height = video.videoHeight;
    const ctx = canvas.getContext('2d');
    if (!ctx) return;
    ctx.drawImage(video, 0, 0);
    const dataUrl = canvas.toDataURL('image/jpeg', 0.9);
    setCapturedImage(dataUrl);
    setStatus('captured');
  }, []);

  const retake = useCallback(() => {
    setCapturedImage(null);
    setStatus('streaming');
  }, []);

  useEffect(() => {
    return () => {
      if (streamRef.current) {
        streamRef.current.getTracks().forEach((t) => t.stop());
      }
    };
  }, []);

  return { status, error, videoRef, canvasRef, capturedImage, requestCamera, capture, retake, stopCamera };
}
