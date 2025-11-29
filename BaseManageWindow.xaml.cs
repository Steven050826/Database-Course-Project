using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Threading;
using Microsoft.Data.SqlClient;
using MessageBox = System.Windows.Forms.MessageBox;

namespace WpfApp1
{
    public partial class BaseManageWindow : Window
    {
        private string connectionString = AppContext.ConnectionString;
        protected SqlConnection conn;
        private DataTable dataTable;
        protected virtual string tableName => "船舶";
        protected virtual string keyColumn => "ShipID";

        public BaseManageWindow()
        {
            InitializeComponent();
            Loaded += BaseManageWindow_Loaded;
        }

        private void BaseManageWindow_Loaded(object sender, RoutedEventArgs e)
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
                //SetOldRowsReadOnly();
                statusText.Text = $"加载成功，共 {dt.Rows.Count} 条记录";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败：{ex.Message}");
                statusText.Text = "加载失败";
            }
        }
        //private void SetOldRowsReadOnly()
        //{
        //    Dispatcher.BeginInvoke(() =>
        //    {
        //        foreach (var item in dataGridView1.Items)
        //        {
        //            if (item is DataRowView drv)               // 真实数据行
        //            {
        //                var row = (DataGridRow)dataGridView1.ItemContainerGenerator.ContainerFromItem(drv);
        //                if (row != null)
        //                {
        //                    // 关键：只关单元格，不关行
        //                    row.IsEnabled = true;              // 行必须启用，否则选不中
        //                    foreach (DataGridColumn col in dataGridView1.Columns)
        //                    {
        //                        var cell = col.GetCellContent(row)?.Parent as DataGridCell;
        //                        if (cell != null) cell.IsEnabled = false;
        //                    }
        //                }
        //            }
        //        }
        //    }, DispatcherPriority.Render);
        //}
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

                // 简化版：弹出对话框输入列名和新值
                string columnName = Microsoft.VisualBasic.Interaction.InputBox(
                    "请输入要修改的列名：", "编辑记录", "");

                if (string.IsNullOrEmpty(columnName)) return;

                string oldValue = selectedRow[columnName]?.ToString() ?? "";
                string newValue = Microsoft.VisualBasic.Interaction.InputBox(
                    $"修改 {columnName}：", "编辑记录", oldValue);

                if (string.IsNullOrEmpty(newValue)) return;

                string sql = $"UPDATE [{tableName}] SET [{columnName}] = @value WHERE {keyColumn} = @id";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@value", newValue);
                    cmd.Parameters.AddWithValue("@id", id);

                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                        MessageBox.Show("修改成功！");
                    else
                        MessageBox.Show("修改失败或数据未变化。");
                }

                LoadData();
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

                MessageBoxResult result = System.Windows.MessageBox.Show(
    "消息内容",
    "标题",
    System.Windows.MessageBoxButton.YesNo);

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