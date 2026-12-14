using System.Net;
using Bai04.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;

namespace Bai04.Services
{
    public sealed class TicketEmailService
    {
        private static readonly HttpClient SharedHttpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public async Task SendBookingConfirmationAsync(
            SmtpSettings smtpSettings,
            BookingReceipt receipt,
            CancellationToken cancellationToken = default)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(smtpSettings.SenderName.Trim(), smtpSettings.SenderEmail.Trim()));
            message.To.Add(new MailboxAddress(receipt.CustomerName.Trim(), receipt.CustomerEmail.Trim()));
            message.Subject = $"[UIT Cinema] Xác nhận đặt vé phim: {receipt.MovieTitle}";

            var bodyBuilder = new BodyBuilder();
            string? posterSource = await AttachPosterResourceAsync(bodyBuilder, receipt.PosterPath, cancellationToken);

            bodyBuilder.HtmlBody = BuildHtmlBody(receipt, posterSource);
            bodyBuilder.TextBody = BuildPlainTextBody(receipt);
            message.Body = bodyBuilder.ToMessageBody();

            using var smtpClient = new SmtpClient();
            var socketOption = smtpSettings.UseSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTlsWhenAvailable;

            await smtpClient.ConnectAsync(smtpSettings.Host.Trim(), smtpSettings.Port, socketOption, cancellationToken);
            await smtpClient.AuthenticateAsync(smtpSettings.SenderEmail.Trim(), smtpSettings.AppPassword, cancellationToken);
            await smtpClient.SendAsync(message, cancellationToken);
            await smtpClient.DisconnectAsync(true, cancellationToken);
        }

        private static async Task<string?> AttachPosterResourceAsync(
            BodyBuilder bodyBuilder,
            string posterPath,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(posterPath))
            {
                return null;
            }

            if (File.Exists(posterPath))
            {
                MimeEntity resource = await bodyBuilder.LinkedResources.AddAsync(posterPath, cancellationToken);
                resource.ContentId = MimeUtils.GenerateMessageId();
                return $"cid:{resource.ContentId}";
            }

            if (Uri.TryCreate(posterPath, UriKind.Absolute, out Uri? uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                try
                {
                    byte[] imageBytes = await SharedHttpClient.GetByteArrayAsync(uri, cancellationToken);
                    string fileName = Path.GetFileName(uri.LocalPath);
                    if (string.IsNullOrWhiteSpace(fileName) || !fileName.Contains('.'))
                    {
                        fileName = "poster.jpg";
                    }

                    MimeEntity resource = bodyBuilder.LinkedResources.Add(fileName, imageBytes);
                    resource.ContentId = MimeUtils.GenerateMessageId();
                    return $"cid:{resource.ContentId}";
                }
                catch
                {
                    return posterPath;
                }
            }

            return null;
        }

        private static string BuildHtmlBody(BookingReceipt receipt, string? posterSource)
        {
            string customerName = WebUtility.HtmlEncode(receipt.CustomerName);
            string movieTitle = WebUtility.HtmlEncode(receipt.MovieTitle);
            string seatList = WebUtility.HtmlEncode(string.Join(", ", receipt.Seats));
            string slogan = WebUtility.HtmlEncode(receipt.CinemaSlogan);
            string totalPrice = $"{receipt.TotalPrice:N0} VNĐ";
            string bookedAt = receipt.BookedAt.ToString("dd/MM/yyyy HH:mm");

            string backgroundStyle = string.IsNullOrWhiteSpace(posterSource)
                ? "background: linear-gradient(135deg, #1b2845 0%, #274060 100%);"
                : $"background-color: #161b2e; background-image: url('{posterSource}'); background-size: cover; background-position: center;";

            string posterImgTag = string.IsNullOrWhiteSpace(posterSource)
                ? string.Empty
                : $"<img src=\"{posterSource}\" alt=\"Poster {movieTitle}\" style=\"width: 150px; height: 215px; object-fit: cover; border-radius: 10px; border: 2px solid #f4c430; display: block;\" />";

            return $@"
<!DOCTYPE html>
<html lang=""vi"">
<head>
  <meta charset=""utf-8"" />
</head>
<body style=""margin: 0; padding: 24px; background-color: #f0f2f5; font-family: 'Segoe UI', Arial, sans-serif;"">
  <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""620"" cellpadding=""0"" cellspacing=""0"" style=""max-width: 620px; width: 100%; border-radius: 14px; overflow: hidden; box-shadow: 0 10px 28px rgba(0, 0, 0, 0.25); {backgroundStyle}"">
          <tr>
            <td style=""background-color: rgba(14, 18, 32, 0.84); padding: 28px; color: #ffffff;"">
              <div style=""text-align: center; border-bottom: 1px solid rgba(255, 255, 255, 0.2); padding-bottom: 16px; margin-bottom: 22px;"">
                <div style=""font-size: 13px; letter-spacing: 2px; color: #f4c430; font-weight: bold;"">UIT CINEMA • E-TICKET</div>
                <h1 style=""margin: 8px 0 0 0; font-size: 24px; color: #ffffff;"">XÁC NHẬN ĐẶT VÉ THÀNH CÔNG</h1>
              </div>

              <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"">
                <tr>
                  <td valign=""top"" style=""width: 168px; padding-right: 18px;"">
                    {posterImgTag}
                  </td>
                  <td valign=""top"" style=""color: #f5f7fa; font-size: 15px; line-height: 1.75;"">
                    <div><strong style=""color: #f4c430;"">Khách hàng:</strong> {customerName}</div>
                    <div><strong style=""color: #f4c430;"">Tên phim:</strong> {movieTitle}</div>
                    <div><strong style=""color: #f4c430;"">Phòng chiếu:</strong> Phòng {receipt.RoomNumber}</div>
                    <div><strong style=""color: #f4c430;"">Số ghế ({receipt.Seats.Count} vé):</strong> <span style=""background-color: #f4c430; color: #161b2e; padding: 2px 8px; border-radius: 4px; font-weight: bold;"">{seatList}</span></div>
                    <div><strong style=""color: #f4c430;"">Tổng thanh toán:</strong> <strong>{totalPrice}</strong></div>
                    <div><strong style=""color: #f4c430;"">Thời gian đặt:</strong> {bookedAt}</div>
                  </td>
                </tr>
              </table>

              <div style=""margin-top: 24px; padding: 14px 18px; background-color: rgba(244, 196, 48, 0.16); border-left: 4px solid #f4c430; border-radius: 6px; font-style: italic; color: #fff6d6; text-align: center; font-size: 14px;"">
                &ldquo;{slogan}&rdquo;
              </div>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";
        }

        private static string BuildPlainTextBody(BookingReceipt receipt)
        {
            return
                $"XÁC NHẬN ĐẶT VÉ - UIT CINEMA{Environment.NewLine}" +
                $"Khách hàng: {receipt.CustomerName}{Environment.NewLine}" +
                $"Tên phim: {receipt.MovieTitle}{Environment.NewLine}" +
                $"Phòng chiếu: Phòng {receipt.RoomNumber}{Environment.NewLine}" +
                $"Số ghế ({receipt.Seats.Count} vé): {string.Join(", ", receipt.Seats)}{Environment.NewLine}" +
                $"Tổng tiền: {receipt.TotalPrice:N0} VNĐ{Environment.NewLine}" +
                $"Thời gian đặt: {receipt.BookedAt:dd/MM/yyyy HH:mm}{Environment.NewLine}" +
                $"{Environment.NewLine}{receipt.CinemaSlogan}";
        }
    }
}
