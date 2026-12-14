using System.Net.Mail;

namespace Bai04.Models
{
    public sealed class SmtpSettings
    {
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 465;
        public bool UseSsl { get; set; } = true;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = "UIT Cinema";
        public string AppPassword { get; set; } = string.Empty;
        public string CinemaSlogan { get; set; } = "Chúc quý khách có những giây phút thưởng thức điện ảnh tuyệt vời tại UIT Cinema!";

        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(Host))
            {
                return "Vui lòng nhập địa chỉ SMTP Server.";
            }

            if (Port <= 0 || Port > 65535)
            {
                return "Cổng SMTP phải nằm trong khoảng 1 đến 65535.";
            }

            if (!IsValidEmail(SenderEmail))
            {
                return "Vui lòng nhập địa chỉ Email gửi (SMTP) hợp lệ.";
            }

            if (string.IsNullOrWhiteSpace(AppPassword))
            {
                return "Vui lòng nhập App Password của tài khoản gửi email.";
            }

            if (string.IsNullOrWhiteSpace(CinemaSlogan))
            {
                return "Vui lòng nhập câu slogan hoặc câu chúc của rạp.";
            }

            return null;
        }

        public static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            try
            {
                var address = new MailAddress(email.Trim());
                return string.Equals(address.Address, email.Trim(), StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }
}
