namespace Bai04.Models
{
    public sealed class BookingReceipt
    {
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string MovieTitle { get; set; } = string.Empty;
        public string PosterPath { get; set; } = string.Empty;
        public int RoomNumber { get; set; }
        public List<string> Seats { get; set; } = new List<string>();
        public decimal TotalPrice { get; set; }
        public string CinemaSlogan { get; set; } = string.Empty;
        public DateTime BookedAt { get; set; } = DateTime.Now;
    }
}
