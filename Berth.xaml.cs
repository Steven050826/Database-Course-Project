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

namespace WpfApp1.Pages
{
    /// <summary>
    /// Berth.xaml 的交互逻辑
    /// </summary>
    public partial class Berth : BasePage
    {
        public Berth()
        {
            this.Title = "泊位管理";
            this.titleText.Text = "泊位管理";
        }

        protected override string tableName => "泊位";
        protected override string keyColumn => "BerthID";

        protected override void LoadData()
        {
            base.LoadData();
            // 可以在这里添加泊位管理特有的逻辑
        }
    }
}
