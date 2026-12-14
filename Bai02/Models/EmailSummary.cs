namespace Bai02.Models
{
    public sealed class EmailSummary
    {
        public string Subject { get; set; } = "(Không có tiêu đề)";
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public DateTimeOffset Date { get; set; }
        public string BodyPreview { get; set; } = string.Empty;

        public string FormattedDate => Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss");
    }
}
