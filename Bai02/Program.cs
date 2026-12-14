using Bai02.Forms;

namespace Bai02
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new ImapReaderForm());
        }
    }
}
