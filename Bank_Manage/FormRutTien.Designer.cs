namespace Bank_Manage
{
    partial class FormRutTien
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRutTien));
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgvrut = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btkiemtra = new Guna.UI2.WinForms.Guna2Button();
            this.cbsotaikhoan = new System.Windows.Forms.ComboBox();
            this.cbtentaikhoan = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbtime = new System.Windows.Forms.Label();
            this.cbsotiencanrut = new System.Windows.Forms.ComboBox();
            this.btruttien = new Guna.UI2.WinForms.Guna2Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lbttk = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lbsdht = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvrut)).BeginInit();
            this.panel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Silver;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(821, 37);
            this.label1.TabIndex = 3;
            this.label1.Text = "Rút tiền - Trong tài khoản";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(821, 468);
            this.panel1.TabIndex = 4;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.groupBox3);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(316, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(505, 468);
            this.panel4.TabIndex = 1;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dgvrut);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.Color.Blue;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(505, 468);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Danh sách";
            // 
            // dgvrut
            // 
            this.dgvrut.AllowUserToAddRows = false;
            this.dgvrut.AllowUserToDeleteRows = false;
            this.dgvrut.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvrut.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvrut.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvrut.Location = new System.Drawing.Point(3, 24);
            this.dgvrut.Name = "dgvrut";
            this.dgvrut.RowHeadersWidth = 51;
            this.dgvrut.Size = new System.Drawing.Size(499, 232);
            this.dgvrut.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.groupBox2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(316, 468);
            this.panel3.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btkiemtra);
            this.groupBox2.Controls.Add(this.cbsotaikhoan);
            this.groupBox2.Controls.Add(this.cbtentaikhoan);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(316, 468);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tìm kiếm tài khoản";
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
            this.btkiemtra.Location = new System.Drawing.Point(158, 160);
            this.btkiemtra.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btkiemtra.Name = "btkiemtra";
            this.btkiemtra.Size = new System.Drawing.Size(133, 46);
            this.btkiemtra.TabIndex = 9;
            this.btkiemtra.Text = "Kiểm Tra";
            this.btkiemtra.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btkiemtra.Click += new System.EventHandler(this.btkiemtra_Click);
            // 
            // cbsotaikhoan
            // 
            this.cbsotaikhoan.FormattingEnabled = true;
            this.cbsotaikhoan.Location = new System.Drawing.Point(142, 58);
            this.cbsotaikhoan.Name = "cbsotaikhoan";
            this.cbsotaikhoan.Size = new System.Drawing.Size(150, 29);
            this.cbsotaikhoan.TabIndex = 3;
            // 
            // cbtentaikhoan
            // 
            this.cbtentaikhoan.FormattingEnabled = true;
            this.cbtentaikhoan.Location = new System.Drawing.Point(141, 109);
            this.cbtentaikhoan.Name = "cbtentaikhoan";
            this.cbtentaikhoan.Size = new System.Drawing.Size(150, 29);
            this.cbtentaikhoan.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 21);
            this.label3.TabIndex = 0;
            this.label3.Text = "Tên tài khoản";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 66);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 21);
            this.label4.TabIndex = 0;
            this.label4.Text = "Số tài khoản";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbtime);
            this.groupBox1.Controls.Add(this.cbsotiencanrut);
            this.groupBox1.Controls.Add(this.btruttien);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(459, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(362, 209);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Rút tiền";
            // 
            // lbtime
            // 
            this.lbtime.ForeColor = System.Drawing.Color.Red;
            this.lbtime.Location = new System.Drawing.Point(142, 63);
            this.lbtime.Name = "lbtime";
            this.lbtime.Size = new System.Drawing.Size(215, 24);
            this.lbtime.TabIndex = 24;
            // 
            // cbsotiencanrut
            // 
            this.cbsotiencanrut.FormattingEnabled = true;
            this.cbsotiencanrut.Items.AddRange(new object[] {
            "1.000",
            "2.000",
            "5.000",
            "10.000",
            "100.000",
            "200.000",
            "500.000",
            "1.000.000",
            "5.000.000",
            "10.000.000",
            "15.000.000",
            "20.000.000",
            "40.000.000",
            "50.000.000",
            "100.000.000",
            "1.000.000.000"});
            this.cbsotiencanrut.Location = new System.Drawing.Point(142, 21);
            this.cbsotiencanrut.Name = "cbsotiencanrut";
            this.cbsotiencanrut.Size = new System.Drawing.Size(166, 29);
            this.cbsotiencanrut.TabIndex = 23;
            // 
            // btruttien
            // 
            this.btruttien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btruttien.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btruttien.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btruttien.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btruttien.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btruttien.FillColor = System.Drawing.Color.Lime;
            this.btruttien.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btruttien.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btruttien.Image = ((System.Drawing.Image)(resources.GetObject("btruttien.Image")));
            this.btruttien.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btruttien.Location = new System.Drawing.Point(164, 145);
            this.btruttien.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btruttien.Name = "btruttien";
            this.btruttien.Size = new System.Drawing.Size(141, 46);
            this.btruttien.TabIndex = 17;
            this.btruttien.Text = "Rút Tiền";
            this.btruttien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btruttien.Click += new System.EventHandler(this.btruttien_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(12, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 21);
            this.label6.TabIndex = 10;
            this.label6.Text = "Ngày - Giờ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(9, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(125, 21);
            this.label5.TabIndex = 10;
            this.label5.Text = "Số tiền cần rút:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 296);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(821, 209);
            this.panel2.TabIndex = 5;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.groupBox4);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(459, 209);
            this.panel5.TabIndex = 4;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.lbttk);
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Controls.Add(this.label19);
            this.groupBox4.Controls.Add(this.lbsdht);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox4.Location = new System.Drawing.Point(0, 0);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox4.Size = new System.Drawing.Size(459, 209);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Thông tin ghi chú";
            // 
            // lbttk
            // 
            this.lbttk.BackColor = System.Drawing.Color.White;
            this.lbttk.Location = new System.Drawing.Point(169, 26);
            this.lbttk.Name = "lbttk";
            this.lbttk.Size = new System.Drawing.Size(202, 24);
            this.lbttk.TabIndex = 19;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(15, 98);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(110, 20);
            this.label13.TabIndex = 15;
            this.label13.Text = "Số dư hiện tại:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.ForeColor = System.Drawing.Color.Black;
            this.label19.Location = new System.Drawing.Point(15, 29);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(109, 20);
            this.label19.TabIndex = 16;
            this.label19.Text = "Tên tài khoản:";
            // 
            // lbsdht
            // 
            this.lbsdht.BackColor = System.Drawing.SystemColors.Window;
            this.lbsdht.ForeColor = System.Drawing.Color.Red;
            this.lbsdht.Location = new System.Drawing.Point(169, 98);
            this.lbsdht.Name = "lbsdht";
            this.lbsdht.Size = new System.Drawing.Size(202, 24);
            this.lbsdht.TabIndex = 18;
            // 
            // FormRutTien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(821, 505);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormRutTien";
            this.Text = "FormRutTien";
            this.Load += new System.EventHandler(this.FormRutTien_Load);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvrut)).EndInit();
            this.panel3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.GroupBox groupBox2;
        private Guna.UI2.WinForms.Guna2Button btkiemtra;
        private System.Windows.Forms.ComboBox cbsotaikhoan;
        private System.Windows.Forms.ComboBox cbtentaikhoan;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dgvrut;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbtime;
        private System.Windows.Forms.ComboBox cbsotiencanrut;
        private Guna.UI2.WinForms.Guna2Button btruttien;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lbttk;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lbsdht;
    }
}