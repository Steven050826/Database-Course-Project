using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Controls.Primitives;

namespace WpfApp1.Pages
{
    public partial class BaseAnalysisPage : Page, IDisposable
    {
        private bool _disposed = false;
        protected string connectionString = AppContext.ConnectionString;
        protected SqlConnection conn;

        protected DataGrid dataGridView1;
        protected TextBlock statusText;
        protected TextBlock titleText;
        protected StackPanel visualizationContainer;
        protected Border contentContainer;

        // 显示模式：表格或可视化
        protected bool isVisualizationMode = false;

        protected virtual string tableName => "分析数据表";
        protected virtual string keyColumn => "ID";

        public BaseAnalysisPage()
        {
            InitializeComponents();
            Loaded += BaseAnalysisPage_Loaded;
            Unloaded += BaseAnalysisPage_Unloaded;
        }

        private void InitializeComponents()
        {
            // ======= 主 Grid =======
            var grid = new Grid
            {
                Background = new SolidColorBrush(Color.FromRgb(245, 247, 250)),
                Margin = new Thickness(20)
            };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // ======= 顶部标题和返回按钮 =======
            var titlePanel = new DockPanel
            {
                Margin = new Thickness(0, 0, 0, 15),
                LastChildFill = true
            };

            // 返回按钮
            var backButton = new Button
            {
                Content = "← 返回",
                Height = 35,
                Width = 100,
                Background = new SolidColorBrush(Color.FromRgb(100, 100, 100)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand,
                Margin = new Thickness(0, 0, 15, 0)
            };
            backButton.Click += (s, e) =>
            {
                var mainWindow = Application.Current.MainWindow as MainWindow;
                if (mainWindow != null)
                {
                    mainWindow.MainFrame.Navigate(new DataAnalysisMainPage());
                }
            };
            DockPanel.SetDock(backButton, Dock.Left);

            // 标题
            titleText = new TextBlock
            {
                Text = "数据分析",
                FontSize = 20,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.DimGray,
                VerticalAlignment = VerticalAlignment.Center
            };

            titlePanel.Children.Add(backButton);
            titlePanel.Children.Add(titleText);
            Grid.SetRow(titlePanel, 0);
            grid.Children.Add(titlePanel);

            // ======= 视图模式切换 =======
            var viewModePanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 0, 0, 15)
            };
            Grid.SetRow(viewModePanel, 1);

            var btnTable = CreateModeButton("📊 表格视图", true);
            var btnVisual = CreateModeButton("📈 可视化视图", false);

            btnTable.Click += (s, e) => SwitchToTableView();
            btnVisual.Click += (s, e) => SwitchToVisualizationView();

            viewModePanel.Children.Add(btnTable);
            viewModePanel.Children.Add(btnVisual);
            grid.Children.Add(viewModePanel);

            // ======= 内容容器 =======
            contentContainer = new Border
            {
                Background = Brushes.White,
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10)
            };
            Grid.SetRow(contentContainer, 2);
            grid.Children.Add(contentContainer);

            // ======= 底部状态栏 =======
            var statusBar = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(240, 242, 245)),
                Padding = new Thickness(8),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1, 1, 1, 1),
                Margin = new Thickness(0, 10, 0, 0)
            };
            Grid.SetRow(statusBar, 3);

            statusText = new TextBlock
            {
                Text = "就绪",
                Foreground = Brushes.Gray,
                VerticalAlignment = VerticalAlignment.Center
            };
            statusBar.Child = statusText;

            grid.Children.Add(statusBar);

            // 初始化数据表格和可视化容器
            InitializeDataGrid();
            InitializeVisualizationContainer();

            this.Content = grid;

            // 默认显示表格视图
            SwitchToTableView();
        }

        private Button CreateModeButton(string content, bool isSelected)
        {
            var button = new Button
            {
                Content = content,
                Height = 35,
                Width = 120,
                Margin = new Thickness(0, 0, 10, 0),
                Background = isSelected ?
                    new SolidColorBrush(Color.FromRgb(66, 133, 244)) :
                    new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            button.Template = CreateRoundedButtonTemplate();
            return button;
        }

        private void InitializeDataGrid()
        {
            dataGridView1 = new DataGrid
            {
                AutoGenerateColumns = true,
                CanUserAddRows = false,
                CanUserDeleteRows = false,
                SelectionMode = DataGridSelectionMode.Single,
                IsReadOnly = true,
                GridLinesVisibility = DataGridGridLinesVisibility.All,
                HorizontalGridLinesBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                VerticalGridLinesBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                RowBackground = new SolidColorBrush(Colors.White),
                AlternatingRowBackground = new SolidColorBrush(Color.FromRgb(247, 249, 251)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                BorderThickness = new Thickness(1),
                FontSize = 14,
                Foreground = Brushes.Black,
                RowHeight = 30,
                ColumnHeaderHeight = 34,
                HeadersVisibility = DataGridHeadersVisibility.All
            };

            // 优化列头样式
            dataGridView1.ColumnHeaderStyle = new Style(typeof(DataGridColumnHeader))
            {
                Setters =
                {
                    new Setter(Control.BackgroundProperty, new SolidColorBrush(Color.FromRgb(59,130,246))),
                    new Setter(Control.ForegroundProperty, Brushes.White),
                    new Setter(Control.FontWeightProperty, FontWeights.Bold),
                    new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center),
                    new Setter(Control.PaddingProperty, new Thickness(8,4,8,4)),
                    new Setter(Control.BorderThicknessProperty, new Thickness(0))
                }
            };

            // 优化行样式
            var rowStyle = new Style(typeof(DataGridRow));
            rowStyle.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0)));
            rowStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(2)));

            var hoverTrigger = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hoverTrigger.Setters.Add(new Setter(Control.BackgroundProperty, new SolidColorBrush(Color.FromRgb(232, 241, 255))));
            rowStyle.Triggers.Add(hoverTrigger);

            var selectedTrigger = new Trigger { Property = DataGridRow.IsSelectedProperty, Value = true };
            selectedTrigger.Setters.Add(new Setter(Control.BackgroundProperty, new SolidColorBrush(Color.FromRgb(59, 130, 246))));
            selectedTrigger.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.White));
            rowStyle.Triggers.Add(selectedTrigger);

            dataGridView1.RowStyle = rowStyle;
        }

        private void InitializeVisualizationContainer()
        {
            visualizationContainer = new StackPanel
            {
                Orientation = Orientation.Vertical
            };

            // 可视化内容占位符
            var placeholder = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(250, 250, 250)),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(20),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Height = 200
            };

            var placeholderText = new TextBlock
            {
                Text = "可视化内容将在这里显示\n（功能开发中）",
                FontSize = 16,
                Foreground = Brushes.Gray,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            placeholder.Child = placeholderText;
            visualizationContainer.Children.Add(placeholder);
        }

        private void SwitchToTableView()
        {
            isVisualizationMode = false;
            contentContainer.Child = dataGridView1;
            statusText.Text = "切换到表格视图";
        }

        private void SwitchToVisualizationView()
        {
            isVisualizationMode = true;
            contentContainer.Child = visualizationContainer;
            statusText.Text = "切换到可视化视图";

            // 这里可以调用加载可视化数据的方法
            LoadVisualizationData();
        }

        protected virtual void LoadVisualizationData()
        {
            // 子类重写此方法以加载可视化数据
            // 这里可以放置图表初始化代码
        }

        private ControlTemplate CreateRoundedButtonTemplate()
        {
            var template = new ControlTemplate(typeof(Button));
            var borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            borderFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            borderFactory.SetValue(Border.SnapsToDevicePixelsProperty, true);

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            borderFactory.AppendChild(content);
            template.VisualTree = borderFactory;

            return template;
        }

        // ======= 事件处理 =======
        private void BaseAnalysisPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (conn == null)
                conn = new SqlConnection(connectionString);

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                LoadData();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"数据库连接失败：{ex.Message}", "连接错误");
                statusText.Text = "数据库连接失败";
            }
        }

        protected virtual void LoadData()
        {
            try
            {
                string sql = $"SELECT * FROM {tableName}";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.ItemsSource = dt.DefaultView;
                    statusText.Text = $"加载成功，共 {dt.Rows.Count} 条记录";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败：{ex.Message}");
                statusText.Text = "加载失败";
            }
        }

        private void DataGridView1_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            // 复用BasePage的列名翻译逻辑
            if (BasePage.columnNameMap.TryGetValue(e.PropertyName, out string displayName))
            {
                e.Column.Header = displayName;
            }
            else
            {
                e.Column.Header = AutoFormatColumnName(e.PropertyName);
            }
        }

        private string AutoFormatColumnName(string english)
        {
            var result = System.Text.RegularExpressions.Regex.Replace(english, "([a-z])([A-Z])", "$1 $2");
            return result;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                if (dataGridView1?.ItemsSource is IDisposable disposable)
                    disposable.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }

        private void BaseAnalysisPage_Unloaded(object sender, RoutedEventArgs e)
        {
            if (dataGridView1?.ItemsSource is DataView dataView)
            {
                dataView.Dispose();
                dataGridView1.ItemsSource = null;
            }
            conn?.Dispose();
            conn = null;
        }
    }
}