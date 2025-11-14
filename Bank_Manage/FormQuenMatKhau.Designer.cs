namespace Bank_Manage
{
    partial class FormQuenMatKhau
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormQuenMatKhau));
            this.label3 = new System.Windows.Forms.Label();
            this.btquaylai = new Guna.UI2.WinForms.Guna2Button();
            this.btkhoiphuc = new Guna.UI2.WinForms.Guna2Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tbsocccd = new System.Windows.Forms.TextBox();
            this.tbemail = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbmk = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(233, 206);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(600, 46);
            this.label3.TabIndex = 14;
            this.label3.Text = "Lấy Lại Mật Khẩu";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btquaylai
            // 
            this.btquaylai.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btquaylai.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btquaylai.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btquaylai.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btquaylai.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btquaylai.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btquaylai.ForeColor = System.Drawing.Color.Black;
            this.btquaylai.Image = ((System.Drawing.Image)(resources.GetObject("btquaylai.Image")));
            this.btquaylai.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btquaylai.ImageSize = new System.Drawing.Size(24, 24);
            this.btquaylai.Location = new System.Drawing.Point(790, 425);
            this.btquaylai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btquaylai.Name = "btquaylai";
            this.btquaylai.Size = new System.Drawing.Size(214, 79);
            this.btquaylai.TabIndex = 12;
            this.btquaylai.Text = "Quay Lại";
            this.btquaylai.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btquaylai.Click += new System.EventHandler(this.btquaylai_Click);
            // 
            // btkhoiphuc
            // 
            this.btkhoiphuc.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btkhoiphuc.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btkhoiphuc.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btkhoiphuc.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btkhoiphuc.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btkhoiphuc.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btkhoiphuc.ForeColor = System.Drawing.Color.Black;
            this.btkhoiphuc.Image = ((System.Drawing.Image)(resources.GetObject("btkhoiphuc.Image")));
            this.btkhoiphuc.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btkhoiphuc.ImageSize = new System.Drawing.Size(24, 24);
            this.btkhoiphuc.Location = new System.Drawing.Point(790, 321);
            this.btkhoiphuc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btkhoiphuc.Name = "btkhoiphuc";
            this.btkhoiphuc.Size = new System.Drawing.Size(214, 79);
            this.btkhoiphuc.TabIndex = 13;
            this.btkhoiphuc.Text = "Khôi Phục";
            this.btkhoiphuc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btkhoiphuc.Click += new System.EventHandler(this.btkhoiphuc_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1067, 203);
            this.panel1.TabIndex = 10;
            // 
            // tbsocccd
            // 
            this.tbsocccd.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbsocccd.Location = new System.Drawing.Point(292, 373);
            this.tbsocccd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbsocccd.Name = "tbsocccd";
            this.tbsocccd.Size = new System.Drawing.Size(315, 33);
            this.tbsocccd.TabIndex = 8;
            // 
            // tbemail
            // 
            this.tbemail.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbemail.Location = new System.Drawing.Point(292, 321);
            this.tbemail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbemail.Name = "tbemail";
            this.tbemail.Size = new System.Drawing.Size(315, 33);
            this.tbemail.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(136, 379);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 27);
            this.label2.TabIndex = 6;
            this.label2.Text = "Số CCCD";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(136, 327);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 27);
            this.label1.TabIndex = 7;
            this.label1.Text = "Email";
            // 
            // tbmk
            // 
            this.tbmk.BackColor = System.Drawing.Color.Silver;
            this.tbmk.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.tbmk.ForeColor = System.Drawing.Color.Blue;
            this.tbmk.Location = new System.Drawing.Point(141, 463);
            this.tbmk.Name = "tbmk";
            this.tbmk.ReadOnly = true;
            this.tbmk.Size = new System.Drawing.Size(466, 41);
            this.tbmk.TabIndex = 15;
            this.tbmk.Text = "Mật khẩu:";
            // 
            // FormQuenMatKhau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.tbmk);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btquaylai);
            this.Controls.Add(this.btkhoiphuc);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tbsocccd);
            this.Controls.Add(this.tbemail);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormQuenMatKhau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormQuenMatKhau";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2Button btquaylai;
        private Guna.UI2.WinForms.Guna2Button btkhoiphuc;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox tbsocccd;
        private System.Windows.Forms.TextBox tbemail;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbmk;
    }
}