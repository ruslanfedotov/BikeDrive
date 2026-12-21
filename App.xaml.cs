using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace BikeDrive
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DispatcherUnhandledException += App_DispatcherUnhandledException;
        }

        // Любая непредвиденная ошибка показывается пользователем и записывается в файл,
        // приложение при этом не закрывается
        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            string text = e.Exception.ToString();
            try
            {
                string logPath = Path.Combine(Helper.BaseDirectory, "error.log");
                File.AppendAllText(logPath, DateTime.Now + Environment.NewLine + text + Environment.NewLine + Environment.NewLine);
            }
            catch (IOException)
            {
                // Если лог не записался, ошибка всё равно будет показана ниже
            }

            string shortText = text.Length > 1500 ? text.Substring(0, 1500) + "..." : text;
            Helper.ShowError("Произошла непредвиденная ошибка:\n\n" + shortText);
            e.Handled = true;
        }
    }
}
