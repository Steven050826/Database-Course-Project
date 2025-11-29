using System;
using System.Data;

namespace WpfApp1
{
    public static class AnalysisDAL
    {
        public static DataTable GetMonthlyThroughput()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Month");
            dt.Columns.Add("TotalTonnage", typeof(double));
            dt.Rows.Add("2025-06", 8200);
            dt.Rows.Add("2025-07", 9300);
            dt.Rows.Add("2025-08", 8700);
            dt.Rows.Add("2025-09", 10200);
            dt.Rows.Add("2025-10", 11500);
            return dt;
        }

        public static DataTable GetCargoTypeRatio()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("CargoType");
            dt.Columns.Add("TotalWeight", typeof(double));
            dt.Rows.Add("煤炭", 3500);
            dt.Rows.Add("矿石", 4200);
            dt.Rows.Add("集装箱", 2600);
            dt.Rows.Add("粮食", 1900);
            return dt;
        }

        public static DataTable GetCraneEfficiency()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("CraneID");
            dt.Columns.Add("WorkHours", typeof(double));
            dt.Rows.Add("T1", 35);
            dt.Rows.Add("T2", 28);
            dt.Rows.Add("T3", 42);
            dt.Rows.Add("T4", 38);
            return dt;
        }

        public static DataTable GetHourDistribution()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Hour");
            dt.Columns.Add("OperationCount", typeof(int));
            for (int i = 0; i < 24; i++)
                dt.Rows.Add(i, new Random().Next(5, 20));
            return dt;
        }
    }
}
