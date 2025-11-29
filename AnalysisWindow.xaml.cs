using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;

namespace WpfApp1
{
    public partial class AnalysisWindow : Window
    {
        public ISeries[] ThroughputSeries { get; set; }
        public Axis[] ThroughputXAxis { get; set; }
        public Axis[] ThroughputYAxis { get; set; }

        public ISeries[] CargoTypeSeries { get; set; }

        public ISeries[] CraneSeries { get; set; }
        public Axis[] CraneXAxis { get; set; }
        public Axis[] CraneYAxis { get; set; }

        public ISeries[] HourSeries { get; set; }
        public Axis[] HourXAxis { get; set; }
        public Axis[] HourYAxis { get; set; }

        public AnalysisWindow()
        {
            InitializeComponent();
            DataContext = this;

            dpStart.SelectedDate = DateTime.Now.AddMonths(-1);
            dpEnd.SelectedDate = DateTime.Now;
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            DateTime start = dpStart.SelectedDate ?? DateTime.Now.AddMonths(-1);
            DateTime end = dpEnd.SelectedDate ?? DateTime.Now;

            // 模拟数据查询（可替换为 AnalysisDAL 查询数据库）
            var dtThroughput = AnalysisDAL.GetMonthlyThroughput();
            var dtCargo = AnalysisDAL.GetCargoTypeRatio();
            var dtCrane = AnalysisDAL.GetCraneEfficiency();
            var dtHour = AnalysisDAL.GetHourDistribution();

            // 1️⃣ 吞吐量折线图
            ThroughputSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name = "总吞吐量(吨)",
                    Values = dtThroughput.AsEnumerable().Select(r => Convert.ToDouble(r["TotalTonnage"])).ToArray()
                }
            };
            ThroughputXAxis = new[] { new Axis { Labels = dtThroughput.AsEnumerable().Select(r => r["Month"].ToString()).ToArray() } };
            ThroughputYAxis = new[] { new Axis { Name = "吨" } };

            // 2️⃣ 货物类型占比饼图
            CargoTypeSeries = dtCargo.AsEnumerable().Select(r =>
                new PieSeries<double>
                {
                    Name = r["CargoType"].ToString(),
                    Values = new[] { Convert.ToDouble(r["TotalWeight"]) },
                    DataLabelsSize = 12
                }).ToArray();

            // 3️⃣ 塔吊效率柱状图
            CraneSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "作业小时",
                    Values = dtCrane.AsEnumerable().Select(r => Convert.ToDouble(r["WorkHours"])).ToArray()
                }
            };
            CraneXAxis = new[] { new Axis { Labels = dtCrane.AsEnumerable().Select(r => r["CraneID"].ToString()).ToArray() } };
            CraneYAxis = new[] { new Axis { Name = "小时" } };

            // 4️⃣ 作业时段分布
            HourSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "作业次数",
                    Values = dtHour.AsEnumerable().Select(r => Convert.ToDouble(r["OperationCount"])).ToArray()
                }
            };
            HourXAxis = new[] { new Axis { Labels = dtHour.AsEnumerable().Select(r => r["Hour"].ToString() + "时").ToArray() } };
            HourYAxis = new[] { new Axis { Name = "次数" } };

            // 绑定更新
            DataContext = null;
            DataContext = this;

            // 显示详细数据
            dataGrid.ItemsSource = dtThroughput.DefaultView;
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("此处可扩展为导出 Excel 或 PDF 报表功能。");
        }
    }
}


