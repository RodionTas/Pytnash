namespace Piatnashki
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            while (true)
            {
                MainForm mainForm = new MainForm();
                Application.Run(mainForm);
                if (mainForm.IsClosed()) { break; }
                EndingForm ending = new EndingForm();
                Application.Run(ending);
                if (!ending.ContinuePlaying()) { break; }
            }
        }
    }
}