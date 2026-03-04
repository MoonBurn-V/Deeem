using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FitAIS
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "sportInvDataSet.UserOrder". При необходимости она может быть перемещена или удалена.
            this.userOrderTableAdapter.Fill(this.sportInvDataSet.UserOrder);

        }

        private void название_категорииTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void статус_заказаTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void комментарийLabel_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form chouseTable = new Form2();
            chouseTable.Show();
            this.Hide();
        }
    }
}
