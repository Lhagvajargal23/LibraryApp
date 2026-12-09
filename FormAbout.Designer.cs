#nullable disable
namespace LibraryApp
{
    partial class FormAbout
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            btnClose = new Button();
            lblLogo = new Label();
            lblAboutTitle = new Label();
            lblAboutText = new Label();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnClose);
            pnlTop.Controls.Add(lblLogo);
            pnlTop.BackColor = Color.BurlyWood;
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Size = new Size(1100, 90);
            pnlTop.Name = "pnlTop";
            pnlTop.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(255, 255, 0);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.Location = new Point(20, 15);
            btnClose.Size = new Size(170, 60);
            btnClose.Text = "← Буцах";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            btnClose.Name = "btnClose";
            btnClose.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblLogo.Location = new Point(230, 15);
            lblLogo.Text = "МИР НОМ";
            lblLogo.Name = "lblLogo";
            lblLogo.TabIndex = 1;
            // 
            // lblAboutTitle
            // 
            lblAboutTitle.AutoSize = true;
            lblAboutTitle.BackColor = Color.FromArgb(150, 0, 0, 0);
            lblAboutTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAboutTitle.ForeColor = Color.FromArgb(255, 221, 38);
            lblAboutTitle.Location = new Point(40, 130);
            lblAboutTitle.Text = "Номын дэлгүүрийн тухай";
            lblAboutTitle.Name = "lblAboutTitle";
            lblAboutTitle.TabIndex = 0;
            // 
            // lblAboutText
            // 
            lblAboutText.BackColor = Color.FromArgb(150, 0, 0, 0);
            lblAboutText.Font = new Font("Segoe UI", 12F);
            lblAboutText.ForeColor = Color.White;
            lblAboutText.Location = new Point(40, 200);
            lblAboutText.Size = new Size(1020, 360);
            lblAboutText.Text = "";
            lblAboutText.Name = "lblAboutText";
            lblAboutText.TabIndex = 1;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 40, 30);
            ClientSize = new Size(1100, 620);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Мир Ном - Номын дэлгүүрийн тухай";
            Load += FormAbout_Load;
            Controls.Add(lblAboutTitle);
            Controls.Add(lblAboutText);
            Controls.Add(pnlTop);
            Name = "FormAbout";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTop;
        private Button btnClose;
        private Label lblLogo;
        private Label lblAboutTitle;
        private Label lblAboutText;
    }
}
