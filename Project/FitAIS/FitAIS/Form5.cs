using FitAIS.SportInvDataSetTableAdapters;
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
    public partial class Form5 : Form
    {
        private int _userId;
        private string _userRole;
        public Form5()
        {
            InitializeComponent();
            _userId = Session.UserId;
            _userRole = Session.UserRole;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "sportInvDataSet.InvCateg". При необходимости она может быть перемещена или удалена.
            this.invCategTableAdapter.Fill(this.sportInvDataSet.InvCateg);

            if (string.Equals(_userRole, "guest", StringComparison.OrdinalIgnoreCase))
            {
                doOrder.Visible = false;
            }

            if (string.Equals(_userRole, "guest", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(_userRole, "Клиент", StringComparison.OrdinalIgnoreCase))
            {
                названиеTextBox.ReadOnly = true;
                цена_в_суткиTextBox.ReadOnly = true;
                статусTextBox.ReadOnly = true;
                описаниеTextBox.ReadOnly = true;
                название_категорииTextBox.ReadOnly = true;

                количество_на_складеTextBox.Visible = false;
                labelNumber.Visible = false;
                lblШТ.Visible = false;
            }

            dateStart.Visible = false;
            dateEnd.Visible = false;
            numericQuantity.Visible = false;
            lblStart.Visible = false;
            lblEnd.Visible = false;
            lblNumb.Visible = false;
            btnCreateOrder.Visible = false;

            string name = названиеTextBox.Text;
            string price = цена_в_суткиTextBox.Text;
            string stat = статусTextBox.Text;
            string description = описаниеTextBox.Text;
            string categoty = название_категорииTextBox.Text;
            string number = количество_на_складеTextBox.Text;
        }

        private void названиеTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void цена_в_суткиLabel_Click(object sender, EventArgs e)
        {

        }

        private void статусTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void описаниеLabel_Click(object sender, EventArgs e)
        {

        }

        private void количество_на_складеTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 chouseTable = new Form2();
            chouseTable.Show();
            this.Hide();
        }

        private void описаниеTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void invCategBindingNavigator_RefreshItems(object sender, EventArgs e)
        {

        }

        private void doOrder_Click(object sender, EventArgs e)
        {
            dateStart.Visible = true;
            dateEnd.Visible = true;
            numericQuantity.Visible = true;
            lblStart.Visible = true;
            lblEnd.Visible = true;
            lblNumb.Visible = true;
            btnCreateOrder.Visible = true;
        }

        private void lblШТ_Click(object sender, EventArgs e)
        {

        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            // Проверка, что выбран инвентарь
            if (invCategBindingSource.Current == null)
            {
                MessageBox.Show("Не выбран инвентарь для заказа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView currentRow = invCategBindingSource.Current as DataRowView;
            if (currentRow == null)
            {
                MessageBox.Show("Не удалось получить данные инвентаря.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Извлекаем ID инвентаря и цену в сутки
            int inventoryId = Convert.ToInt32(currentRow["id"]);
            decimal pricePerDay = Convert.ToDecimal(currentRow["Цена в сутки"]);

            // Проверка дат
            if (dateStart.Value.Date < DateTime.Now.Date)
            {
                MessageBox.Show("Дата начала не может быть в прошлом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dateEnd.Value <= dateStart.Value)
            {
                MessageBox.Show("Дата окончания должна быть позже даты начала.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка количества
            if (numericQuantity.Value <= 0)
            {
                MessageBox.Show("Количество должно быть больше 0.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantity = (int)numericQuantity.Value;
            int userId = Session.UserId;
            int days = (dateEnd.Value.Date - dateStart.Value.Date).Days;

            int newOrderId = 0;
            string connectionString = @"Server=DESKTOP-JB90LC4\MSSQLSERVER01;Database=SportInv;Trusted_Connection=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1. Вставка заказа
                    string insertOrderSql = @"
                INSERT INTO Orders (id_user, [Дата создания заказа], [Дата начала проката], [Дата окончания проката], [Общая стоимость], [Статус заказа])
                VALUES (@userId, @createDate, @startDate, @endDate, 0, 'оформлен');
                SELECT SCOPE_IDENTITY();";

                    SqlCommand cmd = new SqlCommand(insertOrderSql, connection, transaction);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@createDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@startDate", dateStart.Value);
                    cmd.Parameters.AddWithValue("@endDate", dateEnd.Value);

                    newOrderId = Convert.ToInt32(cmd.ExecuteScalar());

                    // 2. Вставка позиции заказа
                    decimal itemCost = pricePerDay * quantity * days;
                    string insertItemSql = @"
                INSERT INTO OrderItems (id_orders, id_inventory, Количество, [Стоимость позиции])
                VALUES (@orderId, @invId, @quantity, @cost)";

                    cmd = new SqlCommand(insertItemSql, connection, transaction);
                    cmd.Parameters.AddWithValue("@orderId", newOrderId);
                    cmd.Parameters.AddWithValue("@invId", inventoryId);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@cost", itemCost);
                    cmd.ExecuteNonQuery();

                    // 3. Обновление общей стоимости заказа
                    string updateTotalSql = @"
                UPDATE Orders
                SET [Общая стоимость] = (
                    SELECT SUM([Стоимость позиции])
                    FROM OrderItems
                    WHERE OrderItems.id_orders = Orders.id
                )
                WHERE id = @orderId";

                    cmd = new SqlCommand(updateTotalSql, connection, transaction);
                    cmd.Parameters.AddWithValue("@orderId", newOrderId);
                    cmd.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show("Заказ успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Скрыть панель заказа
                    dateStart.Visible = false;
                    dateEnd.Visible = false;
                    numericQuantity.Visible = false;
                    lblStart.Visible = false;
                    lblEnd.Visible = false;
                    lblNumb.Visible = false;
                    btnCreateOrder.Visible = false;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Ошибка при создании заказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}