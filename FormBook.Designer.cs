#nullable disable
namespace LibraryApp
{
    partial class FormBook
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
            btnBack = new Button();
            lblLogo = new Label();
            picMain = new PictureBox();
            lblTitle = new Label();
            lblAuthor = new Label();
            lblTranslator = new Label();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblPrice = new Label();
            nudQuantity = new NumericUpDown();
            btnAddCart = new Button();
            btnBuyNow = new Button();
            txtDescription = new TextBox();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMain).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnBack);
            pnlTop.Controls.Add(lblLogo);
            pnlTop.BackColor = Color.BurlyWood;
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Size = new Size(1500, 90);
            pnlTop.Name = "pnlTop";
            pnlTop.TabIndex = 12;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 255, 0);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.Location = new Point(20, 15);
            btnBack.Size = new Size(170, 60);
            btnBack.Text = "← Буцах";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            btnBack.Name = "btnBack";
            btnBack.TabIndex = 0;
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
            // picMain
            // 
            picMain.BackColor = Color.WhiteSmoke;
            picMain.Location = new Point(60, 130);
            picMain.Size = new Size(300, 450);
            picMain.SizeMode = PictureBoxSizeMode.Zoom;
            picMain.TabStop = false;
            picMain.Name = "picMain";
            picMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.FromArgb(150, 0, 0, 0);
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 221, 38);
            lblTitle.Location = new Point(400, 130);
            lblTitle.Text = "Номын нэр";
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 1;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.BackColor = Color.FromArgb(150, 0, 0, 0);
            lblAuthor.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAuthor.ForeColor = Color.White;
            lblAuthor.Location = new Point(400, 210);
            lblAuthor.Text = "Зохиолч:";
            lblAuthor.Name = "lblAuthor";
            lblAuthor.TabIndex = 2;
            // 
            // lblTranslator
            // 
            lblTranslator.AutoSize = true;
            lblTranslator.BackColor = Color.FromArgb(150, 0, 0, 0);
            lblTranslator.Font = new Font("Segoe UI", 11F);
            lblTranslator.ForeColor = Color.White;
            lblTranslator.Location = new Point(400, 264);
            lblTranslator.Text = "Орчуулагч:";
            lblTranslator.Name = "lblTranslator";
            lblTranslator.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(150, 0, 0, 0);
            label1.Font = new Font("Segoe UI", 11F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(400, 310);
            label1.Text = "Хэвлэлийн газар:";
            label1.Name = "label1";
            label1.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(150, 0, 0, 0);
            label3.Font = new Font("Segoe UI", 11F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(400, 357);
            label3.Text = "ISBN:";
            label3.Name = "label3";
            label3.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(150, 0, 0, 0);
            label4.Font = new Font("Segoe UI", 11F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(400, 404);
            label4.Text = "Хуудасны тоо:";
            label4.Name = "label4";
            label4.TabIndex = 6;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.BackColor = Color.FromArgb(150, 0, 0, 0);
            lblPrice.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(255, 221, 38);
            lblPrice.Location = new Point(400, 464);
            lblPrice.Text = "Үнэ:";
            lblPrice.Name = "lblPrice";
            lblPrice.TabIndex = 7;
            // 
            // nudQuantity
            // 
            nudQuantity.Font = new Font("Segoe UI", 12F);
            nudQuantity.Location = new Point(400, 550);
            nudQuantity.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Size = new Size(100, 39);
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.ValueChanged += nudQuantity_ValueChanged;
            nudQuantity.Name = "nudQuantity";
            nudQuantity.TabIndex = 8;
            // 
            // btnAddCart
            // 
            btnAddCart.BackColor = Color.FromArgb(255, 165, 0);
            btnAddCart.FlatStyle = FlatStyle.Flat;
            btnAddCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddCart.Location = new Point(514, 544);
            btnAddCart.Size = new Size(220, 60);
            btnAddCart.Text = "Сагсанд нэмэх";
            btnAddCart.UseVisualStyleBackColor = false;
            btnAddCart.Click += btnAddCart_Click;
            btnAddCart.Name = "btnAddCart";
            btnAddCart.TabIndex = 9;
            // 
            // btnBuyNow
            // 
            btnBuyNow.BackColor = Color.FromArgb(255, 165, 0);
            btnBuyNow.FlatStyle = FlatStyle.Flat;
            btnBuyNow.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBuyNow.Location = new Point(749, 544);
            btnBuyNow.Size = new Size(220, 60);
            btnBuyNow.Text = "Худалдаж авах";
            btnBuyNow.UseVisualStyleBackColor = false;
            btnBuyNow.Click += btnBuyNow_Click;
            btnBuyNow.Name = "btnBuyNow";
            btnBuyNow.TabIndex = 10;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.WhiteSmoke;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(800, 210);
            txtDescription.Multiline = true;
            txtDescription.ReadOnly = true;
            txtDescription.Size = new Size(620, 250);
            txtDescription.Name = "txtDescription";
            txtDescription.TabIndex = 11;
            // 
            // FormBook
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 40, 30);
            ClientSize = new Size(1500, 700);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Мир Ном - Номын дэлгэрэнгүй";
            Load += FormBook_Load;
            Controls.Add(picMain);
            Controls.Add(lblTitle);
            Controls.Add(lblAuthor);
            Controls.Add(lblTranslator);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(lblPrice);
            Controls.Add(nudQuantity);
            Controls.Add(btnAddCart);
            Controls.Add(btnBuyNow);
            Controls.Add(txtDescription);
            Controls.Add(pnlTop);
            Name = "FormBook";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picMain).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTop;
        private Button btnBack;
        private Label lblLogo;
        private PictureBox picMain;
        private Label lblTitle;
        private Label lblAuthor;
        private Label lblTranslator;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label lblPrice;
        private NumericUpDown nudQuantity;
        private Button btnAddCart;
        private Button btnBuyNow;
        private TextBox txtDescription;
    }
}
