using System;
using System.Threading;
using System.Windows.Forms;

namespace SelfishNetv3
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
            Application.Run(new ArpForm());
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            Console.WriteLine("[UI Exception] " + e.Exception);
            MessageBox.Show(e.Exception.ToString(), "Lỗi ứng dụng (UI)", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Console.WriteLine("[Domain Exception] " + e.ExceptionObject);
            MessageBox.Show(e.ExceptionObject != null ? e.ExceptionObject.ToString() : "Unknown error", "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
