namespace Bai03.Models
{
    public sealed class MailFetchResult
    {
        public int TotalCount { get; set; }
        public int RecentCount { get; set; }
        public List<EmailSummary> Emails { get; set; } = new List<EmailSummary>();
    }
}
