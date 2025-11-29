using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public partial class PortWindow : BaseManageWindow
    {
        protected override string TableName => "港口";
        protected override string KeyColumn => "PortID";

        public PortWindow()
        {
            InitializeComponent();
        }
    }
}
