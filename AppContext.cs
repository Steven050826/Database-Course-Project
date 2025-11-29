using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    //internal class AppContext
    //{
    //}

    public static class AppContext//跨页面传参变量都写这里
    {
        private static string connectionString =
            "server=127.0.0.1;uid=sa;pwd=123456;database=PortCraneManagement;Encrypt=True;TrustServerCertificate=True;" +
            "Pooling=true;" +
            "Max Pool Size=100;" +//不知道多少员工
            "Min Pool Size=1;" +
            "Connection Lifetime=300;" +//五分钟回收
            "Connection Timeout=15;";//超时
            
            /*127.0.0.1是本地回环，别改。uid建议用sa，pwd用自己的
              C#高版本需要签名证书，测试阶段先用
              Encrypt=True → 启用加密
              TrustServerCertificate = True → 信任服务器证书，即使证书未被信任颁发机构签发*/

        //有什么需要跨表共享就添加什么
        public static  string ConnectionString { get => connectionString; private set => connectionString = value; }
        public static string Role;
        public static UserInfo User;


        public class UserInfo
        {
            public int UserID { get; set; }
            public string Username { get; set; }
            public string Role { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            // 其他字段：如 RegisterDate, Status 等
        }

    }



}