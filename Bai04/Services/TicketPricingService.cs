using Bai04.Models;

namespace Bai04.Services
{
    public static class TicketPricingService
    {
        public static readonly IReadOnlyList<string> AllSeats = new[]
        {
            "A1", "A2", "A3", "A4", "A5",
            "B1", "B2", "B3", "B4", "B5",
            "C1", "C2", "C3", "C4", "C5"
        };

        private static readonly HashSet<string> DiscountSeats = new(StringComparer.OrdinalIgnoreCase)
        {
            "A1", "A5", "C1", "C5"
        };

        private static readonly HashSet<string> VipSeats = new(StringComparer.OrdinalIgnoreCase)
        {
            "B2", "B3", "B4"
        };

        public static decimal GetSeatFactor(string seatCode)
        {
            if (DiscountSeats.Contains(seatCode))
            {
                return 0.25m;
            }

            if (VipSeats.Contains(seatCode))
            {
                return 2.0m;
            }

            return 1.0m;
        }

        public static string GetSeatCategory(string seatCode)
        {
            if (DiscountSeats.Contains(seatCode))
            {
                return "Vé vớt";
            }

            if (VipSeats.Contains(seatCode))
            {
                return "Vé VIP";
            }

            return "Vé thường";
        }

        public static decimal CalculateSeatPrice(Movie movie, string seatCode)
        {
            return movie.BasePrice * GetSeatFactor(seatCode);
        }

        public static decimal CalculateTotal(Movie movie, IEnumerable<string> seatCodes)
        {
            decimal total = 0m;
            foreach (string seat in seatCodes)
            {
                total += CalculateSeatPrice(movie, seat);
            }

            return total;
        }
    }
}
