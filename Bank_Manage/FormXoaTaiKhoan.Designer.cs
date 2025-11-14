namespace Bank_Manage
{
    partial class FormXoaTaiKhoan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormXoaTaiKhoan));
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgvxoa = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btkiemtra = new Guna.UI2.WinForms.Guna2Button();
            this.cbsotaikhoan = new System.Windows.Forms.ComboBox();
            this.cbtentaikhoan = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btxoataikhoan = new Guna.UI2.WinForms.Guna2Button();
            this.lbsocccd = new System.Windows.Forms.Label();
            this.lbdce = new System.Windows.Forms.Label();
            this.lbstk = new System.Windows.Forms.Label();
            this.lbttk = new System.Windows.Forms.Label();
            this.pbanh = new System.Windows.Forms.PictureBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvxoa)).BeginInit();
            this.panel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbanh)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Silver;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1095, 46);
            this.label1.TabIndex = 5;
            this.label1.Text = "Xóa tài khoản ngân hàng";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 46);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1095, 576);
            this.panel1.TabIndex = 6;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.groupBox3);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(421, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(674, 576);
            this.panel4.TabIndex = 1;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dgvxoa);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.Color.Blue;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(674, 576);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Danh sách";
            // 
            // dgvxoa
            // 
            this.dgvxoa.AllowUserToAddRows = false;
            this.dgvxoa.AllowUserToDeleteRows = false;
            this.dgvxoa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvxoa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvxoa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvxoa.Location = new System.Drawing.Point(4, 30);
            this.dgvxoa.Margin = new System.Windows.Forms.Padding(4);
            this.dgvxoa.Name = "dgvxoa";
            this.dgvxoa.RowHeadersWidth = 51;
            this.dgvxoa.Size = new System.Drawing.Size(666, 543);
            this.dgvxoa.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.groupBox2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(421, 576);
            this.panel3.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btkiemtra);
            this.groupBox2.Controls.Add(this.cbsotaikhoan);
            this.groupBox2.Controls.Add(this.cbtentaikhoan);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(421, 576);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Kiểm tra tài khoản cần xóa";
            // 
            // btkiemtra
            // 
            this.btkiemtra.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btkiemtra.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btkiemtra.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btkiemtra.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btkiemtra.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btkiemtra.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btkiemtra.ForeColor = System.Drawing.Color.Black;
            this.btkiemtra.Image = ((System.Drawing.Image)(resources.GetObject("btkiemtra.Image")));
            this.btkiemtra.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btkiemtra.Location = new System.Drawing.Point(180, 194);
            this.btkiemtra.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btkiemtra.Name = "btkiemtra";
            this.btkiemtra.Size = new System.Drawing.Size(208, 57);
            this.btkiemtra.TabIndex = 9;
            this.btkiemtra.Text = "Kiểm Tra";
            this.btkiemtra.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btkiemtra.Click += new System.EventHandler(this.btkiemtra_Click);
            // 
            // cbsotaikhoan
            // 
            this.cbsotaikhoan.FormattingEnabled = true;
            this.cbsotaikhoan.Location = new System.Drawing.Point(189, 71);
            this.cbsotaikhoan.Margin = new System.Windows.Forms.Padding(4);
            this.cbsotaikhoan.Name = "cbsotaikhoan";
            this.cbsotaikhoan.Size = new System.Drawing.Size(199, 35);
            this.cbsotaikhoan.TabIndex = 3;
            // 
            // cbtentaikhoan
            // 
            this.cbtentaikhoan.FormattingEnabled = true;
            this.cbtentaikhoan.Location = new System.Drawing.Point(188, 134);
            this.cbtentaikhoan.Margin = new System.Windows.Forms.Padding(4);
            this.cbtentaikhoan.Name = "cbtentaikhoan";
            this.cbtentaikhoan.Size = new System.Drawing.Size(199, 35);
            this.cbtentaikhoan.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 142);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 27);
            this.label3.TabIndex = 0;
            this.label3.Text = "Tên tài khoản";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 81);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 27);
            this.label2.TabIndex = 0;
            this.label2.Text = "Số tài khoản";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 365);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1095, 257);
            this.panel2.TabIndex = 7;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btxoataikhoan);
            this.groupBox1.Controls.Add(this.lbsocccd);
            this.groupBox1.Controls.Add(this.lbdce);
            this.groupBox1.Controls.Add(this.lbstk);
            this.groupBox1.Controls.Add(this.lbttk);
            this.groupBox1.Controls.Add(this.pbanh);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Blue;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(1095, 257);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tìm kiếm tài khoản";
            // 
            // btxoataikhoan
            // 
            this.btxoataikhoan.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btxoataikhoan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btxoataikhoan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btxoataikhoan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btxoataikhoan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btxoataikhoan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btxoataikhoan.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btxoataikhoan.ForeColor = System.Drawing.Color.Black;
            this.btxoataikhoan.Image = ((System.Drawing.Image)(resources.GetObject("btxoataikhoan.Image")));
            this.btxoataikhoan.ImageSize = new System.Drawing.Size(23, 23);
            this.btxoataikhoan.Location = new System.Drawing.Point(795, 164);
            this.btxoataikhoan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btxoataikhoan.Name = "btxoataikhoan";
            this.btxoataikhoan.Size = new System.Drawing.Size(293, 80);
            this.btxoataikhoan.TabIndex = 11;
            this.btxoataikhoan.Text = "Xóa Tài Khoản";
            this.btxoataikhoan.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.btxoataikhoan.Click += new System.EventHandler(this.btxoataikhoan_Click);
            // 
            // lbsocccd
            // 
            this.lbsocccd.BackColor = System.Drawing.Color.White;
            this.lbsocccd.Location = new System.Drawing.Point(367, 183);
            this.lbsocccd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbsocccd.Name = "lbsocccd";
            this.lbsocccd.Size = new System.Drawing.Size(221, 30);
            this.lbsocccd.TabIndex = 2;
            // 
            // lbdce
            // 
            this.lbdce.BackColor = System.Drawing.Color.White;
            this.lbdce.Location = new System.Drawing.Point(367, 128);
            this.lbdce.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbdce.Name = "lbdce";
            this.lbdce.Size = new System.Drawing.Size(221, 30);
            this.lbdce.TabIndex = 2;
            // 
            // lbstk
            // 
            this.lbstk.BackColor = System.Drawing.Color.White;
            this.lbstk.Location = new System.Drawing.Point(367, 78);
            this.lbstk.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbstk.Name = "lbstk";
            this.lbstk.Size = new System.Drawing.Size(221, 30);
            this.lbstk.TabIndex = 2;
            // 
            // lbttk
            // 
            this.lbttk.BackColor = System.Drawing.Color.White;
            this.lbttk.Location = new System.Drawing.Point(367, 30);
            this.lbttk.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbttk.Name = "lbttk";
            this.lbttk.Size = new System.Drawing.Size(221, 30);
            this.lbttk.TabIndex = 2;
            // 
            // pbanh
            // 
            this.pbanh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pbanh.Location = new System.Drawing.Point(25, 33);
            this.pbanh.Margin = new System.Windows.Forms.Padding(4);
            this.pbanh.Name = "pbanh";
            this.pbanh.Size = new System.Drawing.Size(144, 180);
            this.pbanh.TabIndex = 1;
            this.pbanh.TabStop = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(20, 217);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(144, 27);
            this.label12.TabIndex = 0;
            this.label12.Text = "Profile Picture";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(176, 33);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(145, 27);
            this.label5.TabIndex = 0;
            this.label5.Text = "Tên tài khoản:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(176, 187);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 27);
            this.label7.TabIndex = 0;
            this.label7.Text = "Số CCCD:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(175, 132);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 27);
            this.label6.TabIndex = 0;
            this.label6.Text = "Địa chỉ email:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(176, 81);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(134, 27);
            this.label4.TabIndex = 0;
            this.label4.Text = "Số tài khoản:";
            // 
            // FormXoaTaiKhoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1095, 622);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormXoaTaiKhoan";
            this.Text = "FormXoaTaiKhoan";
            this.Load += new System.EventHandler(this.FormXoaTaiKhoan_Load);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvxoa)).EndInit();
            this.panel3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbanh)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.GroupBox groupBox2;
        private Guna.UI2.WinForms.Guna2Button btkiemtra;
        private System.Windows.Forms.ComboBox cbsotaikhoan;
        private System.Windows.Forms.ComboBox cbtentaikhoan;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dgvxoa;
        private System.Windows.Forms.GroupBox groupBox1;
        private Guna.UI2.WinForms.Guna2Button btxoataikhoan;
        private System.Windows.Forms.Label lbsocccd;
        private System.Windows.Forms.Label lbdce;
        private System.Windows.Forms.Label lbstk;
        private System.Windows.Forms.Label lbttk;
        private System.Windows.Forms.PictureBox pbanh;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
    }
}