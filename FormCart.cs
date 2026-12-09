#nullable disable
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryApp
{
    // САГСНЫ ЦОНХ: SQL-ийн CartItems хүснэгтээс (Books-тэй JOIN хийж) уншина
    public partial class FormCart : Form
    {
        List<int> cartBookIds = new List<int>();  // жагсаалтын мөр бүрийн BookId
        decimal total = 0;

        public FormCart()
        {
            InitializeComponent();
        }

        private void FormCart_Load(object sender, EventArgs e)
        {
            LoadCart();
        }

        private void LoadCart()
        {
            lstCart.Items.Clear();
            cartBookIds.Clear();
            total = 0;

            string sql = @"
                SELECT c.BookId, b.Title, c.Quantity, b.Price * c.Quantity
                FROM CartItems c
                INNER JOIN Books b ON c.BookId = b.BookId
                ORDER BY c.BookId";

            try
            {
                using (var conn = new SqlConnection(Data.ConnectionString))
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            decimal sum = r.GetDecimal(3);
                            cartBookIds.Add(r.GetInt32(0));
                            lstCart.Items.Add(r.GetString(1) + " (" + r.GetInt32(2) + " ш) - " + sum.ToString("N0") + " ₮");
                            total += sum;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Сагсыг уншихад SQL алдаа гарлаа:\n" + ex.Message);
            }

            lblTotal.Text = "Нийт: " + total.ToString("N0") + " ₮";
        }

        // "← Буцах"
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // "Сагснаас хасах": сонгосон номыг SQL-ээс устгана
        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (lstCart.SelectedIndex == -1)
            {
                MessageBox.Show("Сагснаас хасах номоо сонгоно уу!", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Data.RemoveFromCart(cartBookIds[lstCart.SelectedIndex]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Хасахад SQL алдаа гарлаа:\n" + ex.Message);
                return;
            }

            LoadCart();
        }

        // "Сагсыг худалдаж авах"
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cartBookIds.Count == 0)
            {
                MessageBox.Show("Сагс хоосон байна!", "Сагс", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(
                "Таны захиалга амжилттай баталгаажлаа!\n\n" +
                "Номын тоо: " + cartBookIds.Count + "\n" +
                "Нийт дүн: " + total.ToString("N0") + " ₮",
                "Худалдан авалт", MessageBoxButtons.OK, MessageBoxIcon.Information);

            try
            {
                Data.ClearCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Сагсыг хоослоход SQL алдаа гарлаа:\n" + ex.Message);
            }

            LoadCart();
        }
    }
}