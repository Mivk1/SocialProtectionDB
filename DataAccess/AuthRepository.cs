using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace РИАТ_бд.DataAccess
{
    public class AuthRepository
    {
        public string GetUserRole(string login, string password)
        {
            string query = @"SELECT р.Название FROM Сотрудник с 
                             JOIN Роль р ON с.ID_Роли = р.ID_Роли 
                             WHERE с.Логин = @login AND с.Пароль_хэш = @pass";

            using (SqlConnection conn = Db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pass", password);

                    object result = cmd.ExecuteScalar(); // ExecuteScalar для получения одного значения
                    return result != null ? result.ToString() : null;
                }
            }
        }
    }
}
