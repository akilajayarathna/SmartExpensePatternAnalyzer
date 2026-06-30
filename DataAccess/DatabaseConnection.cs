using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.DataAccess
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString =
            "Server=DESKTOP-B75U07Q;Database=SmartExpenseDB;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

    }
}
