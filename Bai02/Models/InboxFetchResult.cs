namespace Bai02.Models
{
    public sealed class InboxFetchResult
    {
        public int TotalCount { get; set; }
        public int RecentCount { get; set; }
        public List<EmailSummary> Emails { get; set; } = new List<EmailSummary>();
    }
}
