using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace РИАТ_бд.DataAccess
{
        public static class Db
        {
            public static SqlConnection GetConnection()
            {
                string connStr = ConfigurationManager.ConnectionStrings["SocialProtectionDB"].ConnectionString;
                return new SqlConnection(connStr);
            }

            // Универсальный метод для получения таблицы
            public static DataTable GetDataTable(string query, SqlParameter[] parameters = null)
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
        }
    }
