namespace Bai04.Models
{
    public sealed class Movie
    {
        public string Title { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public List<int> Rooms { get; set; } = new List<int>();
        public string PosterPath { get; set; } = string.Empty;
        public int SoldTickets { get; set; }
        public decimal Revenue { get; set; }

        public int TotalCapacity => Rooms.Count * 15;
        public int RemainingTickets => Math.Max(0, TotalCapacity - SoldTickets);
        public double SellRate => TotalCapacity == 0 ? 0 : (double)SoldTickets / TotalCapacity * 100.0;

        public override string ToString() => Title;
    }
}
