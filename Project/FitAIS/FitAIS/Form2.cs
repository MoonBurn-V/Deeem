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
    public partial class Form2 : Form
    {
        private int _userId;
        private string _userRole;
        public Form2()
        {
            InitializeComponent();
            _userId = Session.UserId;
            _userRole = Session.UserRole;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form mainForm = new Form1();
            mainForm.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form category = new Form7();
            category.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form inv = new Form5();
            inv.Show();
            this.Hide();
        }

        private void btnAuth_Click(object sender, EventArgs e)
        {
            Form users = new Form6();
            users.Show();
            this.Hide();
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            Form12 orders = new Form12();
            orders.Show();
            this.Hide();
        }

        private void btnReg_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            btnCatalog.Visible = true;
            btnOrders.Visible = false;
            btnUsers.Visible = false;
            btnCategory.Visible = false;
            btnOrderItem.Visible = false;

            switch (_userRole)
            {
                case "guest":
                    
                    break;
                case "Клиент":
                    btnOrders.Visible = true;
                    break;
                case "Менеджер":
                    btnOrders.Visible = true;
                    btnCategory.Visible = true;
                    btnUsers.Visible = true;
                    break;
                case "Администратор":
                    btnOrders.Visible = true;
                    btnCategory.Visible = true;
                    btnUsers.Visible = true;
                    btnOrderItem.Visible = true;
                    break;
                default:
                   
                  break;
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form11 systemOrders = new Form11();
            systemOrders.Show();
            this.Hide();
        }
    }
}
