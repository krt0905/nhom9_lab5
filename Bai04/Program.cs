using Bai04.Forms;

namespace Bai04
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new TicketBookingForm());
        }
    }
}
