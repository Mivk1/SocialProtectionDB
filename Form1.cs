using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace РИАТ_бд
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // сервер и имя базы данных
            string connectionString = @"Data Source=(local);Initial Catalog=SocialProtectionDB;Integrated Security=True";
            SqlConnection cnn = new SqlConnection(connectionString);
            try
            {
                cnn.Open();
                richTextBox1.Text = $"Версия сервера: {cnn.ServerVersion}\n";
                richTextBox1.Text += $"Состояние соединения: {cnn.State}\n";
                cnn.Close();
                richTextBox1.Text += $"Состояние после закрытия: {cnn.State}";
            }
            catch (Exception ex)
            {
                richTextBox1.Text = "Ошибка: " + ex.Message;
            }
        }
    }
}
