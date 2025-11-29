using System.Windows;
using WpfApp1.Pages;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // 默认打开数据管理页面
            GoDataManagement_Click(null, null);
        }

        // 主要导航按钮
        private void GoDataManagement_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DataManagementPage());
            UpdateStatus("已进入数据管理模块");
        }

        private void GoDataAnalysis_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DataAnalysisMainPage());
            UpdateStatus("已进入数据分析模块");
        }

        // 更新状态栏
        public void UpdateStatus(string message)
        {
            statusText.Text = message;

            // 3秒后恢复"就绪"
            var timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = System.TimeSpan.FromSeconds(3)
            };
            timer.Tick += (s, e) =>
            {
                statusText.Text = "就绪";
                timer.Stop();
            };
            timer.Start();
        }
    }
}