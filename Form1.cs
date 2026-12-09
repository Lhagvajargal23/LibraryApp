#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    // НҮҮР ХУУДАС: номуудын жагсаалт, цэс, хайлт
    public partial class Form1 : Form
    {
        // Ангиллын нэрс (0 = бүх ном)
        string[] categoryNames = { "Бүх ном", "Сонгодог зохиол", "Хүүхдийн ном", "Бусад ном" };

        Panel[] cards;            // 30 номын карт
        PictureBox[] pics;        // 30 номын зураг

        int currentCategory = 0;  // сонгосон ангилал (0 = бүх ном)

        public bool LoggedOut = false;

        public Form1()
        {
            InitializeComponent();
            try
            {
                Data.LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Өгөгдлийн сангаас уншихад алдаа гарлаа:\n" + ex.Message);
            }

            // Анивчихаас сэргийлнэ (давхар буфер)
            this.DoubleBuffered = true;

            cards = new Panel[] { pnlBook1, pnlBook2, pnlBook3, pnlBook4, pnlBook5, pnlBook6, pnlBook7, pnlBook8, pnlBook9, pnlBook10, pnlBook11, pnlBook12, pnlBook13, pnlBook14, pnlBook15, pnlBook16, pnlBook17, pnlBook18, pnlBook19, pnlBook20, pnlBook21, pnlBook22, pnlBook23, pnlBook24, pnlBook25, pnlBook26, pnlBook27, pnlBook28, pnlBook29, pnlBook30 };
            pics = new PictureBox[] { picBook1, picBook2, picBook3, picBook4, picBook5, picBook6, picBook7, picBook8, picBook9, picBook10, picBook11, picBook12, picBook13, picBook14, picBook15, picBook16, picBook17, picBook18, picBook19, picBook20, picBook21, picBook22, picBook23, picBook24, picBook25, picBook26, picBook27, picBook28, picBook29, picBook30 };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Номын зургийг images хавтаснаас авч тавина
            for (int i = 0; i < pics.Length; i++)
            {
                pics[i].Image = Data.GetPicture(i);
            }

            UpdateCartButton();
            FilterBooks("");
        }

        // "Миний сагс (N)" товчны бичгийг SQL-ийн CartItems-ээс тоолж шинэчлэх
        private void UpdateCartButton()
        {
            try
            {
                btnCartOpen.Text = "Миний сагс (" + Data.CartCount() + ")";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Сагсны мэдээллийг уншихад алдаа гарлаа:\n" + ex.Message);
            }
        }

        // Сонгосон ангилал болон хайсан үгэнд тохирох номыг л харуулна
        private int FilterBooks(string word)
        {
            int count = 0;

            flpBooks.SuspendLayout();

            for (int i = 0; i < cards.Length; i++)
            {
                bool categoryOk = (currentCategory == 0) || (Data.categories[i] == currentCategory);
                bool wordOk = Data.titles[i].ToLower().Contains(word);

                if (categoryOk && wordOk)
                {
                    cards[i].Visible = true;
                    count = count + 1;
                }
                else
                {
                    cards[i].Visible = false;
                }
            }

            flpBooks.ResumeLayout();

            lblSection.Text = categoryNames[currentCategory] + " (" + count + ")";
            return count;
        }

        //  Цэс 

        // "Нүүр" (МИР НОМ дээр дарахад ч мөн адил): бүх ном
        private void btnHome_Click(object sender, EventArgs e)
        {
            currentCategory = 0;
            txtSearch.Text = "";
            FilterBooks("");
        }

        // "Сонгодог зохиол"
        private void btnCat1_Click(object sender, EventArgs e)
        {
            currentCategory = 1;
            txtSearch.Text = "";
            FilterBooks("");
        }

        // "Хүүхдийн ном"
        private void btnCat2_Click(object sender, EventArgs e)
        {
            currentCategory = 2;
            txtSearch.Text = "";
            FilterBooks("");
        }

        // "Бусад ном"
        private void btnCat3_Click(object sender, EventArgs e)
        {
            currentCategory = 3;
            txtSearch.Text = "";
            FilterBooks("");
        }

        // "Номын дэлгүүрийн тухай": шинэ цонх (FormAbout) нээнэ
        private void btnAbout_Click(object sender, EventArgs e)
        {
            FormAbout f = new FormAbout();
            f.ShowDialog();
        }

        //  Хайлт 

        // "Хайх": бүх номоос нэрээр нь хайна
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string word = txtSearch.Text.Trim().ToLower();

            if (word == "")
            {
                MessageBox.Show("Хайх номынхоо нэрийг бичнэ үү!", "Хайлт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentCategory = 0;
            int count = FilterBooks(word);

            if (count == 0)
            {
                MessageBox.Show("Ном олдсонгүй!", "Хайлт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        //  Ном сонгох 

        // Ном (зураг эсвэл нэр) дээр дарахад. Tag дотор номын дугаар (0, 1, 2 ...) хадгалагдсан.
        private void picBook_Click(object sender, EventArgs e)
        {
            Control clicked = (Control)sender;
            int i = Convert.ToInt32(clicked.Tag);

            // Номын дэлгэрэнгүй цонх (FormBook) нээнэ
            FormBook f = new FormBook();
            f.BookIndex = i;
            f.ShowDialog();

            // Цонх хаагдсаны дараа сагсны тоог шинэчилнэ
            UpdateCartButton();
        }

        //  Сагс 

        // "Миний сагс": сагсны цонх (FormCart) нээнэ
        private void btnCartOpen_Click(object sender, EventArgs e)
        {
            FormCart f = new FormCart();
            f.ShowDialog();

            UpdateCartButton();
        }

        // "Системээс гарах": SQL дэх сагсыг хоослоод нэвтрэх цонх руу буцна
        private void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                Data.ClearCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Сагсыг хоослоход алдаа гарлаа:\n" + ex.Message);
            }

            LoggedOut = true;
            this.Close();
        }
    }
}