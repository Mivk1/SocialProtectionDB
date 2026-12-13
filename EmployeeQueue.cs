using System;
using System.Data;
using System.Windows.Forms;
using РИАТ_бд.DataAccess;

namespace РИАТ_бд
{
    public partial class EmployeeQueue : Form
    {
        private DataTable _dtApplications;

        public EmployeeQueue()
        {
            InitializeComponent();

            this.Load += new EventHandler(EmployeeQueue_Load);
            this.txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            this.btnRefresh.Click += new EventHandler(btnRefresh_Click);

            dgvZayavleniya.AutoGenerateColumns = false; // Отключаем автосоздание дублей
            dgvZayavleniya.Columns["ColumnZayavlenie"].DataPropertyName = "ID_Заявления";
            dgvZayavleniya.Columns["ColumnFIO"].DataPropertyName = "ФИО";
            dgvZayavleniya.Columns["ColumnData"].DataPropertyName = "Дата_Подачи";
            dgvZayavleniya.Columns["ColumnStatus"].DataPropertyName = "Статус";
            dgvZayavleniya.Columns["ColumnSupport"].DataPropertyName = "Мера_поддержки";

            this.Load += new EventHandler(EmployeeQueue_Load);
            if (txtSearch != null)
                this.txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void EmployeeQueue_Load(object sender, EventArgs e)
        {
            string query = @"SELECT 
                    з.ID_Заявления, 
                    г.ФИО, 
                    в.Название AS Мера_поддержки, 
                    з.Дата_Подачи, 
                    з.Статус 
                 FROM Заявление з 
                 JOIN Гражданин г ON з.ID_гражданина = г.ID_гражданина
                 JOIN Вид_Пособия в ON з.ID_Вида = в.ID_Вида";
            _dtApplications = Db.GetDataTable(query);

            if (dgvZayavleniya != null)
            dgvZayavleniya.AutoGenerateColumns = false; // Отключаем автосоздание столбцов
            dgvZayavleniya.DataSource = _dtApplications;
            dgvZayavleniya.DataSource = _dtApplications;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_dtApplications != null && txtSearch != null)
            {
                DataView dv = _dtApplications.DefaultView;
                dv.RowFilter = $"ФИО LIKE '%{txtSearch.Text}%'";
                dgvZayavleniya.DataSource = dv;
            }
        }

        private void dgvZayavleniya_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // код, который будет срабатывать при клике по таблице
        }
    }
}