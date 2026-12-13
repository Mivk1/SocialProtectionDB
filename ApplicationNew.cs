using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace РИАТ_бд
{
    public partial class ApplicationNew : Form
    {
        public ApplicationNew()
        {
            InitializeComponent();
        }

            private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!chkConsent.Checked)
            {
                MessageBox.Show("Необходимо согласие на обработку персональных данных!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbBenefit.SelectedValue == null)
            {
                MessageBox.Show("Выберите меру поддержки из списка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["SocialProtectionDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    // Для прототипа ID_гражданина = 1
                    string query = @"INSERT INTO Заявление 
                                     (ID_гражданина, ID_Заявления, ID_Вида, Дата_Подачи, Статус) 
                                     VALUES 
                                     (1, (SELECT ISNULL(MAX(ID_Заявления), 0) + 1 FROM Заявление), @idVida, GETDATE(), 'Принято')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@idVida", Convert.ToInt32(cmbBenefit.SelectedValue));
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Заявление успешно отправлено и зарегистрировано!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Закрываем форму
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при отправке заявления: " + ex.Message);
                }
            }
        }
    } 
}
