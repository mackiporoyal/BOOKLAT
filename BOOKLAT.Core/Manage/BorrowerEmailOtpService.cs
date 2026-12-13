#nullable enable
using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace BOOKLAT.Core.Manage
{
    public enum OtpVerificationResult
    {
        Verified,
        Invalid,
        Expired,
        LockedOut
    }

    public sealed class BorrowerEmailOtpChallenge
    {
        private const int MaximumAttempts = 5;
        private readonly byte[] _salt;
        private readonly byte[] _codeHash;
        private readonly DateTimeOffset _expiresAt;
        private int _attempts;

        internal BorrowerEmailOtpChallenge(string code, DateTimeOffset expiresAt)
        {
            _salt = RandomNumberGenerator.GetBytes(16);
            _codeHash = HashCode(code, _salt);
            _expiresAt = expiresAt;
        }

        public OtpVerificationResult Verify(string code, DateTimeOffset now)
        {
            if (now >= _expiresAt) return OtpVerificationResult.Expired;
            if (_attempts >= MaximumAttempts) return OtpVerificationResult.LockedOut;

            byte[] candidateHash = HashCode(code?.Trim() ?? string.Empty, _salt);
            if (CryptographicOperations.FixedTimeEquals(candidateHash, _codeHash))
                return OtpVerificationResult.Verified;

            _attempts++;
            return _attempts >= MaximumAttempts
                ? OtpVerificationResult.LockedOut
                : OtpVerificationResult.Invalid;
        }

        private static byte[] HashCode(string code, byte[] salt)
        {
            byte[] codeBytes = Encoding.UTF8.GetBytes(code);
            byte[] value = new byte[salt.Length + codeBytes.Length];
            Buffer.BlockCopy(salt, 0, value, 0, salt.Length);
            Buffer.BlockCopy(codeBytes, 0, value, salt.Length, codeBytes.Length);
            return SHA256.HashData(value);
        }
    }

    public sealed class BorrowerEmailOtpService
    {
        private const int OtpLifetimeMinutes = 10;

        public async Task<BorrowerEmailOtpChallenge> SendCodeAsync(
            string recipientEmail,
            CancellationToken cancellationToken = default)
        {
            string normalizedEmail = recipientEmail?.Trim() ?? string.Empty;
            if (!MailAddress.TryCreate(normalizedEmail, out _))
                throw new ArgumentException("Enter a valid email address before requesting a verification code.", nameof(recipientEmail));

            SmtpSettings settings = SmtpSettings.FromEnvironment();
            string code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            using var message = new MailMessage
            {
                From = new MailAddress(settings.FromAddress, settings.FromName),
                Subject = "BOOKLAT borrower email verification",
                Body = $"Your BOOKLAT email verification code is {code}. It expires in {OtpLifetimeMinutes} minutes. If you did not request this code, you can ignore this message.",
                IsBodyHtml = false
            };
            message.To.Add(new MailAddress(normalizedEmail));

            using var client = new SmtpClient(settings.Host, settings.Port)
            {
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(settings.Username, settings.Password),
                Timeout = 30_000
            };
            await client.SendMailAsync(message, cancellationToken);

            return new BorrowerEmailOtpChallenge(code, DateTimeOffset.UtcNow.AddMinutes(OtpLifetimeMinutes));
        }

        private sealed record SmtpSettings(
            string Host,
            int Port,
            string Username,
            string Password,
            string FromAddress,
            string FromName)
        {
            public static SmtpSettings FromEnvironment()
            {
                string settingsPath = Path.Combine(AppContext.BaseDirectory, "email-settings.local.json");
                LocalSmtpSettings? local = null;
                if (File.Exists(settingsPath))
                {
                    string json = File.ReadAllText(settingsPath);
                    local = JsonSerializer.Deserialize<LocalSmtpSettings>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                        ?? throw new InvalidOperationException($"Email settings file '{settingsPath}' is empty or invalid.");
                }

                string host = GetSetting(local?.Host, "BOOKLAT_SMTP_HOST");
                string portValue = GetSetting(local?.Port.ToString(), "BOOKLAT_SMTP_PORT");
                string username = GetSetting(local?.Username, "BOOKLAT_SMTP_USERNAME");
                string password = GetSetting(local?.Password, "BOOKLAT_SMTP_PASSWORD");
                string fromAddress = GetSetting(local?.FromEmail, "BOOKLAT_SMTP_FROM_EMAIL", username);
                string fromName = GetSetting(local?.FromName, "BOOKLAT_SMTP_FROM_NAME", "BOOKLAT Library");

                if (host.Length == 0 || !int.TryParse(portValue, out int port) || port is < 1 or > 65535 ||
                    username.Length == 0 || password.Length == 0 || !MailAddress.TryCreate(fromAddress, out _))
                {
                    throw new InvalidOperationException(
                        $"Email is not configured. Create '{settingsPath}' using email-settings.example.json as a template, or set the BOOKLAT_SMTP_* environment variables.");
                }

                return new SmtpSettings(host, port, username, password, fromAddress, fromName);
            }

            private static string GetSetting(string? localValue, string environmentName, string fallback = "") =>
                Environment.GetEnvironmentVariable(environmentName)?.Trim() is { Length: > 0 } environmentValue
                    ? environmentValue
                    : localValue?.Trim() is { Length: > 0 } configuredValue
                        ? configuredValue
                        : fallback;
        }

        private sealed class LocalSmtpSettings
        {
            public string Host { get; set; } = string.Empty;
            public int Port { get; set; }
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string FromEmail { get; set; } = string.Empty;
            public string FromName { get; set; } = "BOOKLAT Library";
        }
    }
}
