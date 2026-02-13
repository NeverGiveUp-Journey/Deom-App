using DeomWB_App2.Services;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace DeomWB_App2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {



        // DWM 常量（Windows 11+）
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWA_TEXT_COLOR = 36;
        private const int DWMWA_BORDER_COLOR = 34;

        [DllImport("dwmapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int attr,
            ref int pvAttribute,
            int cbAttribute);

        private readonly ThemeSyncService _themeSyncService;










        public MainWindow()
        {
            InitializeComponent();

            var serviceCollection = new ServiceCollection();

            // 先注册所有需要的服务
            serviceCollection.AddWpfBlazorWebView();
            serviceCollection.AddMudServices();

            serviceCollection.AddSingleton<ThemeSyncService>();

            // 可选：调试工具
#if DEBUG
            serviceCollection.AddBlazorWebViewDeveloperTools();
#endif

            // 最后才 Build
            var services = serviceCollection.BuildServiceProvider();

            // 绑定到 XAML 的 DynamicResource
            Resources.Add("services", services);
            // 或者直接：yourBlazorWebView.Services = services; （如果你在代码中创建了 BlazorWebView 实例）





            _themeSyncService = services.GetRequiredService<ThemeSyncService>();
            _themeSyncService.DarkModeChanged += isDark =>
                Dispatcher.Invoke(() => UpdateTitleBarColor(isDark));

            // 使用 ContentRendered 確保 Handle 已產生
            ContentRendered += (s, e) => UpdateTitleBarColor(true);  // 初始深色








        }




        private void UpdateTitleBarColor(bool isDark)
        {

            try
            {
                var helper = new WindowInteropHelper(this);
                IntPtr hwnd = helper.Handle;

                if (hwnd == IntPtr.Zero)
                {
                    System.Diagnostics.Debug.WriteLine("hwnd == 0，延遲 500ms 重試...");
                    var timer = new System.Windows.Threading.DispatcherTimer
                    {
                        Interval = TimeSpan.FromMilliseconds(500)
                    };
                    timer.Tick += (s, e) =>
                    {
                        timer.Stop();
                        UpdateTitleBarColor(isDark);
                    };
                    timer.Start();
                    return;
                }

                // COLORREF 格式：0x00BBGGRR (藍-綠-紅)
                int captionColor = isDark
                    ? 0x001C1C1C   // #1C1C1C (深灰)
                    : 0x00F7ECDE;  // #DEECF7 (淺藍)

                int textColor = isDark
                    ? 0x00FFFFFF   // 白文字
                    : 0x00424242;  // 深灰文字 (匹配你的 AppbarText)

                int hrCaption = DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref captionColor, sizeof(int));
                int hrText = DwmSetWindowAttribute(hwnd, DWMWA_TEXT_COLOR, ref textColor, sizeof(int));
                int hrBorder = DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref captionColor, sizeof(int));

                if (hrCaption != 0 || hrText != 0 || hrBorder != 0)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"DWM 設定失敗: Caption HR=0x{hrCaption:X8}, Text HR=0x{hrText:X8}, Border HR=0x{hrBorder:X8}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"標題欄顏色更新成功: {(isDark ? "深色" : "淺色")}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateTitleBarColor 異常: {ex.Message}");
            }
        }










    }
}