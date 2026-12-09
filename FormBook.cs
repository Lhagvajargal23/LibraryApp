#nullable disable
using System;
using System.Windows.Forms;

namespace LibraryApp
{
    // НОМЫН ДЭЛГЭРЭНГҮЙ ЦОНХ
    public partial class FormBook : Form
    {
        public int BookIndex = 0;

        public FormBook()
        {
            InitializeComponent();
        }

        private void FormBook_Load(object sender, EventArgs e)
        {
            int i = BookIndex;

            lblTitle.Text = Data.titles[i];
            lblAuthor.Text = "Зохиолч: " + Data.authors[i];
            lblTranslator.Text = "Орчуулагч: " + Data.translators[i];
            label1.Text = "Хэвлэлийн газар: " + Data.publishers[i];
            label3.Text = "ISBN: " + Data.isbns[i];
            label4.Text = "Хуудасны тоо: " + Data.pages[i];
            txtDescription.Text = Data.descriptions[i];
            lblPrice.Text = "Үнэ: " + Data.prices[i].ToString("N0") + " ₮";
            picMain.Image = Data.GetPicture(i);
        }

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            decimal sum = Data.prices[BookIndex] * nudQuantity.Value;
            lblPrice.Text = "Үнэ: " + sum.ToString("N0") + " ₮";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // "Сагсанд нэмэх": SQL-ийн CartItems хүснэгтэд бичнэ
        private void btnAddCart_Click(object sender, EventArgs e)
        {
            int quantity = (int)nudQuantity.Value;
            int bookId = Data.Books[BookIndex].BookId;

            try
            {
                Data.AddToCart(bookId, quantity);
                MessageBox.Show("'" + Data.titles[BookIndex] + "' амжилттай сагсанд нэмэгдлээ!", "Сагс", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Сагсанд нэмэхэд SQL алдаа гарлаа:\n" + ex.Message);
            }
        }

        private void btnBuyNow_Click(object sender, EventArgs e)
        {
            int quantity = (int)nudQuantity.Value;
            decimal sum = Data.prices[BookIndex] * quantity;

            MessageBox.Show(
                "Таны захиалга амжилттай баталгаажлаа!\n\n" +
                "Ном: " + Data.titles[BookIndex] + "\n" +
                "Тоо ширхэг: " + quantity + "\n" +
                "Нийт дүн: " + sum.ToString("N0") + " ₮",
                "Худалдан авалт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}