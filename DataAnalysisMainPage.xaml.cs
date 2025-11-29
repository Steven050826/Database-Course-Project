using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Pages;

namespace WpfApp1.Pages
{
    public partial class DataAnalysisMainPage : Page
    {
        public DataAnalysisMainPage()
        {
            InitializeComponent();
            Loaded += DataAnalysisMainPage_Loaded;
        }

        private void DataAnalysisMainPage_Loaded(object sender, RoutedEventArgs e)
        {
            // 初始化分析页面列表
            var analysisPages = new List<DataTableInfo>
            {
                new DataTableInfo {
                    Title = "港口效率分析",
                    Description = "分析港口运营效率",
                    Icon = "📊"
                }
            };

            AnalysisItemsControl.ItemsSource = analysisPages;
        }

        private void AnalysisButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is DataTableInfo analysisInfo)
            {
                // 直接获取包含当前页面的窗口
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow == null)
                {
                    MessageBox.Show("无法获取主窗口实例");
                    return;
                }

                // 沿用原来在 MainWindow 中的导航逻辑
                switch (analysisInfo.Title)
                {
                    case "港口效率分析":
                        mainWindow.MainFrame.Navigate(new PortEfficiencyAnalysis());
                        mainWindow.UpdateStatus("已进入港口运营效率分析");
                        break;
                    default:
                        MessageBox.Show($"未找到对应的分析页面: {analysisInfo.Title}");
                        break;
                }
            }
        }
    }
}