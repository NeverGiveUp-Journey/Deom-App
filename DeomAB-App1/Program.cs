
using CheapAvaloniaBlazor.Extensions;
using CheapAvaloniaBlazor.Hosting;
using DeomAB_App1.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.InteropServices;

namespace DeomAB_App1
{
    internal class Program      
    {

        // 保持 Mutex 引用存活，直到进程结束
        private static Mutex? _singleInstanceMutex;


        [STAThread]  // Required for desktop applications
        public static void Main(string[] args)
        {


            // 单实例 Mutex 名（建议用更独特的名字，避免冲突）
            const string mutexName = "Global\\DeomAB_App_SingleInstance_Mutex_v1";
            bool createdNew;

            try
            {
                _singleInstanceMutex = new Mutex(true, mutexName, out createdNew);
            }
            catch
            {
                // Mutex 创建失败时，继续运行（极少见情况）
                createdNew = true;
            }

            if (!createdNew)
            {
                // 已经运行，提示并退出
                MessageBox(IntPtr.Zero, "应用程序已在运行。", "提示", 0);
                return;
            }









            // Create a HostBuilder - this is where all configuration happens
            var builder = new HostBuilder()
                // Window Configuration
                .WithTitle("My Desktop App")           // Title shown in window frame
                .WithSize(1200, 800)                   // Initial window size in pixels

                // Splash Screen 高级配置
                .ConfigureSplashScreen(splash =>
                {
                    splash.Width = 400;
                    splash.Height = 260;
                    splash.Title = "AB初号机应用程序";
                    splash.LoadingMessage = "稍等-正在初始化...";
                    splash.BackgroundColor = "#1E1E1E";
                    splash.ForegroundColor = "#00D9FF";
                    splash.TitleFontSize = 28;
                    splash.MessageFontSize = 16;
                    splash.ShowLoadingIndicator = true;
                    // 可选：添加图片（如果有 splash.png 等）
                    // splash.ImagePath = "splash.png";
                })



                // UI Framework - adds MudBlazor components
                .AddMudBlazor()

                // 诊断日志（可选，如果你不需要详细日志，可以注释掉）
                //.EnableDiagnostics()

                // 关键：彻底禁用 DevTools（包括 Debug 自动打开 + 右键菜单）
                .ConfigureOptions(options =>
                 {

                    

                     options.EnableDevTools = false;
                     options.EnableContextMenu = false;


                 });

            // Add your application services here
            // 添加你的自定义服务
            builder.Services.AddSingleton<TitleBarService>();

            // Build and run the application
            // This method handles all the Avalonia complexity for you!
            builder.RunApp(args);







            [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
             static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);



        }
    }
}
