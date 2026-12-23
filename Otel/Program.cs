using System;
using System.Windows.Forms;

namespace Otel
{
    internal static class Program
    {
        
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) =>
                MessageBox.Show("Beklenmeyen bir hata oluþtu:\n" + e.Exception.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    MessageBox.Show("Kritik bir hata oluþtu:\n" + ex.Message,
                        "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}