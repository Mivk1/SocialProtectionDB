using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace РИАТ_бд.DataAccess
{
    public class ApplicationRepository
    {
        // Метод с транзакцией для подачи заявления
        public bool CreateApplication(int citizenId, int benefitId, string docName, string docPath)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                conn.Open();
                // Начинаем транзакцию
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Вставка в Заявление
                        string queryZayav = @"INSERT INTO Заявление (ID_гражданина, ID_Заявления, ID_Вида, Дата_Подачи, Статус) 
                                              VALUES (@idG, (SELECT ISNULL(MAX(ID_Заявления),0)+1 FROM Заявление), @idV, GETDATE(), 'Принято')";
                        using (SqlCommand cmd = new SqlCommand(queryZayav, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@idG", citizenId);
                            cmd.Parameters.AddWithValue("@idV", benefitId);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Вставка в Документ
                        string queryDoc = @"INSERT INTO Документ (ID_Документа, ID_гражданина, ID_Заявления, Имя_файла, Тип_документа, Путь_к_файлу, Дата_загрузки) 
                                            VALUES ((SELECT ISNULL(MAX(ID_Документа),0)+1 FROM Документ), @idG, (SELECT MAX(ID_Заявления) FROM Заявление), @docName, 'Справка', @docPath, GETDATE())";
                        using (SqlCommand cmd = new SqlCommand(queryDoc, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@idG", citizenId);
                            cmd.Parameters.AddWithValue("@docName", docName);
                            cmd.Parameters.AddWithValue("@docPath", docPath);
                            cmd.ExecuteNonQuery();
                        }

                        // Фиксируем изменения
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        // Если произошла ошибка - откатываем всё назад
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }
    }
}
