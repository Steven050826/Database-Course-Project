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
    /// Port.xaml 的交互逻辑
    /// </summary>
    public partial class Port : BasePage
    {
        public Port()
        {
            
            this.Title = "港口";
            this.titleText.Text = "港口";
        }


        protected override string tableName => "港口";
        protected override string keyColumn => "PortID";
        

        // 如果需要，可以重写特定方法
        protected override void LoadData()
        {
            base.LoadData(); // 调用基类实现
                             // 可以在这里添加船舶管理特有的逻辑
        }

    }
}

//namespace WpfApp1
//{
//    public partial class Port : BasePage  // 确保继承自 BasePage
//    {
//        public Port()
//        {
//            InitializeComponent();

//            // 设置特定的表和主键
//            this.tableName = "港口表名";  // 替换为实际的表名
//            this.keyColumn = "PortID";    // 替换为实际的主键列名
//        }
//    }
//}