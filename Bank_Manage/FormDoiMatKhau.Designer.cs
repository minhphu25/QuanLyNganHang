namespace Bank_Manage
{
    partial class FormDoiMatKhau
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDoiMatKhau));
            this.btxacnhan = new Guna.UI2.WinForms.Guna2Button();
            this.tbxnmk = new System.Windows.Forms.TextBox();
            this.tbdmkt = new System.Windows.Forms.TextBox();
            this.tbmkht = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbtentaikhoan = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btxacnhan
            // 
            this.btxacnhan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btxacnhan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btxacnhan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btxacnhan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btxacnhan.FillColor = System.Drawing.Color.LightSteelBlue;
            this.btxacnhan.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btxacnhan.ForeColor = System.Drawing.Color.Black;
            this.btxacnhan.Image = ((System.Drawing.Image)(resources.GetObject("btxacnhan.Image")));
            this.btxacnhan.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btxacnhan.Location = new System.Drawing.Point(439, 415);
            this.btxacnhan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btxacnhan.Name = "btxacnhan";
            this.btxacnhan.Size = new System.Drawing.Size(218, 57);
            this.btxacnhan.TabIndex = 15;
            this.btxacnhan.Text = "Xác Nhận";
            this.btxacnhan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btxacnhan.Click += new System.EventHandler(this.btxacnhan_Click);
            // 
            // tbxnmk
            // 
            this.tbxnmk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxnmk.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxnmk.Location = new System.Drawing.Point(333, 324);
            this.tbxnmk.Margin = new System.Windows.Forms.Padding(4);
            this.tbxnmk.Name = "tbxnmk";
            this.tbxnmk.Size = new System.Drawing.Size(325, 33);
            this.tbxnmk.TabIndex = 12;
            // 
            // tbdmkt
            // 
            this.tbdmkt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbdmkt.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbdmkt.Location = new System.Drawing.Point(333, 258);
            this.tbdmkt.Margin = new System.Windows.Forms.Padding(4);
            this.tbdmkt.Name = "tbdmkt";
            this.tbdmkt.Size = new System.Drawing.Size(325, 33);
            this.tbdmkt.TabIndex = 13;
            // 
            // tbmkht
            // 
            this.tbmkht.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbmkht.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmkht.Location = new System.Drawing.Point(333, 193);
            this.tbmkht.Margin = new System.Windows.Forms.Padding(4);
            this.tbmkht.Name = "tbmkht";
            this.tbmkht.Size = new System.Drawing.Size(325, 33);
            this.tbmkht.TabIndex = 14;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(72, 332);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(194, 27);
            this.label5.TabIndex = 8;
            this.label5.Text = "Xác nhận mật khẩu";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(72, 267);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(198, 27);
            this.label4.TabIndex = 9;
            this.label4.Text = "Đổi mật khẩu thành";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(72, 202);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(177, 27);
            this.label3.TabIndex = 10;
            this.label3.Text = "Mật khẩu hiện tại";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(72, 137);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 27);
            this.label2.TabIndex = 11;
            this.label2.Text = "Tên tài khoản";
            // 
            // cbtentaikhoan
            // 
            this.cbtentaikhoan.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbtentaikhoan.FormattingEnabled = true;
            this.cbtentaikhoan.Location = new System.Drawing.Point(333, 127);
            this.cbtentaikhoan.Margin = new System.Windows.Forms.Padding(4);
            this.cbtentaikhoan.Name = "cbtentaikhoan";
            this.cbtentaikhoan.Size = new System.Drawing.Size(324, 35);
            this.cbtentaikhoan.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(44, 46);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(679, 51);
            this.label1.TabIndex = 6;
            this.label1.Text = "Sửa Thông Tin Mật Khẩu";
            // 
            // FormDoiMatKhau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(759, 523);
            this.Controls.Add(this.btxacnhan);
            this.Controls.Add(this.tbxnmk);
            this.Controls.Add(this.tbdmkt);
            this.Controls.Add(this.tbmkht);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbtentaikhoan);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FormDoiMatKhau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDoiMatKhau";
            this.Load += new System.EventHandler(this.FormDoiMatKhau_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btxacnhan;
        private System.Windows.Forms.TextBox tbxnmk;
        private System.Windows.Forms.TextBox tbdmkt;
        private System.Windows.Forms.TextBox tbmkht;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbtentaikhoan;
        private System.Windows.Forms.Label label1;
    }
}