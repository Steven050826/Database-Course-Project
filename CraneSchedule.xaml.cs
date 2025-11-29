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
    /// CraneSchedule.xaml 的交互逻辑
    /// </summary>
    public partial class CraneSchedule : BasePage
    {
        public CraneSchedule()
        {
            this.Title = "塔吊调度作业";
            this.titleText.Text = "塔吊调度作业";
        }

        protected override string tableName => "塔吊调度作业";
        protected override string keyColumn => "ScheduleID";

        protected override void LoadData()
        {
            base.LoadData();
            // 可以在这里添加塔吊调度作业特有的逻辑
        }
    }
}