using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class DataAnalysis : Window
    {
        public DataAnalysis()
        {
            InitializeComponent();
            SetupCharts();
        }

        private void SetupCharts()
        {
            // 图1：吞吐量趋势（折线图）
            var lineCanvas = CreateLineChart(new double[] { 30, 50, 80, 40, 90 }, Brushes.DodgerBlue, "月度货物吞吐量趋势");
            Grid.SetRow(lineCanvas, 0);
            Grid.SetColumn(lineCanvas, 0);
            ChartGrid.Children.Add(lineCanvas);

            // 图2：货物类型占比（饼图）
            var pieCanvas = CreatePieChart(new double[] { 40, 25, 35 }, new string[] { "煤炭", "铁矿", "集装箱" });
            Grid.SetRow(pieCanvas, 0);
            Grid.SetColumn(pieCanvas, 1);
            ChartGrid.Children.Add(pieCanvas);

            // 图3：塔吊效率（柱状图）
            var columnCanvas = CreateColumnChart(new double[] { 10, 14, 9, 20 }, Brushes.MediumSeaGreen, "塔吊作业时长对比");
            Grid.SetRow(columnCanvas, 1);
            Grid.SetColumn(columnCanvas, 0);
            ChartGrid.Children.Add(columnCanvas);

            // 图4：作业时段分布（折线图）
            var hourCanvas = CreateLineChart(new double[] { 5, 15, 40, 10, 3 }, Brushes.OrangeRed, "作业时段分布");
            Grid.SetRow(hourCanvas, 1);
            Grid.SetColumn(hourCanvas, 1);
            ChartGrid.Children.Add(hourCanvas);
        }

        private Canvas CreateLineChart(double[] values, Brush color, string title)
        {
            double width = 400, height = 250;
            double marginTop = 30, marginLeft = 40;

            var canvas = new Canvas { Width = width, Height = height, Background = Brushes.White, Margin = new Thickness(5) };

            // 标题
            var titleText = new TextBlock
            {
                Text = title,
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(5)
            };
            canvas.Children.Add(titleText);
            Canvas.SetTop(titleText, 5);
            Canvas.SetLeft(titleText, 5);

            double maxVal = 0;
            foreach (var v in values) if (v > maxVal) maxVal = v;

            // 绘制折线
            for (int i = 0; i < values.Length - 1; i++)
            {
                var line = new Line
                {
                    X1 = marginLeft + i * ((width - marginLeft - 10) / (values.Length - 1)),
                    Y1 = height - marginTop - (values[i] / maxVal) * (height - marginTop - 20),
                    X2 = marginLeft + (i + 1) * ((width - marginLeft - 10) / (values.Length - 1)),
                    Y2 = height - marginTop - (values[i + 1] / maxVal) * (height - marginTop - 20),
                    Stroke = color,
                    StrokeThickness = 2
                };
                canvas.Children.Add(line);
            }

            return canvas;
        }

        private Canvas CreateColumnChart(double[] values, Brush color, string title)
        {
            double width = 400, height = 250;
            double marginTop = 30, marginLeft = 40;

            var canvas = new Canvas { Width = width, Height = height, Background = Brushes.White, Margin = new Thickness(5) };

            var titleText = new TextBlock
            {
                Text = title,
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(5)
            };
            canvas.Children.Add(titleText);
            Canvas.SetTop(titleText, 5);
            Canvas.SetLeft(titleText, 5);

            double maxVal = 0;
            foreach (var v in values) if (v > maxVal) maxVal = v;

            double barWidth = (width - marginLeft - 20) / values.Length - 10;
            for (int i = 0; i < values.Length; i++)
            {
                var rect = new Rectangle
                {
                    Width = barWidth,
                    Height = (values[i] / maxVal) * (height - marginTop - 20),
                    Fill = color,
                    RadiusX = 3,
                    RadiusY = 3
                };
                canvas.Children.Add(rect);
                Canvas.SetLeft(rect, marginLeft + i * (barWidth + 10));
                Canvas.SetTop(rect, height - marginTop - rect.Height);
            }

            return canvas;
        }

        private Canvas CreatePieChart(double[] values, string[] labels)
        {
            double width = 250, height = 250;
            double radius = Math.Min(width, height) / 2 - 20;

            var canvas = new Canvas { Width = width, Height = height, Background = Brushes.White, Margin = new Thickness(5) };

            var titleText = new TextBlock
            {
                Text = "货物类型占比",
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(5)
            };
            canvas.Children.Add(titleText);
            Canvas.SetTop(titleText, 5);
            Canvas.SetLeft(titleText, 5);

            double total = 0;
            foreach (var v in values) total += v;

            double startAngle = 0;
            Brush[] colors = { Brushes.Crimson, Brushes.DodgerBlue, Brushes.MediumSeaGreen, Brushes.Orange };

            for (int i = 0; i < values.Length; i++)
            {
                double sweep = values[i] / total * 360;

                var path = new Path
                {
                    Fill = colors[i % colors.Length],
                    Stroke = Brushes.White,
                    StrokeThickness = 1,
                    Data = new PathGeometry(new PathFigureCollection
                    {
                        new PathFigure
                        {
                            StartPoint = new Point(width/2, height/2),
                            Segments = new PathSegmentCollection
                            {
                                new LineSegment
                                {
                                    Point = new Point(width/2 + radius*Math.Cos(startAngle*Math.PI/180),
                                                      height/2 + radius*Math.Sin(startAngle*Math.PI/180))
                                },
                                new ArcSegment
                                {
                                    Point = new Point(width/2 + radius*Math.Cos((startAngle+sweep)*Math.PI/180),
                                                      height/2 + radius*Math.Sin((startAngle+sweep)*Math.PI/180)),
                                    Size = new Size(radius,radius),
                                    SweepDirection = SweepDirection.Clockwise,
                                    IsLargeArc = sweep>180
                                },
                                new LineSegment { Point = new Point(width/2, height/2) }
                            }
                        }
                    })
                };
                canvas.Children.Add(path);

                startAngle += sweep;
            }

            return canvas;
        }
    }
}
