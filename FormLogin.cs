using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Data.ConnectionString))
                {
                    string sql = "SELECT COUNT(*) FROM Users " +
                                 "WHERE Username = @u AND PasswordHash = HASHBYTES('SHA2_256', @p)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = txtUsername.Text.Trim();
                    cmd.Parameters.Add("@p", SqlDbType.NVarChar, 100).Value = txtPassword.Text;

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Нэр эсвэл нууц үг буруу байна!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL-тэй холбогдож чадсангүй:\n" + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}