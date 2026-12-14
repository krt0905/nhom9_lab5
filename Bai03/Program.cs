using Bai03.Forms;

namespace Bai03
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Pop3ReaderForm());
        }
    }
}
