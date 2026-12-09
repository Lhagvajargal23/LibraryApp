#nullable disable
using System;
using System.Windows.Forms;

namespace LibraryApp
{
    // НОМЫН ДЭЛГҮҮРИЙН ТУХАЙ ЦОНХ
    public partial class FormAbout : Form
    {
        public FormAbout()
        {
            InitializeComponent();
        }

        private void FormAbout_Load(object sender, EventArgs e)
        {
            
            lblAboutText.Text =
                "Мир Ном нь Монгол болон дэлхийн сонгодог зохиол, хүүхдийн ном, бусад олон төрлийн номыг уншигчдад хүргэдэг номын дэлгүүр юм.\n\n" +
                "Манай дэлгүүрт одоогоор " + Data.titles.Length + " төрлийн ном байна. Сонирхсон ном дээрээ дарж дэлгэрэнгүй мэдээллийг харна уу. " +
                "Дараа нь сагсандаа нэмж эсвэл шууд худалдаж авна.\n\n" +
                "Хаяг: Энхтайваны өргөн чөлөө, Баянгол дүүрэг, Улаанбаатар\n" +
                "Утас: (+976) 70100622";
        }

        // "← Буцах"
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
