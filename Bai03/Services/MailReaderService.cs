using System.Net;
using System.Text.RegularExpressions;
using Bai03.Models;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Pop3;
using MailKit.Security;
using MimeKit;

namespace Bai03.Services
{
    public sealed class MailReaderService
    {
        public Task<MailFetchResult> FetchEmailsAsync(
            MailConnectionSettings settings,
            IProgress<string>? progress = null,
            CancellationToken cancellationToken = default)
        {
            return settings.Protocol == MailProtocol.Pop3
                ? FetchViaPop3Async(settings, progress, cancellationToken)
                : FetchViaImapAsync(settings, progress, cancellationToken);
        }

        private static async Task<MailFetchResult> FetchViaPop3Async(
            MailConnectionSettings settings,
            IProgress<string>? progress,
            CancellationToken cancellationToken)
        {
            var result = new MailFetchResult();

            using var client = new Pop3Client();
            progress?.Report($"[POP3] Đang kết nối tới {settings.Host}:{settings.Port}...");

            var socketOption = settings.UseSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.Auto;

            await client.ConnectAsync(settings.Host.Trim(), settings.Port, socketOption, cancellationToken);

            progress?.Report("[POP3] Đang xác thực tài khoản...");
            await client.AuthenticateAsync(settings.Email.Trim(), settings.Password, cancellationToken);

            int totalCount = client.Count;
            int countToLoad = Math.Min(totalCount, settings.MaxMessages);

            result.TotalCount = totalCount;
            result.RecentCount = countToLoad;

            int startIndex = totalCount - 1;
            int endIndex = Math.Max(0, totalCount - countToLoad);

            for (int index = startIndex; index >= endIndex; index--)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int loadedSoFar = startIndex - index + 1;
                progress?.Report($"[POP3] Đang tải email {loadedSoFar}/{countToLoad}...");

                MimeMessage message = await client.GetMessageAsync(index, cancellationToken);
                result.Emails.Add(MapMessage(message));
            }

            await client.DisconnectAsync(true, cancellationToken);
            progress?.Report($"[POP3] Hoàn tất: đã tải {result.Emails.Count}/{result.TotalCount} email.");
            return result;
        }

        private static async Task<MailFetchResult> FetchViaImapAsync(
            MailConnectionSettings settings,
            IProgress<string>? progress,
            CancellationToken cancellationToken)
        {
            var result = new MailFetchResult();

            using var client = new ImapClient();
            progress?.Report($"[IMAP] Đang kết nối tới {settings.Host}:{settings.Port}...");

            var socketOption = settings.UseSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.Auto;

            await client.ConnectAsync(settings.Host.Trim(), settings.Port, socketOption, cancellationToken);

            progress?.Report("[IMAP] Đang xác thực tài khoản...");
            await client.AuthenticateAsync(settings.Email.Trim(), settings.Password, cancellationToken);

            var inbox = client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadOnly, cancellationToken);

            result.TotalCount = inbox.Count;
            result.RecentCount = inbox.Recent;

            int countToLoad = Math.Min(inbox.Count, settings.MaxMessages);
            int startIndex = inbox.Count - 1;
            int endIndex = Math.Max(0, inbox.Count - countToLoad);

            for (int index = startIndex; index >= endIndex; index--)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int loadedSoFar = startIndex - index + 1;
                progress?.Report($"[IMAP] Đang tải email {loadedSoFar}/{countToLoad}...");

                MimeMessage message = await inbox.GetMessageAsync(index, cancellationToken);
                result.Emails.Add(MapMessage(message));
            }

            await client.DisconnectAsync(true, cancellationToken);
            progress?.Report($"[IMAP] Hoàn tất: đã tải {result.Emails.Count}/{result.TotalCount} email.");
            return result;
        }

        private static EmailSummary MapMessage(MimeMessage message)
        {
            return new EmailSummary
            {
                Subject = string.IsNullOrWhiteSpace(message.Subject)
                    ? "(Không có tiêu đề)"
                    : message.Subject.Trim(),
                From = message.From.ToString(),
                To = message.To.ToString(),
                Date = message.Date,
                BodyPreview = ExtractReadableBody(message.TextBody, message.HtmlBody)
            };
        }

        private static string ExtractReadableBody(string? textBody, string? htmlBody)
        {
            if (!string.IsNullOrWhiteSpace(textBody))
            {
                return textBody.Trim();
            }

            if (string.IsNullOrWhiteSpace(htmlBody))
            {
                return "(Email không có nội dung văn bản)";
            }

            string withoutScripts = Regex.Replace(
                htmlBody,
                "<(script|style)[^>]*?>.*?</\\1>",
                string.Empty,
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            string plainText = Regex.Replace(withoutScripts, "<[^>]+>", " ");
            plainText = WebUtility.HtmlDecode(plainText);
            plainText = Regex.Replace(plainText, @"[ \t]+", " ");
            plainText = Regex.Replace(plainText, @"(\r?\n\s*){3,}", Environment.NewLine + Environment.NewLine);
            return plainText.Trim();
        }
    }
}
