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

namespace FitAIS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string textLogin = inputLogin.Text;
            string textPassword = inputPassword.Text;

            string connectionString = @"Server=DESKTOP-JB90LC4\MSSQLSERVER01;Database=SportInv;Trusted_Connection=True;";

            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT id, Роль FROM Users  WHERE Логин = @login AND Пароль = @password";

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", textLogin);
                    command.Parameters.AddWithValue("@password", textPassword);

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = reader.GetInt32(0);
                            string userRole = reader.GetString(1);

                            Session.UserId = userId;
                            Session.UserRole = userRole;

                            Form2 chuesTabl = new Form2();
                            chuesTabl.Show();
                            this.Hide();
                        }
                        else
                        {
                            DialogResult result = MessageBox.Show(
                                "Неверный логин или пароль. Хотите зарегистрироваться?",
                                "Ошибка входа",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );

                            if (result == DialogResult.Yes)
                            {
                                Form3 regForm = new Form3();
                                regForm.Show();
                                this.Hide();
                            }
                        }
                    }
                }              
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            Session.UserRole = "guest";
            Session.UserId = 0;

            Form2 chuesTabl = new Form2();
            chuesTabl.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnReg_Click(object sender, EventArgs e)
        {
            Form3 regForm = new Form3();
            regForm.Show();
            this.Hide();
        }
    }
}
