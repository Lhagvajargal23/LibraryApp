#nullable disable
namespace LibraryApp
{
    partial class FormCart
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
            lblCartTitle = new Label();
            lstCart = new ListBox();
            lblTotal = new Label();
            btnClearCart = new Button();
            btnCheckout = new Button();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.BurlyWood;
            pnlTop.Controls.Add(btnClose);
            pnlTop.Controls.Add(lblCartTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(900, 90);
            pnlTop.TabIndex = 4;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(255, 255, 0);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.Location = new Point(20, 15);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(170, 60);
            btnClose.TabIndex = 0;
            btnClose.Text = "← Буцах";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // lblCartTitle
            // 
            lblCartTitle.AutoSize = true;
            lblCartTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblCartTitle.Location = new Point(230, 15);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Size = new Size(297, 60);
            lblCartTitle.TabIndex = 1;
            lblCartTitle.Text = "Миний САГС";
            // 
            // lstCart
            // 
            lstCart.Font = new Font("Segoe UI", 11F);
            lstCart.FormattingEnabled = true;
            lstCart.Location = new Point(40, 130);
            lstCart.Name = "lstCart";
            lstCart.Size = new Size(820, 394);
            lstCart.TabIndex = 1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.FromArgb(150, 0, 0, 0);
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(40, 550);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(142, 38);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Нийт: 0 ₮";
            // 
            // btnClearCart
            // 
            btnClearCart.BackColor = Color.FromArgb(255, 165, 0);
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearCart.Location = new Point(40, 610);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(400, 70);
            btnClearCart.TabIndex = 2;
            btnClearCart.Text = "Сагснаас хасах";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.FromArgb(255, 255, 0);
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckout.Location = new Point(460, 610);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(400, 70);
            btnCheckout.TabIndex = 3;
            btnCheckout.Text = "Сагсыг худалдаж авах";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // FormCart
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 40, 30);
            ClientSize = new Size(900, 720);
            Controls.Add(lblTotal);
            Controls.Add(lstCart);
            Controls.Add(btnClearCart);
            Controls.Add(btnCheckout);
            Controls.Add(pnlTop);
            Name = "FormCart";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Мир Ном - Миний сагс";
            Load += FormCart_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTop;
        private Button btnClose;
        private Label lblCartTitle;
        private ListBox lstCart;
        private Label lblTotal;
        private Button btnClearCart;
        private Button btnCheckout;
    }
}
