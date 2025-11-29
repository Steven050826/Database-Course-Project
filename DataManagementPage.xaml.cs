using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Pages;

namespace WpfApp1.Pages
{
    public partial class DataManagementPage : Page
    {
        public DataManagementPage()
        {
            InitializeComponent();
            Loaded += DataManagementPage_Loaded;
        }

        private void DataManagementPage_Loaded(object sender, RoutedEventArgs e)
        {
            // 初始化数据表列表
            var dataTables = new List<DataTableInfo>
            {
                new DataTableInfo {
                    Title = "船舶管理",
                    Description = "管理船舶基本信息",
                    Icon = "🚢"
                },
                new DataTableInfo {
                    Title = "港口管理",
                    Description = "管理港口基本信息",
                    Icon = "⚓"
                },
                new DataTableInfo {
                    Title = "货物管理",
                    Description = "管理货物信息",
                    Icon = "📦"
                },
                new DataTableInfo {
                    Title = "泊位管理",
                    Description = "管理泊位信息",
                    Icon = "🛳️"
                },
                new DataTableInfo {
                    Title = "塔吊管理",
                    Description = "管理塔吊设备",
                    Icon = "🏗️"
                },
                new DataTableInfo {
                    Title = "任务管理",
                    Description = "管理作业任务",
                    Icon = "📋"
                },
                new DataTableInfo {
                    Title = "调度算法",
                    Description = "管理调度算法",
                    Icon = "⚙️"
                },
                new DataTableInfo {
                    Title = "塔吊调度",
                    Description = "塔吊调度作业",
                    Icon = "🔧"
                },
                new DataTableInfo {
                    Title = "船舶到港",
                    Description = "船舶到港信息",
                    Icon = "⏱️"
                },
                new DataTableInfo {
                    Title = "船舶泊位",
                    Description = "船舶-泊位关系",
                    Icon = "🔗"
                },
                new DataTableInfo {
                    Title = "码头管理",
                    Description = "管理码头信息",
                    Icon = "⚓"
                },
                new DataTableInfo {
                    Title = "用户管理",
                    Description = "管理用户信息",
                    Icon = "👤" 
                }
            };

            DataTableItemsControl.ItemsSource = dataTables;
        }

        private void DataTableButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is DataTableInfo dataTableInfo)
            {
                // 直接获取包含当前页面的窗口
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow == null)
                {
                    MessageBox.Show("无法获取主窗口实例");
                    return;
                }

                // 沿用原来在 MainWindow 中的导航逻辑
                switch (dataTableInfo.Title)
                {
                    case "船舶管理":
                        mainWindow.MainFrame.Navigate(new BasePage());
                        mainWindow.UpdateStatus("已进入船舶管理页面");
                        break;
                    case "港口管理":
                        mainWindow.MainFrame.Navigate(new Port());
                        mainWindow.UpdateStatus("已进入港口管理页面");
                        break;
                    case "货物管理":
                        mainWindow.MainFrame.Navigate(new Cargo());
                        mainWindow.UpdateStatus("已进入货物管理页面");
                        break;
                    case "泊位管理":
                        mainWindow.MainFrame.Navigate(new Berth());
                        mainWindow.UpdateStatus("已进入泊位管理页面");
                        break;
                    case "塔吊管理":
                        mainWindow.MainFrame.Navigate(new Crane());
                        mainWindow.UpdateStatus("已进入塔吊管理页面");
                        break;
                    case "任务管理":
                        mainWindow.MainFrame.Navigate(new Task());
                        mainWindow.UpdateStatus("已进入任务管理页面");
                        break;
                    case "调度算法":
                        mainWindow.MainFrame.Navigate(new Algorithm());
                        mainWindow.UpdateStatus("已进入调度算法页面");
                        break;
                    case "塔吊调度":
                        mainWindow.MainFrame.Navigate(new CraneSchedule());
                        mainWindow.UpdateStatus("已进入塔吊调度作业页面");
                        break;
                    case "船舶到港":
                        mainWindow.MainFrame.Navigate(new ShipVisitPortInfo());
                        mainWindow.UpdateStatus("已进入船舶到港信息管理页面");
                        break;
                    case "船舶泊位":
                        mainWindow.MainFrame.Navigate(new Port_Berth());
                        mainWindow.UpdateStatus("已进入船舶-泊位管理页面");
                        break;
                    case "码头管理":
                        mainWindow.MainFrame.Navigate(new DDock());
                        mainWindow.UpdateStatus("已进入码头管理页面");
                        break;
                    case "用户管理":
                        mainWindow.MainFrame.Navigate(new User());
                        mainWindow.UpdateStatus("已进入用户管理页面");
                        break;
                    default:
                        MessageBox.Show($"未找到对应的页面: {dataTableInfo.Title}");
                        break;
                }
            }
        }
    }

    // 数据表信息类
    public class DataTableInfo
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
    }
}