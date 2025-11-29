// BaseManagePage.cs
using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using Microsoft.Data.SqlClient;

namespace WpfApp1.Pages
{
    public  partial class BasePage : Page
    {
        protected string connectionString = AppContext.ConnectionString;
        protected SqlConnection conn;
       // protected DataGrid dataGridView1;
        protected TextBlock statusText;

        protected virtual string tableName => "船舶";
        protected virtual string keyColumn => "ShipID";

        public BasePage()
        {
            InitializeComponents();
            Loaded += BaseManagePage_Loaded;
        }

        private void InitializeComponents()
        {
            // 创建页面布局
            var grid = new Grid();
            grid.Margin = new Thickness(10);

            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // 标题
            var titleText = new TextBlock();
            titleText.Text = "基础数据管理";
            titleText.FontSize = 16;
            titleText.FontWeight = FontWeights.Bold;
            titleText.Margin = new Thickness(0, 0, 0, 10);
            Grid.SetRow(titleText, 0);
            grid.Children.Add(titleText);

            // 内容区域
            var contentGrid = new Grid();
            Grid.SetRow(contentGrid, 1);

            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });

            // DataGrid
            dataGridView1 = new DataGrid();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.CanUserAddRows = true;
            dataGridView1.CanUserDeleteRows = false;
            dataGridView1.SelectionMode = DataGridSelectionMode.Single; ;//按行选
            dataGridView1.IsReadOnly = false;
            dataGridView1.Margin = new Thickness(0, 0, 10, 0);
            Grid.SetColumn(dataGridView1, 0);
            contentGrid.Children.Add(dataGridView1);

            // 按钮面板
            var buttonPanel = new StackPanel();
            buttonPanel.Orientation = Orientation.Vertical;
            buttonPanel.VerticalAlignment = VerticalAlignment.Top;
            buttonPanel.HorizontalAlignment = HorizontalAlignment.Right;
            buttonPanel.Width = 100;
            buttonPanel.Margin = new Thickness(10, 0, 0, 0);
            Grid.SetColumn(buttonPanel, 1);
            contentGrid.Children.Add(buttonPanel);

            // 按钮
            var btnAdd = CreateButton("增加", btnAdd_Click);
            var btnDelete = CreateButton("删除", btnDelete_Click);
            var btnEdit = CreateButton("修改", btnEdit_Click);
            var btnRefresh = CreateButton("刷新", btnRefresh_Click);

            buttonPanel.Children.Add(btnAdd);
            buttonPanel.Children.Add(btnDelete);
            buttonPanel.Children.Add(btnEdit);
            buttonPanel.Children.Add(btnRefresh);

            grid.Children.Add(contentGrid);

            // 状态栏
            var statusBar = new StatusBar();
            Grid.SetRow(statusBar, 2);
            grid.Children.Add(statusBar);

            var statusItem = new StatusBarItem();
            statusText = new TextBlock();
            statusText.Text = "就绪";
            statusItem.Content = statusText;
            statusBar.Items.Add(statusItem);

            this.Content = grid;
        }

        private Button CreateButton(string content, RoutedEventHandler clickHandler)
        {
            var button = new Button();
            button.Content = content;
            button.Margin = new Thickness(0, 5, 0, 5);     // left, top, right, bottom
            button.Padding = new Thickness(10, 5, 10, 5);  // left, top, right, bottom
            button.Click += clickHandler;  // 正确的事件绑定方式
            return button;
        }

        private void BaseManagePage_Loaded(object sender, RoutedEventArgs e)
        {
            conn = new SqlConnection(connectionString);
            LoadData();
        }

        protected virtual void LoadData()
        {
            try
            {
                string sql = $"SELECT * FROM {tableName}";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.ItemsSource = dt.DefaultView;
                statusText.Text = $"加载成功，共 {dt.Rows.Count} 条记录";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败：{ex.Message}");
                statusText.Text = "加载失败";
            }
        }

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

                // 使用 WPF 的方式替代 InputBox
                //var inputDialog = new InputDialog("请输入要修改的列名：", "编辑记录");
                //if (inputDialog.ShowDialog() == true)
                //{
                //    string columnName = inputDialog.Answer;
                //    if (string.IsNullOrEmpty(columnName)) return;

                //    string oldValue = selectedRow[columnName]?.ToString() ?? "";

                //    var valueDialog = new InputDialog($"修改 {columnName}：", "编辑记录", oldValue);
                //    if (valueDialog.ShowDialog() == true)
                //    {
                //        string newValue = valueDialog.Answer;
                //        if (string.IsNullOrEmpty(newValue)) return;

                //        string sql = $"UPDATE [{tableName}] SET [{columnName}] = @value WHERE {keyColumn} = @id";

                //        using (SqlCommand cmd = new SqlCommand(sql, conn))
                //        {
                //            cmd.Parameters.AddWithValue("@value", newValue);
                //            cmd.Parameters.AddWithValue("@id", id);

                //            if (conn.State != ConnectionState.Open)
                //                conn.Open();

                //            int rows = cmd.ExecuteNonQuery();
                //            conn.Close();

                //            if (rows > 0)
                //                MessageBox.Show("修改成功！");
                //            else
                //                MessageBox.Show("修改失败或数据未变化。");
                //        }

                 //      LoadData();
                //   }
               // }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"修改失败：{ex.Message}");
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

        // 事件处理方法
        private void btnAdd_Click(object sender, RoutedEventArgs e) => AddRecord();
        private void btnEdit_Click(object sender, RoutedEventArgs e) => EditRecord();
        private void btnDelete_Click(object sender, RoutedEventArgs e) => DeleteRecord();
        private void btnRefresh_Click(object sender, RoutedEventArgs e) => LoadData();




    }
}