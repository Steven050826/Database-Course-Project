using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.Pages;

namespace WpfApp1.Pages
{
    /// <summary>
    /// User.xaml 的交互逻辑
    /// </summary>
    public partial class User : BasePage
    {
        public User()
        {
            this.Title = "用户管理";
            this.titleText.Text = "用户管理";
        }

        protected override string tableName => "用户";  // 替换为实际的表名
        protected override string keyColumn => "UserID";    // 替换为实际的主键列名

        protected override void LoadData()
        {
            base.LoadData();
            // 可以在这里添加用户管理特有的逻辑
        }
    }
}