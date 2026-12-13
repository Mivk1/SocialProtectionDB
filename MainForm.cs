using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace РИАТ_бд
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void очередьЗаявленийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeQueue queueForm = new EmployeeQueue();

            // Открываем форму и "замораживаем" главное меню, пока ее не закроют
            queueForm.ShowDialog();
        }

        private void мерыПоддержкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReferencesForm refForm = new ReferencesForm();
            refForm.ShowDialog();
        }

        private void выходToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void личныйКабинетToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CitizenCabinet cabinetForm = new CitizenCabinet();

            cabinetForm.ShowDialog();
        }
    }
}
