using System.Net;
using System.Text.RegularExpressions;
using Bai02.Models;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;

namespace Bai02.Services
{
    public sealed class ImapMailService
    {
        public async Task<InboxFetchResult> FetchInboxAsync(
            MailConnectionSettings settings,
            IProgress<string>? progress = null,
            CancellationToken cancellationToken = default)
        {
            var result = new InboxFetchResult();

            using var client = new ImapClient();
            progress?.Report($"Đang kết nối tới {settings.Host}:{settings.Port}...");

            var socketOption = settings.UseSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.Auto;

            await client.ConnectAsync(settings.Host.Trim(), settings.Port, socketOption, cancellationToken);

            progress?.Report("Đang xác thực tài khoản...");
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
                progress?.Report($"Đang tải email {loadedSoFar}/{countToLoad}...");

                var message = await inbox.GetMessageAsync(index, cancellationToken);
                result.Emails.Add(new EmailSummary
                {
                    Subject = string.IsNullOrWhiteSpace(message.Subject)
                        ? "(Không có tiêu đề)"
                        : message.Subject.Trim(),
                    From = message.From.ToString(),
                    To = message.To.ToString(),
                    Date = message.Date,
                    BodyPreview = ExtractReadableBody(message.TextBody, message.HtmlBody)
                });
            }

            await client.DisconnectAsync(true, cancellationToken);
            progress?.Report($"Hoàn tất: đã tải {result.Emails.Count}/{result.TotalCount} email.");
            return result;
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
