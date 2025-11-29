//using System.Windows;
//using System.Windows.Input;

//namespace WpfApp1
//{
//    public partial class LoginWindow : Window
//    {
//        public LoginWindow()
//        {
//            InitializeComponent();

//            // 设置默认焦点到用户名输入框
//            Loaded += (s, e) => txtUsername.Focus();
//        }

//        private void BtnLogin_Click(object sender, RoutedEventArgs e)
//        {
//            AttemptLogin();
//        }

//        private void BtnCancel_Click(object sender, RoutedEventArgs e)
//        {
//            this.DialogResult = false;
//            this.Close();
//        }

//        private void TxtUsername_KeyDown(object sender, KeyEventArgs e)
//        {
//            if (e.Key == Key.Enter)
//            {
//                txtPassword.Focus();
//            }
//        }

//        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
//        {
//            if (e.Key == Key.Enter)
//            {
//                AttemptLogin();
//            }
//        }

//        private void AttemptLogin()
//        {
//            string username = txtUsername.Text.Trim();
//            string password = txtPassword.Password;

//            // 简单的验证逻辑
//            if (string.IsNullOrEmpty(username))
//            {
//                MessageBox.Show("请输入用户名！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
//                txtUsername.Focus();
//                return;
//            }

//            if (string.IsNullOrEmpty(password))
//            {
//                MessageBox.Show("请输入密码！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
//                txtPassword.Focus();
//                return;
//            }

//            // 这里应该是实际的登录验证逻辑
//            // 暂时使用简单的硬编码验证
//            if (username == "admin" && password == "123456")
//            {
//                MessageBox.Show($"登录成功！\n用户名：{username}\n记住密码：{chkRemember.IsChecked}",
//                    "成功", MessageBoxButton.OK, MessageBoxImage.Information);
//                // 这里可以跳转到主界面
//                MainWindow mainWindow = new MainWindow();
//                mainWindow.Show();

//                //this.DialogResult = true;
//                this.Close();
//                AppContext.Role=

//            }
//            else
//            {
//                MessageBox.Show("用户名或密码错误！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
//                txtPassword.Password = "";
//                txtPassword.Focus();
//            }
//        }

//        // 公开属性，用于获取登录信息
//        public string Username => txtUsername.Text.Trim();
//        public bool RememberPassword => chkRemember.IsChecked ?? false;
//    }
//}


using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace WpfApp1
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => txtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            AttemptLogin();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void TxtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                txtPassword.Focus();
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                AttemptLogin();
        }

        private void AttemptLogin()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("请输入用户名！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("请输入密码！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPassword.Focus();
                return;
            }

            // 使用数据库验证
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();

                    string sql = "SELECT * FROM 用户 WHERE Username=@username AND PasswordHash=@password";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 1)
                    {
                        // 登录成功，提取用户数据
                        DataRow row = dt.Rows[0];

                        // 赋值 AppContext.User（假设它是一个自定义的类）
                        AppContext.User = new AppContext.UserInfo
                        {
                            UserID = Convert.ToInt32(row["UserID"]),
                            Username = row["Username"].ToString(),
                            Role = row["Role"].ToString(),
                            Email = row["Email"].ToString(),
                            Phone = row["Phone"].ToString(),
                            // 其他字段根据需要继续添加
                        };

                        AppContext.Role = AppContext.User.Role;

                        MessageBox.Show($"登录成功！\n用户名：{username}\n角色：{AppContext.Role}\n记住密码：{chkRemember.IsChecked}",
                            "成功", MessageBoxButton.OK, MessageBoxImage.Information);

                        MainWindow mainWindow = new MainWindow();
                        mainWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("用户名或密码错误！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        txtPassword.Password = "";
                        txtPassword.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据库连接或查询失败：" + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public string Username => txtUsername.Text.Trim();
        public bool RememberPassword => chkRemember.IsChecked ?? false;
    }
}
