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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form mainForm = new Form1();
            mainForm.Show();
            this.Close();
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            {
                string userFIO = inputFIO.Text.Trim();
                string userMail = inputMail.Text.Trim();
                string userLogin = inputLogin.Text.Trim();
                string userPassword = inputPassword.Text.Trim();
                string userPhone = inputPhone.Text.Trim();

                if (string.IsNullOrEmpty(userFIO) || string.IsNullOrEmpty(userMail)
                    || string.IsNullOrEmpty(userLogin) || string.IsNullOrEmpty(userPassword) || string.IsNullOrEmpty(userPhone))
                {
                    MessageBox.Show("Пожалуйста, заполните все поля");
                    return;
                }

                string connectionString = @"Server=DESKTOP-JB90LC4\MSSQLSERVER01;Database=SportInv;Trusted_Connection=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Проверка уникальности логина
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Логин = @login";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@login", userLogin);
                        int exists = (int)checkCmd.ExecuteScalar();
                        if (exists > 0)
                        {
                            MessageBox.Show("Пользователь с таким логином уже существует.");
                            return;
                        }
                    }

                    // Добавление нового пользователя с ролью "клиент"
                    // Предполагается, что таблица Users содержит поля: Логин, Пароль, Роль, ФИО, Email, Телефон
                    string insertQuery = @"INSERT INTO Users (Логин, Пароль, Роль, ФИО, Email, Телефон, [Дата регистрации]) 
                                       VALUES (@login, @password, @role, @fio, @email, @phone, @date)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                    {
                        insertCmd.Parameters.AddWithValue("@login", userLogin);
                        insertCmd.Parameters.AddWithValue("@password", userPassword);
                        insertCmd.Parameters.AddWithValue("@role", "Клиент");
                        insertCmd.Parameters.AddWithValue("@fio", userFIO);
                        insertCmd.Parameters.AddWithValue("@email", userMail);
                        insertCmd.Parameters.AddWithValue("@phone", userPhone);
                        insertCmd.Parameters.Add("@date", SqlDbType.Date).Value = DateTime.Today;

                        int rows = insertCmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Регистрация успешна!");

                            string getIdQuery = "SELECT ID FROM Users WHERE Логин = @login";
                            using (SqlCommand getIdCmd = new SqlCommand(getIdQuery, connection))
                            {
                                getIdCmd.Parameters.AddWithValue("@login", userLogin);
                                int newId = (int)getIdCmd.ExecuteScalar();

                                Session.UserId = newId;
                                Session.UserRole = "клиент";

                                Form2 mainForm = new Form2();
                                mainForm.Show();
                                this.Hide();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при регистрации.");
                        }
                    }
                }
            }
        }
    }
}
