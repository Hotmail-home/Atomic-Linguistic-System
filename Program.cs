using System;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;

namespace AtomicLinguisticSystem
{
    /// <summary>
    /// البرنامج الرئيسي للنظام اللغوي الذري المتقدم
    /// Advanced Atomic Linguistic System Main Program
    /// </summary>
    static class Program
    {
        /// <summary>
        /// نقطة الدخول الرئيسية للتطبيق - Main Entry Point
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                // Configure application culture
                Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
                Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
                
                // Enable visual styles and set text rendering
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                
                // Create and run main form
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to start application: {ex.Message}",
                    "Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}