//using System;
//using System.Data;
//using System.Linq;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Controls.Primitives;
//using Microsoft.Data.SqlClient;

//namespace WpfApp1.Pages
//{
//    public class BasePage : Page,IDisposable
//    {
//        private bool _disposed = false;//用于IDisposable接口+using块
//        protected string connectionString = AppContext.ConnectionString;
//        protected SqlConnection conn;

//        protected DataGrid dataGridView1;
//        protected TextBlock statusText;

//        protected virtual string tableName => "船舶";
//        protected virtual string keyColumn => "ShipID";

//        public BasePage()
//        {
//            InitializeComponents();
//            Loaded += BasePage_Loaded;
//            Unloaded += BasePage_Unloaded;
//        }
//        protected TextBlock titleText;
//        private void InitializeComponents()
//        {
//            // 主容器 Grid
//            var grid = new Grid { Margin = new Thickness(10) };
//            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
//            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
//            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

//            // 顶部标题
//            titleText = new TextBlock//继承不能用var
//            {
//                Text = "基础数据管理",
//                FontSize = 16,
//                FontWeight = FontWeights.Bold,
//                Margin = new Thickness(0, 0, 0, 10)
//            };
//            Grid.SetRow(titleText, 0);
//            grid.Children.Add(titleText);

//            // 中间内容区（数据表+按钮栏）
//            var contentGrid = new Grid();
//            Grid.SetRow(contentGrid, 1);
//            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
//            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });

//            // DataGrid
//            dataGridView1 = new DataGrid
//            {
//                AutoGenerateColumns = true,
//                CanUserAddRows = true,
//                CanUserDeleteRows = false,
//                SelectionMode = DataGridSelectionMode.Single,
//                IsReadOnly = false,
//                Margin = new Thickness(0, 0, 10, 0)
//            };
//            Grid.SetColumn(dataGridView1, 0);
//            contentGrid.Children.Add(dataGridView1);

//            // 右侧按钮面板
//            var buttonPanel = new StackPanel
//            {
//                Orientation = Orientation.Vertical,
//                VerticalAlignment = VerticalAlignment.Top,
//                HorizontalAlignment = HorizontalAlignment.Right,
//                Width = 100,
//                Margin = new Thickness(10, 0, 0, 0)
//            };
//            Grid.SetColumn(buttonPanel, 1);

//            // 四个按钮
//            buttonPanel.Children.Add(CreateButton("增加", btnAdd_Click));
//            buttonPanel.Children.Add(CreateButton("删除", btnDelete_Click));
//            buttonPanel.Children.Add(CreateButton("修改", btnEdit_Click));
//            buttonPanel.Children.Add(CreateButton("刷新", btnRefresh_Click));

//            contentGrid.Children.Add(buttonPanel);
//            grid.Children.Add(contentGrid);

//            // 底部状态栏
//            var statusBar = new StatusBar();
//            Grid.SetRow(statusBar, 2);
//            statusText = new TextBlock { Text = "就绪" };
//            var statusItem = new StatusBarItem { Content = statusText };
//            statusBar.Items.Add(statusItem);
//            grid.Children.Add(statusBar);

//            // 设置整个页面内容
//            this.Content = grid;
//        }

//        private Button CreateButton(string content, RoutedEventHandler clickHandler)
//        {
//            var button = new Button
//            {
//                Content = content,
//                Margin = new Thickness(0, 5, 0, 5),
//                Padding = new Thickness(10, 5, 10, 5)
//            };
//            button.Click += clickHandler;
//            return button;
//        }

//        private void BasePage_Loaded(object sender, RoutedEventArgs e)
//        {
//            //conn = new SqlConnection(connectionString);
//            using (conn = new SqlConnection(connectionString))
//            LoadData();
//        }

//        protected virtual void LoadData()
//        {
//            try
//            {
//                string sql = $"SELECT * FROM {tableName}";
//                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn)) 
//                { 
//                    DataTable dt = new DataTable();
//                    da.Fill(dt);
//                    dataGridView1.ItemsSource = dt.DefaultView;
//                    statusText.Text = $"加载成功，共 {dt.Rows.Count} 条记录";
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"加载数据失败：{ex.Message}");
//                statusText.Text = "加载失败";
//            }
//        }

//        protected virtual void AddRecord()
//        {
//            if (dataGridView1.SelectedItem == null)
//            {
//                MessageBox.Show("请先选择要复制的行。");
//                return;
//            }

//            try
//            {
//                DataRowView selectedRow = (DataRowView)dataGridView1.SelectedItem;

//                string sqlSelect = $"SELECT * FROM [{tableName}] WHERE 1=0";
//                SqlDataAdapter da = new SqlDataAdapter(sqlSelect, conn);
//                DataTable schemaTable = new DataTable();
//                da.Fill(schemaTable);

//                var columns = schemaTable.Columns.Cast<DataColumn>()
//                    .Where(c => !string.Equals(c.ColumnName, keyColumn, StringComparison.OrdinalIgnoreCase))
//                    .Select(c => c.ColumnName)
//                    .ToList();

//                string columnList = string.Join(",", columns.Select(c => $"[{c}]"));
//                string paramList = string.Join(",", columns.Select(c => $"@{c}"));

//                string insertSql = $"INSERT INTO [{tableName}] ({columnList}) VALUES ({paramList})";

//                using (SqlCommand cmd = new SqlCommand(insertSql, conn))
//                {
//                    foreach (string col in columns)
//                    {
//                        object value = selectedRow[col] ?? DBNull.Value;
//                        cmd.Parameters.AddWithValue($"@{col}", value);
//                    }

//                    if (conn.State != ConnectionState.Open)
//                        conn.Open();

//                    int rows = cmd.ExecuteNonQuery();
//                    conn.Close();

//                    MessageBox.Show(rows > 0 ? "复制新增成功！" : "未插入数据。");
//                    LoadData();
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"新增失败：{ex.Message}");
//                if (conn.State == ConnectionState.Open)
//                    conn.Close();
//            }
//        }

//        protected virtual void EditRecord()
//        {
//            if (dataGridView1.SelectedItem == null)
//            {
//                MessageBox.Show("请先选择要修改的行。");
//                return;
//            }

//            try
//            {
//                DataRowView selectedRow = (DataRowView)dataGridView1.SelectedItem;
//                string id = selectedRow[keyColumn].ToString();
//                // 可在此扩展你的编辑逻辑
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"修改失败：{ex.Message}");
//                if (conn.State == ConnectionState.Open)
//                    conn.Close();
//            }
//        }

//        protected virtual void DeleteRecord()
//        {
//            if (dataGridView1.SelectedItem == null)
//            {
//                MessageBox.Show("请先选择要删除的记录。");
//                return;
//            }

//            try
//            {
//                DataRowView selectedRow = (DataRowView)dataGridView1.SelectedItem;
//                string id = selectedRow[keyColumn].ToString();

//                var result = MessageBox.Show(
//                    $"确定要删除这条记录吗？",
//                    "确认删除",
//                    MessageBoxButton.YesNo,
//                    MessageBoxImage.Question);

//                if (result != MessageBoxResult.Yes) return;

//                string sql = $"DELETE FROM {tableName} WHERE {keyColumn} = @id";

//                using (SqlCommand cmd = new SqlCommand(sql, conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", id);

//                    if (conn.State != ConnectionState.Open)
//                        conn.Open();

//                    cmd.ExecuteNonQuery();
//                    conn.Close();
//                }

//                MessageBox.Show("删除成功！");
//                LoadData();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"删除失败：{ex.Message}");
//                if (conn.State == ConnectionState.Open)
//                    conn.Close();
//            }
//        }

//        // 事件绑定
//        private void btnAdd_Click(object sender, RoutedEventArgs e) => AddRecord();
//        private void btnEdit_Click(object sender, RoutedEventArgs e) => EditRecord();
//        private void btnDelete_Click(object sender, RoutedEventArgs e) => DeleteRecord();
//        private void btnRefresh_Click(object sender, RoutedEventArgs e) => LoadData();




//        public void Dispose()
//        {
//            if (!_disposed)
//            {
//                // 只清理关键资源
//                if (dataGridView1?.ItemsSource is IDisposable disposable)
//                    disposable.Dispose();

//                _disposed = true;
//            }
//            GC.SuppressFinalize(this);
//        }

//        private void BasePage_Unloaded(object sender, RoutedEventArgs e)
//        {
//            // 简单清理最重要的资源
//            if (dataGridView1?.ItemsSource is DataView dataView)
//            {
//                dataView.Dispose();//员工闲着没事干按刷新
//                dataGridView1.ItemsSource = null;
//            }

//            conn?.Dispose();//每天50人一天两次，一年9GB内存
//            conn = null;
//        }
//    }
//}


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
    public partial class BasePage : Page, IDisposable
    {
        private bool _disposed = false;
        protected string connectionString = AppContext.ConnectionString;
        protected SqlConnection conn;

        protected DataGrid dataGridView1;
        protected TextBlock statusText;
        protected TextBlock titleText;

        protected virtual string tableName => "船舶";
        protected virtual string keyColumn => "ShipID";

        public BasePage()
        {
            InitializeComponents();
            LoadFromTxt();
            Loaded += BasePage_Loaded;
            Unloaded += BasePage_Unloaded;
            dataGridView1.AutoGeneratingColumn += DataGridView1_AutoGeneratingColumn;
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
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // ======= 顶部标题 =======
            titleText = new TextBlock
            {
                Text = "基础数据管理",
                FontSize = 20,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.DimGray,
                Margin = new Thickness(0, 0, 0, 15)
            };
            Grid.SetRow(titleText, 0);
            grid.Children.Add(titleText);

            // ======= 中间内容区 =======
            var contentGrid = new Grid();
            Grid.SetRow(contentGrid, 1);
            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });

            //// ======= DataGrid =======
            //dataGridView1 = new DataGrid
            //{
            //    AutoGenerateColumns = true,
            //    CanUserAddRows = false,
            //    CanUserDeleteRows = false,
            //    SelectionMode = DataGridSelectionMode.Single,
            //    IsReadOnly = true,
            //    GridLinesVisibility = DataGridGridLinesVisibility.None,
            //    RowBackground = Brushes.White,
            //    AlternatingRowBackground = new SolidColorBrush(Color.FromRgb(250, 250, 250)),
            //    BorderBrush = Brushes.LightGray,
            //    BorderThickness = new Thickness(1),
            //    Margin = new Thickness(0, 0, 15, 0)
            //};

            //// DataGrid 表头样式
            //dataGridView1.ColumnHeaderHeight = 32;
            //dataGridView1.HeadersVisibility = DataGridHeadersVisibility.All;
            //dataGridView1.FontSize = 14;
            //dataGridView1.RowHeight = 30;
            //dataGridView1.Foreground = Brushes.Black;

            //// 鼠标悬停高亮
            //var hoverBrush = new SolidColorBrush(Color.FromRgb(230, 240, 250));
            //dataGridView1.MouseMove += (s, e) =>
            //{
            //    var row = e.OriginalSource as DataGridRow;
            //    if (row != null) row.Background = hoverBrush;
            //};

            //Grid.SetColumn(dataGridView1, 0);
            //contentGrid.Children.Add(dataGridView1);

            //// ======= 按钮区 =======
            //var buttonPanel = new StackPanel
            //{
            //    Orientation = Orientation.Vertical,
            //    VerticalAlignment = VerticalAlignment.Top,
            //    HorizontalAlignment = HorizontalAlignment.Stretch,
            //    Margin = new Thickness(10, 0, 0, 0)
            //};
            //Grid.SetColumn(buttonPanel, 1);

            //buttonPanel.Children.Add(CreateStyledButton("增加", btnAdd_Click));
            //buttonPanel.Children.Add(CreateStyledButton("删除", btnDelete_Click));
            //buttonPanel.Children.Add(CreateStyledButton("修改", btnEdit_Click));
            //buttonPanel.Children.Add(CreateStyledButton("刷新", btnRefresh_Click));

            //contentGrid.Children.Add(buttonPanel);
            //grid.Children.Add(contentGrid);


            
            dataGridView1 = new DataGrid
            {
                AutoGenerateColumns = true,
                CanUserAddRows = false,
                CanUserDeleteRows = false,
                SelectionMode = DataGridSelectionMode.Single,
                IsReadOnly = true,
                GridLinesVisibility = DataGridGridLinesVisibility.All,  // 显示所有网格线
                HorizontalGridLinesBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                VerticalGridLinesBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                RowBackground = new SolidColorBrush(Colors.White),
                AlternatingRowBackground = new SolidColorBrush(Color.FromRgb(247, 249, 251)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 15, 0),
                FontSize = 14,
                Foreground = Brushes.Black,
                RowHeight = 30,
                ColumnHeaderHeight = 34,
                HeadersVisibility = DataGridHeadersVisibility.All,
                //HorizontalGridLinesBrush = Brushes.Transparent,
                //VerticalGridLinesBrush = Brushes.Transparent
            };

            // 优化列头样式
            dataGridView1.ColumnHeaderStyle = new Style(typeof(DataGridColumnHeader))
            {
                Setters =
    {
        new Setter(Control.BackgroundProperty, new SolidColorBrush(Color.FromRgb(59,130,246))), // 蓝色主题
        new Setter(Control.ForegroundProperty, Brushes.White),
        new Setter(Control.FontWeightProperty, FontWeights.Bold),
        new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center),
        new Setter(Control.PaddingProperty, new Thickness(8,4,8,4)),
        new Setter(Control.BorderThicknessProperty, new Thickness(0))
    }
            };

            // 优化行样式（选中、高亮、圆角）
            var rowStyle = new Style(typeof(DataGridRow));
            rowStyle.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0)));
            rowStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(2)));
            rowStyle.Setters.Add(new Setter(Control.SnapsToDevicePixelsProperty, true));
            rowStyle.Setters.Add(new Setter(Control.EffectProperty, new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = Colors.Black,
                Direction = 270,
                ShadowDepth = 0,
                BlurRadius = 2,
                Opacity = 0.1
            }));

            // 悬停高亮
            var hoverTrigger = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hoverTrigger.Setters.Add(new Setter(Control.BackgroundProperty, new SolidColorBrush(Color.FromRgb(232, 241, 255))));
            rowStyle.Triggers.Add(hoverTrigger);

            // 选中行高亮
            var selectedTrigger = new Trigger { Property = DataGridRow.IsSelectedProperty, Value = true };
            selectedTrigger.Setters.Add(new Setter(Control.BackgroundProperty, new SolidColorBrush(Color.FromRgb(59, 130, 246))));
            selectedTrigger.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.White));
            rowStyle.Triggers.Add(selectedTrigger);

            dataGridView1.RowStyle = rowStyle;

            // 将 DataGrid 放入主布局
            Grid.SetColumn(dataGridView1, 0);
            contentGrid.Children.Add(dataGridView1);

            // ======= 按钮区 =======
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Vertical,
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Margin = new Thickness(10, 0, 0, 0)
            };
            Grid.SetColumn(buttonPanel, 1);
            buttonPanel.Children.Add(CreateStyledButton("数据分析", btnAnalysis_Click));
            buttonPanel.Children.Add(CreateStyledButton("增加", btnAdd_Click));
            buttonPanel.Children.Add(CreateStyledButton("删除", btnDelete_Click));
            buttonPanel.Children.Add(CreateStyledButton("修改", btnEdit_Click));
            buttonPanel.Children.Add(CreateStyledButton("刷新", btnRefresh_Click));

            contentGrid.Children.Add(buttonPanel);
            grid.Children.Add(contentGrid);

            // ======= 底部状态栏 =======
            var statusBar = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(240, 242, 245)),
                Padding = new Thickness(8),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1, 1, 1, 1)
            };
            Grid.SetRow(statusBar, 2);

            statusText = new TextBlock
            {
                Text = "就绪",
                Foreground = Brushes.Gray,
                VerticalAlignment = VerticalAlignment.Center
            };
            statusBar.Child = statusText;

            grid.Children.Add(statusBar);
            this.Content = grid;
        }

        private Button CreateStyledButton(string content, RoutedEventHandler clickHandler)
        {
            var button = new Button
            {
                Content = content,
                Height = 35,
                Margin = new Thickness(0, 6, 0, 0),
                Background = new SolidColorBrush(Color.FromRgb(66, 133, 244)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            // 圆角与动画
            button.Template = CreateRoundedButtonTemplate();
            button.Click += clickHandler;
            return button;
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

            // 鼠标悬停颜色动画
            var trigger = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            var colorAnimation = new ColorAnimation
            {
                To = Color.FromRgb(30, 90, 200),
                Duration = new Duration(TimeSpan.FromMilliseconds(150))
            };
            var brush = new SolidColorBrush(Color.FromRgb(66, 133, 244));
            borderFactory.SetValue(Border.BackgroundProperty, brush);
            trigger.EnterActions.Add(new BeginStoryboard
            {
                Storyboard = new Storyboard()
            });
            template.Triggers.Add(trigger);

            return template;
        }

        // ======= 事件 =======
        private void BasePage_Loaded(object sender, RoutedEventArgs e)
        {
            if (conn == null)
                conn = new SqlConnection(connectionString);
            // 测试连接
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                // 连接成功，现在加载数据
                LoadData();

                // 关闭连接，LoadData 中会重新打开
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

        //其他逻辑（Add/Edit/Delete）不变
        protected virtual void AddRecord()
        {
            if (dataGridView1.SelectedItem == null)
            {
                MessageBox.Show("请先选择要复制的行。");
                return;
            }

            try
            {
                DataRowView selectedRow = (DataRowView)dataGridView1.SelectedItem;

                string sqlSelect = $"SELECT * FROM [{tableName}] WHERE 1=0";
                SqlDataAdapter da = new SqlDataAdapter(sqlSelect, conn);
                DataTable schemaTable = new DataTable();
                da.Fill(schemaTable);

                var columns = schemaTable.Columns.Cast<DataColumn>()
                    .Where(c => !string.Equals(c.ColumnName, keyColumn, StringComparison.OrdinalIgnoreCase))
                    .Select(c => c.ColumnName)
                    .ToList();

                string columnList = string.Join(",", columns.Select(c => $"[{c}]"));
                string paramList = string.Join(",", columns.Select(c => $"@{c}"));

                string insertSql = $"INSERT INTO [{tableName}] ({columnList}) VALUES ({paramList})";

                using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                {
                    foreach (string col in columns)
                    {
                        object value = selectedRow[col] ?? DBNull.Value;
                        cmd.Parameters.AddWithValue($"@{col}", value);
                    }

                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show(rows > 0 ? "复制新增成功！" : "未插入数据。");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"新增失败：{ex.Message}");
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        protected virtual void EditRecord()
        {
            if (dataGridView1.SelectedItem == null)
            {
                MessageBox.Show("请先选择要修改的行。");
                return;
            }

            try
            {
                DataRowView selectedRow = (DataRowView)dataGridView1.SelectedItem;
                string id = selectedRow[keyColumn].ToString();

                // 弹出一个简单的编辑窗口
                Window editWindow = new Window
                {
                    Title = $"编辑记录 - {tableName}",
                    Width = 400,
                    Height = 400,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = Application.Current.MainWindow
                };

                // 创建表单布局
                var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
                var formPanel = new StackPanel { Margin = new Thickness(15) };
                scroll.Content = formPanel;

                // 动态生成 TextBox（除主键列外）
                var editors = new System.Collections.Generic.Dictionary<string, TextBox>();
                foreach (DataColumn col in ((DataView)dataGridView1.ItemsSource).Table.Columns)
                {
                    if (string.Equals(col.ColumnName, keyColumn, StringComparison.OrdinalIgnoreCase))
                        continue;

                    formPanel.Children.Add(new TextBlock
                    {
                        Text = col.ColumnName,
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(0, 5, 0, 2)
                    });

                    var tb = new TextBox
                    {
                        Text = selectedRow[col.ColumnName]?.ToString(),
                        Margin = new Thickness(0, 0, 0, 10)
                    };
                    editors[col.ColumnName] = tb;
                    formPanel.Children.Add(tb);
                }

                // 按钮栏
                var btnPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
                var btnSave = new Button { Content = "保存", Width = 80, Margin = new Thickness(10) };
                var btnCancel = new Button { Content = "取消", Width = 80, Margin = new Thickness(10) };
                btnPanel.Children.Add(btnSave);
                btnPanel.Children.Add(btnCancel);
                formPanel.Children.Add(btnPanel);

                editWindow.Content = scroll;

                // 点击保存按钮事件
                btnSave.Click += (s, e) =>
                {
                    try
                    {
                        string setClause = string.Join(",", editors.Keys.Select(c => $"[{c}] = @{c}"));
                        string sql = $"UPDATE [{tableName}] SET {setClause} WHERE [{keyColumn}] = @{keyColumn}";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            foreach (var kvp in editors)
                            {
                                cmd.Parameters.AddWithValue($"@{kvp.Key}", (object)kvp.Value.Text ?? DBNull.Value);
                            }
                            cmd.Parameters.AddWithValue($"@{keyColumn}", id);

                            if (conn.State != ConnectionState.Open)
                                conn.Open();

                            int affected = cmd.ExecuteNonQuery();
                            conn.Close();

                            MessageBox.Show(affected > 0 ? "修改成功！" : "未修改任何数据。");
                            LoadData();
                            editWindow.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"保存失败：{ex.Message}");
                        if (conn.State == ConnectionState.Open)
                            conn.Close();
                    }
                };

                btnCancel.Click += (s, e) => editWindow.Close();

                // 显示窗口
                editWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"编辑失败：{ex.Message}");
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }


        protected virtual void DeleteRecord()
        {
            if (dataGridView1.SelectedItem == null)
            {
                MessageBox.Show("请先选择要删除的记录。");
                return;
            }

            try
            {
                DataRowView selectedRow = (DataRowView)dataGridView1.SelectedItem;
                string id = selectedRow[keyColumn].ToString();

                var result = MessageBox.Show(
                    $"确定要删除这条记录吗？",
                    "确认删除",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes) return;

                string sql = $"DELETE FROM {tableName} WHERE {keyColumn} = @id";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("删除成功！");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除失败：{ex.Message}");
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e) => AddRecord();
        private void btnEdit_Click(object sender, RoutedEventArgs e) => EditRecord();
        private void btnDelete_Click(object sender, RoutedEventArgs e) => DeleteRecord();
        private void btnRefresh_Click(object sender, RoutedEventArgs e) => LoadData();

        private void btnAnalysis_Click(object sender, RoutedEventArgs e)
        {
            // 导航到数据分析页面（这里以港口效率分析为例）
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.MainFrame.Navigate(new PortEfficiencyAnalysis());
                mainWindow.UpdateStatus("已进入数据分析页面");
            }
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

        private void BasePage_Unloaded(object sender, RoutedEventArgs e)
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
