using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.IO;
namespace WpfApp1.Pages
{
    public partial class BasePage 
    {

        private void DataGridView1_AutoGeneratingColumn(object? sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (columnNameMap.TryGetValue(e.PropertyName, out string displayName))
            {
                e.Column.Header = displayName;
            }
            else
            {
                // 若没有匹配中文名，可智能格式化，如驼峰转中文
                e.Column.Header = AutoFormatColumnName(e.PropertyName);
            }
        }

        private string AutoFormatColumnName(string english)
        {
            // 例：ShipVisitTime → "Ship Visit Time"
            var result = System.Text.RegularExpressions.Regex.Replace(english, "([a-z])([A-Z])", "$1 $2");
            return result; // 可在此接 AI 翻译接口进一步翻译为中文
        }

        /// <summary>
        /// 数据字典全字段中英对照表
        /// 覆盖：用户、货物、塔吊、船舶、到港、港口、码头、泊位、任务、调度、算法及联系属性
        /// </summary>
        
            public static readonly Dictionary<string, string> columnNameMap = LoadFromTxt();

            private static Dictionary<string, string> LoadFromTxt()
            {
                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ColumnMap.txt");
            foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var kv = line.Split('=', 2);
                    if (kv.Length == 2)
                        dict[kv[0].Trim()] = kv[1].Trim();
                }
                return dict;
            }
        
    }
}
