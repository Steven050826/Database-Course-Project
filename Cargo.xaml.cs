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
    /// Cargo.xaml 的交互逻辑
    /// </summary>
    public partial class Cargo : BasePage
    {
        public Cargo()
        {
            this.Title = "货物管理";
            this.titleText.Text = "货物管理";
        }

        protected override string tableName => "货物";
        protected override string keyColumn => "CargoID";

        protected override void LoadData()
        {
            base.LoadData();
            // 可以在这里添加货物管理特有的逻辑
        }
    }
}