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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void inventoryBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.inventoryBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.sportInvDataSet);

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "sportInvDataSet.InvCateg". При необходимости она может быть перемещена или удалена.
            this.invCategTableAdapter.Fill(this.sportInvDataSet.InvCateg);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "sportInvDataSet.Categories". При необходимости она может быть перемещена или удалена.
            this.categoriesTableAdapter.Fill(this.sportInvDataSet.Categories);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "sportInvDataSet.Inventory". При необходимости она может быть перемещена или удалена.
            this.inventoryTableAdapter.Fill(this.sportInvDataSet.Inventory);

        }

        private void описаниеTextBox_TextChanged(object sender, EventArgs e)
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
