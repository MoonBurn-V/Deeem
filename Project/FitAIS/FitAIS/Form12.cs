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
    public partial class Form12 : Form
    {
        private int _userId;
        public Form12()
        {
            InitializeComponent();
            _userId = Session.UserId;
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {

        }

        private void Form12_Load(object sender, EventArgs e)
        {
            string connectionString = @"Server=DESKTOP-JB90LC4\MSSQLSERVER01;Database=SportInv;Trusted_Connection=True";

            int? orderId = null;
            DateTime? startDate = null;
            DateTime? endDate = null;
            decimal? totalCost = null;
            List<string> inventoryNames = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // 1. Находим самый первый заказ пользователя
                    string findOrderSql = @"
                SELECT TOP 1 id 
                FROM Orders 
                WHERE id_user = @userId 
                ORDER BY [Дата создания заказа] ASC";

                    SqlCommand cmdFind = new SqlCommand(findOrderSql, connection);
                    cmdFind.Parameters.AddWithValue("@userId", _userId);

                    object result = cmdFind.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        MessageBox.Show("У вас пока нет заказов.", "Информация",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    orderId = Convert.ToInt32(result);

                    // 2. Получаем детали заказа
                    string detailsSql = @"
                SELECT 
                    o.[Дата начала проката],
                    o.[Дата окончания проката],
                    o.[Общая стоимость],
                    i.[Название]
                FROM Orders o
                JOIN OrderItems oi ON o.id = oi.id_orders
                JOIN Inventory i ON oi.id_inventory = i.id
                WHERE o.id = @orderId";

                    SqlCommand cmdDetails = new SqlCommand(detailsSql, connection);
                    cmdDetails.Parameters.AddWithValue("@orderId", orderId.Value);

                    using (SqlDataReader reader = cmdDetails.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Чтение дат и стоимости только из первой строки
                            if (startDate == null)
                            {
                                // Проверка на NULL для каждого поля
                                startDate = reader.IsDBNull(0) ? (DateTime?)null : reader.GetDateTime(0);
                                endDate = reader.IsDBNull(1) ? (DateTime?)null : reader.GetDateTime(1);
                                totalCost = reader.IsDBNull(2) ? (decimal?)null : reader.GetDecimal(2);
                            }

                            // Чтение названия инвентаря (проверка на NULL)
                            if (!reader.IsDBNull(3))
                            {
                                inventoryNames.Add(reader.GetString(3));
                            }
                        }
                    }

                    if (inventoryNames.Count == 0)
                    {
                        MessageBox.Show("Заказ не содержит позиций.", "Информация",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Заполняем поля формы
            txtInv.Text = string.Join(", ", inventoryNames);
            txtDateStart.Text = startDate?.ToShortDateString() ?? "";
            txtDateEnd.Text = endDate?.ToShortDateString() ?? "";
            txtPrice.Text = totalCost?.ToString("F2") ?? "";
        }
    }
}
