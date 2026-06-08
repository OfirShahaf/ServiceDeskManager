using ServiceDeskManager.Data;

namespace ServiceDeskManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Loads saved tickets before opening the main form.
            TicketStore.LoadFromFile();

            Application.Run(new MainForm());
        }
    }
}