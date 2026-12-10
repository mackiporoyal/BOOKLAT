#nullable enable
using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using OpenCvSharp;
using ZXing;
using ZXing.Common;
using ZXing.Windows.Compatibility;

namespace BOOKLAT.UI.Helpers
{
    public sealed class BarcodeWebcamScanner : IDisposable
    {
        private readonly BarcodeReader _barcodeReader;
        private CancellationTokenSource? _captureCts;
        private Task? _captureTask;
        private string? _lastDecodedCode;
        private bool _disposed;

        public event EventHandler<Bitmap>? FrameCaptured;
        public event EventHandler<string>? CodeDetected;
        public event EventHandler<(string Status, string Message, bool IsError)>? StatusChanged;

        public bool IsRunning { get; private set; }

        public BarcodeWebcamScanner()
        {
            _barcodeReader = new BarcodeReader
            {
                AutoRotate = true,
                Options = new DecodingOptions
                {
                    TryHarder = true,
                    TryInverted = true,
                    PossibleFormats = new[]
                    {
                        BarcodeFormat.EAN_13,
                        BarcodeFormat.EAN_8,
                        BarcodeFormat.UPC_A,
                        BarcodeFormat.CODE_128
                    }
                }
            };
        }

        public void ResetLastCode()
        {
            _lastDecodedCode = null;
        }

        public void Start(int cameraIndex = 0)
        {
            if (_disposed || IsRunning)
            {
                return;
            }

            Stop();

            IsRunning = true;
            _captureCts = new CancellationTokenSource();
            CancellationToken token = _captureCts.Token;

            StatusChanged?.Invoke(this, (
                "●  STARTING CAMERA",
                "Hold it under the scanner. The book's details show up below.",
                false));

            _captureTask = Task.Run(() => CaptureLoop(cameraIndex, token), token);
        }

        public void Stop()
        {
            IsRunning = false;

            if (_captureCts != null)
            {
                _captureCts.Cancel();
                try
                {
                    _captureTask?.Wait(TimeSpan.FromMilliseconds(500));
                }
                catch
                {
                    // Ignore timeout or cancellation during shutdown
                }
                finally
                {
                    _captureCts.Dispose();
                    _captureCts = null;
                    _captureTask = null;
                }
            }
        }

        private void CaptureLoop(int cameraIndex, CancellationToken token)
        {
            VideoCapture? capture = null;

            try
            {
                capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);
                if (!capture.IsOpened())
                {
                    capture.Dispose();
                    capture = new VideoCapture(cameraIndex);
                }

                if (!capture.IsOpened())
                {
                    IsRunning = false;
                    StatusChanged?.Invoke(this, (
                        "●  NO CAMERA FOUND",
                        "No webcam detected. Use \"Type ISBN instead\" to enter an ISBN manually.",
                        true));
                    return;
                }

                StatusChanged?.Invoke(this, (
                    "●  SCANNER READY",
                    "Hold it under the scanner. The book's details show up below.",
                    false));

                using var frame = new Mat();

                while (!token.IsCancellationRequested)
                {
                    if (!capture.Read(frame) || frame.Empty())
                    {
                        Thread.Sleep(30);
                        continue;
                    }

                    Bitmap? bitmap = ConvertMatToBitmap(frame);
                    if (bitmap == null)
                    {
                        Thread.Sleep(30);
                        continue;
                    }

                    try
                    {
                        Result? decoded = null;
                        try
                        {
                            decoded = _barcodeReader.Decode(bitmap);
                        }
                        catch
                        {
                            // Ignore transient decode noise on single frames
                        }

                        if (decoded != null && !string.IsNullOrWhiteSpace(decoded.Text))
                        {
                            string candidate = decoded.Text.Trim();
                            if (!string.Equals(candidate, _lastDecodedCode, StringComparison.OrdinalIgnoreCase))
                            {
                                _lastDecodedCode = candidate;
                                CodeDetected?.Invoke(this, candidate);
                            }
                        }

                        if (!token.IsCancellationRequested && IsRunning)
                        {
                            Bitmap frameForUi = (Bitmap)bitmap.Clone();
                            FrameCaptured?.Invoke(this, frameForUi);
                        }
                    }
                    finally
                    {
                        bitmap.Dispose();
                    }

                    Thread.Sleep(33);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when stopping
            }
            catch (Exception ex)
            {
                StatusChanged?.Invoke(this, ("●  CAMERA ERROR", ex.Message, true));
            }
            finally
            {
                capture?.Release();
                capture?.Dispose();
                IsRunning = false;
            }
        }

        private static Bitmap? ConvertMatToBitmap(Mat frame)
        {
            if (frame.Empty())
            {
                return null;
            }

            byte[] encodedBytes = frame.ImEncode(".bmp");
            if (encodedBytes.Length == 0)
            {
                return null;
            }

            using var ms = new MemoryStream(encodedBytes);
            using var tempImage = Image.FromStream(ms);
            return new Bitmap(tempImage);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            Stop();
        }
    }
}