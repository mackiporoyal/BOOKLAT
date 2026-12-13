#nullable enable
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;

namespace BOOKLAT.UI.Common
{
    public static class ThesisPdfHosting
    {
        private const int Port = 18765;
        private const long MaximumPdfBytes = 100L * 1024 * 1024;
        private static readonly object Sync = new();
        private static TcpListener? _listener;
        private static CancellationTokenSource? _cancellation;
        private static IPAddress? _hostAddress;

        private static string StorageDirectory => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BOOKLAT", "Theses");

        public static void Start()
        {
            lock (Sync)
            {
                if (_listener != null) return;

                _hostAddress = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(network => network.OperationalStatus == OperationalStatus.Up &&
                        network.NetworkInterfaceType is NetworkInterfaceType.Ethernet or NetworkInterfaceType.Wireless80211)
                    .SelectMany(network => network.GetIPProperties().UnicastAddresses)
                    .Select(address => address.Address)
                    .FirstOrDefault(IsPrivateIpv4)
                    ?? throw new InvalidOperationException("No private IPv4 network address is available. Connect this computer to the library network before enabling thesis PDF downloads.");

                TcpListener listener = new(_hostAddress, Port);
                listener.Start();
                CancellationTokenSource cancellation = new();
                _listener = listener;
                _cancellation = cancellation;
                _ = Task.Run(() => ServeAsync(listener, cancellation.Token));
            }
        }

        public static string StorePdf(string sourcePath)
        {
            if (_listener == null) throw new InvalidOperationException("Thesis PDF hosting is not running. Restart BOOKLAT and try again.");
            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
                throw new FileNotFoundException("Select an existing PDF file.", sourcePath);
            if (!string.Equals(Path.GetExtension(sourcePath), ".pdf", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Only PDF files can be uploaded for thesis downloads.");

            var file = new FileInfo(sourcePath);
            if (file.Length == 0 || file.Length > MaximumPdfBytes)
                throw new InvalidOperationException("The PDF must be non-empty and no larger than 100 MB.");
            using (FileStream stream = File.OpenRead(sourcePath))
            {
                Span<byte> signature = stackalloc byte[5];
                if (stream.Read(signature) != signature.Length || !signature.SequenceEqual("%PDF-"u8))
                    throw new InvalidOperationException("The selected file is not a valid PDF document.");
            }

            Directory.CreateDirectory(StorageDirectory);
            string id = Guid.NewGuid().ToString("N");
            string destination = Path.Combine(StorageDirectory, id + ".pdf");
            File.Copy(sourcePath, destination);
            return "thesis-pdf:" + id;
        }

        public static bool IsStoredPdf(string? fileLink) => TryGetStoredId(fileLink, out _);

        public static void DeleteStoredPdf(string? fileLink)
        {
            if (TryGetStoredId(fileLink, out string id))
            {
                string path = Path.Combine(StorageDirectory, id + ".pdf");
                if (File.Exists(path)) File.Delete(path);
            }
        }

        public static string GetDownloadUrl(string? fileLink)
        {
            if (!TryGetStoredId(fileLink, out string id)) return string.Empty;
            if (_listener == null || _hostAddress == null)
                throw new InvalidOperationException("Thesis PDF hosting is not running. Restart BOOKLAT and try again.");
            return $"http://{_hostAddress}:{Port}/theses/{id}";
        }

        public static Bitmap CreateQrCode(string payload, int size = 240)
        {
            if (string.IsNullOrWhiteSpace(payload)) throw new ArgumentException("A QR code payload is required.", nameof(payload));
            BitMatrix matrix = new QRCodeWriter().encode(payload, BarcodeFormat.QR_CODE, size, size,
                new System.Collections.Generic.Dictionary<EncodeHintType, object>
                {
                    [EncodeHintType.MARGIN] = 2,
                    [EncodeHintType.ERROR_CORRECTION] = ZXing.QrCode.Internal.ErrorCorrectionLevel.M
                });
            Bitmap bitmap = new(size, size);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    bitmap.SetPixel(x, y, matrix[x, y] ? Color.FromArgb(16, 35, 72) : Color.White);
            return bitmap;
        }

        private static bool TryGetStoredId(string? fileLink, out string id)
        {
            id = string.Empty;
            const string prefix = "thesis-pdf:";
            if (fileLink == null || !fileLink.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return false;
            string candidate = fileLink[prefix.Length..];
            if (!Guid.TryParseExact(candidate, "N", out Guid parsed)) return false;
            id = parsed.ToString("N");
            return true;
        }

        private static bool IsPrivateIpv4(IPAddress address)
        {
            if (address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(address)) return false;
            byte[] bytes = address.GetAddressBytes();
            return bytes[0] == 10 ||
                   (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) ||
                   (bytes[0] == 192 && bytes[1] == 168);
        }

        private static async Task ServeAsync(TcpListener listener, CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                TcpClient client;
                try
                {
                    client = await listener.AcceptTcpClientAsync(cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (SocketException) when (cancellationToken.IsCancellationRequested)
                {
                    break;
                }

                _ = HandleClientAsync(client, cancellationToken);
            }
        }

        private static async Task HandleClientAsync(TcpClient client, CancellationToken cancellationToken)
        {
            using (client)
            {
                NetworkStream stream = client.GetStream();
                try
                {
                    byte[] buffer = new byte[8192];
                    int length = 0;
                    while (length < buffer.Length)
                    {
                        int read = await stream.ReadAsync(buffer.AsMemory(length, 1), cancellationToken);
                        if (read == 0) return;
                        length += read;
                        if (length >= 4 && buffer[length - 4] == 13 && buffer[length - 3] == 10 &&
                            buffer[length - 2] == 13 && buffer[length - 1] == 10) break;
                    }

                    string requestLine = Encoding.ASCII.GetString(buffer, 0, length).Split("\r\n", StringSplitOptions.None)[0];
                    string[] requestParts = requestLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (requestParts.Length < 2 || requestParts[0] != "GET")
                    {
                        await WriteResponseAsync(stream, 405, "Method Not Allowed", "text/plain", Encoding.UTF8.GetBytes("GET only"), cancellationToken);
                        return;
                    }

                    IPAddress? remote = (client.Client.RemoteEndPoint as IPEndPoint)?.Address;
                    if (remote == null || !IsPrivateIpv4(remote))
                    {
                        await WriteResponseAsync(stream, 403, "Forbidden", "text/plain", Encoding.UTF8.GetBytes("Private network access only"), cancellationToken);
                        return;
                    }

                    string[] segments = requestParts[1].Split('/', StringSplitOptions.RemoveEmptyEntries);
                    if (segments.Length != 2 || segments[0] != "theses" || !Guid.TryParseExact(segments[1], "N", out Guid thesisId))
                    {
                        await WriteResponseAsync(stream, 404, "Not Found", "text/plain", Encoding.UTF8.GetBytes("Not found"), cancellationToken);
                        return;
                    }

                    string path = Path.Combine(StorageDirectory, thesisId.ToString("N") + ".pdf");
                    if (!File.Exists(path))
                    {
                        await WriteResponseAsync(stream, 404, "Not Found", "text/plain", Encoding.UTF8.GetBytes("PDF not found"), cancellationToken);
                        return;
                    }

                    FileInfo file = new(path);
                    string headers = $"HTTP/1.1 200 OK\r\nContent-Type: application/pdf\r\nContent-Length: {file.Length}\r\nContent-Disposition: attachment; filename=\"thesis-{thesisId:N}.pdf\"\r\nConnection: close\r\nX-Content-Type-Options: nosniff\r\n\r\n";
                    await stream.WriteAsync(Encoding.ASCII.GetBytes(headers), cancellationToken);
                    await using FileStream pdf = File.OpenRead(path);
                    await pdf.CopyToAsync(stream, cancellationToken);
                }
                catch (IOException)
                {
                    // The client may leave while downloading; the next request can still be served.
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                }
            }
        }

        private static async Task WriteResponseAsync(NetworkStream stream, int statusCode, string reason, string contentType, byte[] body, CancellationToken cancellationToken)
        {
            string headers = $"HTTP/1.1 {statusCode} {reason}\r\nContent-Type: {contentType}\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n";
            await stream.WriteAsync(Encoding.ASCII.GetBytes(headers), cancellationToken);
            await stream.WriteAsync(body, cancellationToken);
        }

        public static void Stop()
        {
            lock (Sync)
            {
                if (_listener == null) return;
                _cancellation?.Cancel();
                _listener.Stop();
                _cancellation?.Dispose();
                _listener = null;
                _cancellation = null;
                _hostAddress = null;
            }
        }
    }
}
