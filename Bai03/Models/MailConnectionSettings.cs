namespace Bai03.Models
{
    public enum MailProtocol
    {
        Pop3,
        Imap
    }

    public sealed class MailConnectionSettings
    {
        public MailProtocol Protocol { get; set; } = MailProtocol.Pop3;
        public string Host { get; set; } = "pop.gmail.com";
        public int Port { get; set; } = 995;
        public bool UseSsl { get; set; } = true;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int MaxMessages { get; set; } = 20;

        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(Host))
            {
                return "Vui lòng nhập địa chỉ Mail Server.";
            }

            if (Port <= 0 || Port > 65535)
            {
                return "Cổng kết nối (Port) phải nằm trong khoảng 1 đến 65535.";
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                return "Vui lòng nhập địa chỉ Email.";
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                return "Vui lòng nhập mật khẩu (hoặc Gmail App Password).";
            }

            if (MaxMessages <= 0)
            {
                return "Số lượng email cần tải phải lớn hơn 0.";
            }

            return null;
        }
    }
}
