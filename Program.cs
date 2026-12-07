namespace EmailClient;

using EmailClient.Forms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application. The login screen is the
    ///  first (and only top-level) window; the inbox opens only after a
    ///  successful IMAP authentication (FR-01).
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}