using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL_QLKhachSan
{
    class DBConnect
    {
        string chuoiKN;
        public SqlConnection conn;

        public DBConnect()
        {
            chuoiKN = ConfigurationManager.ConnectionStrings["cnn"].ConnectionString;
            conn = new SqlConnection(chuoiKN);
        }
    }
}
