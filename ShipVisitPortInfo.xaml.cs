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
    /// ShipVisitPort.xaml 的交互逻辑
    /// </summary>
    public partial class ShipVisitPortInfo : BasePage
    {
        public ShipVisitPortInfo()
        {
            this.Title = "船舶到港信息";
            this.titleText.Text = "船舶到港信息";
        }

        protected override string tableName => "船舶到港信息";
        protected override string keyColumn => "VisitedID";

        protected override void LoadData()
        {
            base.LoadData(); // 调用基类实现
                             // 可以在这里添加船舶管理特有的逻辑
        }
    }
}
