using System;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                DataStore.Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The data files could not be loaded:\n\n" + ex.Message, "SLAC BUCKS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new KioskAppContext(new WelcomeForm()));
        }
    }
}
