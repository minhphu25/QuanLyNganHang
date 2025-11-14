namespace Bank_Manage
{
    partial class FormTaoTaiKhoan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTaoTaiKhoan));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvtao = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.btanmatkhau = new System.Windows.Forms.Button();
            this.rbnu = new System.Windows.Forms.RadioButton();
            this.rbnam = new System.Windows.Forms.RadioButton();
            this.tbdce = new System.Windows.Forms.TextBox();
            this.tbmk = new System.Windows.Forms.TextBox();
            this.tbstk = new System.Windows.Forms.TextBox();
            this.tbttk = new System.Windows.Forms.TextBox();
            this.cbltk = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.bttaotaikhoan = new Guna.UI2.WinForms.Guna2Button();
            this.bttaomoi = new Guna.UI2.WinForms.Guna2Button();
            this.dtpns = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tbsdt = new System.Windows.Forms.TextBox();
            this.cbnn = new System.Windows.Forms.ComboBox();
            this.cbqt = new System.Windows.Forms.ComboBox();
            this.tbsocccd = new System.Windows.Forms.TextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.bttaianh = new Guna.UI2.WinForms.Guna2Button();
            this.pbanh = new System.Windows.Forms.PictureBox();
            this.btdangnhap = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btexcel = new Guna.UI2.WinForms.Guna2Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvtao)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbanh)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1340, 52);
            this.label1.TabIndex = 1;
            this.label1.Text = "BANK MANAGEMENT";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Silver;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(0, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1340, 46);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tạo tài khoản ngân hàng";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 98);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1340, 622);
            this.panel1.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvtao);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.ForeColor = System.Drawing.Color.Blue;
            this.groupBox1.Location = new System.Drawing.Point(0, 302);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(1340, 320);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh sách tài khoản mới tạo";
            // 
            // dgvtao
            // 
            this.dgvtao.AllowUserToAddRows = false;
            this.dgvtao.AllowUserToDeleteRows = false;
            this.dgvtao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvtao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvtao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvtao.Location = new System.Drawing.Point(4, 30);
            this.dgvtao.Margin = new System.Windows.Forms.Padding(4);
            this.dgvtao.Name = "dgvtao";
            this.dgvtao.RowHeadersWidth = 51;
            this.dgvtao.Size = new System.Drawing.Size(1332, 287);
            this.dgvtao.TabIndex = 0;
            this.dgvtao.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvtao_CellClick);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel4, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1340, 302);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel7);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(4, 4);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(554, 294);
            this.panel2.TabIndex = 0;
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.btanmatkhau);
            this.panel7.Controls.Add(this.rbnu);
            this.panel7.Controls.Add(this.rbnam);
            this.panel7.Controls.Add(this.tbdce);
            this.panel7.Controls.Add(this.tbmk);
            this.panel7.Controls.Add(this.tbstk);
            this.panel7.Controls.Add(this.tbttk);
            this.panel7.Controls.Add(this.cbltk);
            this.panel7.Controls.Add(this.label14);
            this.panel7.Controls.Add(this.label15);
            this.panel7.Controls.Add(this.label16);
            this.panel7.Controls.Add(this.label17);
            this.panel7.Controls.Add(this.label18);
            this.panel7.Controls.Add(this.label19);
            this.panel7.Location = new System.Drawing.Point(0, 0);
            this.panel7.Margin = new System.Windows.Forms.Padding(4);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(555, 294);
            this.panel7.TabIndex = 13;
            // 
            // btanmatkhau
            // 
            this.btanmatkhau.BackColor = System.Drawing.SystemColors.Control;
            this.btanmatkhau.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btanmatkhau.BackgroundImage")));
            this.btanmatkhau.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btanmatkhau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btanmatkhau.Location = new System.Drawing.Point(505, 102);
            this.btanmatkhau.Margin = new System.Windows.Forms.Padding(4);
            this.btanmatkhau.Name = "btanmatkhau";
            this.btanmatkhau.Size = new System.Drawing.Size(45, 34);
            this.btanmatkhau.TabIndex = 47;
            this.btanmatkhau.UseVisualStyleBackColor = false;
            this.btanmatkhau.Click += new System.EventHandler(this.btanmatkhau_Click);
            // 
            // rbnu
            // 
            this.rbnu.AutoSize = true;
            this.rbnu.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbnu.Location = new System.Drawing.Point(324, 238);
            this.rbnu.Margin = new System.Windows.Forms.Padding(4);
            this.rbnu.Name = "rbnu";
            this.rbnu.Size = new System.Drawing.Size(60, 31);
            this.rbnu.TabIndex = 45;
            this.rbnu.TabStop = true;
            this.rbnu.Text = "Nữ";
            this.rbnu.UseVisualStyleBackColor = true;
            // 
            // rbnam
            // 
            this.rbnam.AutoSize = true;
            this.rbnam.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbnam.Location = new System.Drawing.Point(197, 238);
            this.rbnam.Margin = new System.Windows.Forms.Padding(4);
            this.rbnam.Name = "rbnam";
            this.rbnam.Size = new System.Drawing.Size(79, 31);
            this.rbnam.TabIndex = 46;
            this.rbnam.TabStop = true;
            this.rbnam.Text = "Nam";
            this.rbnam.UseVisualStyleBackColor = true;
            // 
            // tbdce
            // 
            this.tbdce.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbdce.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbdce.Location = new System.Drawing.Point(197, 192);
            this.tbdce.Margin = new System.Windows.Forms.Padding(4);
            this.tbdce.Name = "tbdce";
            this.tbdce.Size = new System.Drawing.Size(299, 33);
            this.tbdce.TabIndex = 41;
            // 
            // tbmk
            // 
            this.tbmk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbmk.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmk.Location = new System.Drawing.Point(197, 102);
            this.tbmk.Margin = new System.Windows.Forms.Padding(4);
            this.tbmk.Name = "tbmk";
            this.tbmk.Size = new System.Drawing.Size(299, 33);
            this.tbmk.TabIndex = 42;
            // 
            // tbstk
            // 
            this.tbstk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbstk.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbstk.Location = new System.Drawing.Point(197, 59);
            this.tbstk.Margin = new System.Windows.Forms.Padding(4);
            this.tbstk.Name = "tbstk";
            this.tbstk.Size = new System.Drawing.Size(299, 33);
            this.tbstk.TabIndex = 43;
            // 
            // tbttk
            // 
            this.tbttk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbttk.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbttk.Location = new System.Drawing.Point(197, 20);
            this.tbttk.Margin = new System.Windows.Forms.Padding(4);
            this.tbttk.Name = "tbttk";
            this.tbttk.Size = new System.Drawing.Size(299, 33);
            this.tbttk.TabIndex = 44;
            // 
            // cbltk
            // 
            this.cbltk.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbltk.FormattingEnabled = true;
            this.cbltk.Items.AddRange(new object[] {
            "Tài khoản tiết kiệm",
            "Tài khoản thanh toán",
            "Tài khoản vãng lai",
            "Tài khoản lương",
            "Tài khoản sinh viên",
            "Tài khoản doanh nghiệp",
            "Tài khoản USD",
            "Tài khoản EUR",
            "Tài khoản đầu tư",
            "Tài khoản chứng khoán",
            "Tài khoản vay tín chấp",
            "Tài khoản vay thế chấp",
            "Tài khoản tiết kiệm online",
            "Tài khoản tiết kiệm có kỳ hạn",
            "Tài khoản tiết kiệm không kỳ hạn",
            "Tài khoản thanh toán quốc tế",
            "Tài khoản trả trước",
            "Tài khoản trả sau",
            "Tài khoản cá nhân",
            "Tài khoản chung",
            "Tài khoản người giám hộ",
            "Tài khoản ủy quyền",
            "Tài khoản ký quỹ",
            "Tài khoản giao dịch chứng khoán",
            "Tài khoản giao dịch phái sinh",
            "Tài khoản tiền điện tử",
            "Tài khoản ngân hàng số",
            "Tài khoản sinh hoạt phí",
            "Tài khoản tích lũy hưu trí",
            "Tài khoản đầu tư dài hạn",
            "Tài khoản đầu tư ngắn hạn",
            "Tài khoản nhận lương hưu",
            "Tài khoản nhận trợ cấp",
            "Tài khoản từ thiện",
            "Tài khoản ngoại tệ",
            "Tài khoản tiền mặt",
            "Tài khoản liên kết ví điện tử",
            "Tài khoản giao dịch online",
            "Tài khoản học sinh",
            "Tài khoản tiết kiệm trẻ em",
            "Tài khoản hộ gia đình",
            "Tài khoản công ty TNHH",
            "Tài khoản công ty cổ phần",
            "Tài khoản hợp tác xã",
            "Tài khoản tổ chức phi lợi nhuận",
            "Tài khoản tạm ứng",
            "Tài khoản trả góp",
            "Tài khoản tích điểm",
            "Tài khoản thưởng doanh số"});
            this.cbltk.Location = new System.Drawing.Point(197, 144);
            this.cbltk.Margin = new System.Windows.Forms.Padding(4);
            this.cbltk.Name = "cbltk";
            this.cbltk.Size = new System.Drawing.Size(299, 35);
            this.cbltk.TabIndex = 40;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(12, 240);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(90, 27);
            this.label14.TabIndex = 34;
            this.label14.Text = "Giới tính";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(12, 194);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(131, 27);
            this.label15.TabIndex = 35;
            this.label15.Text = "Địa chỉ email";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(12, 154);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(145, 27);
            this.label16.TabIndex = 36;
            this.label16.Text = "Loại tài khoản";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(12, 110);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(102, 27);
            this.label17.TabIndex = 37;
            this.label17.Text = "Mật khẩu";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(12, 66);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(129, 27);
            this.label18.TabIndex = 38;
            this.label18.Text = "Số tài khoản";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(12, 27);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(140, 27);
            this.label19.TabIndex = 39;
            this.label19.Text = "Tên tài khoản";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel8);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(566, 4);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(554, 294);
            this.panel3.TabIndex = 1;
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.bttaotaikhoan);
            this.panel8.Controls.Add(this.bttaomoi);
            this.panel8.Controls.Add(this.dtpns);
            this.panel8.Controls.Add(this.label13);
            this.panel8.Controls.Add(this.label12);
            this.panel8.Controls.Add(this.label11);
            this.panel8.Controls.Add(this.label10);
            this.panel8.Controls.Add(this.label9);
            this.panel8.Controls.Add(this.tbsdt);
            this.panel8.Controls.Add(this.cbnn);
            this.panel8.Controls.Add(this.cbqt);
            this.panel8.Controls.Add(this.tbsocccd);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel8.Location = new System.Drawing.Point(0, 0);
            this.panel8.Margin = new System.Windows.Forms.Padding(4);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(554, 294);
            this.panel8.TabIndex = 14;
            // 
            // bttaotaikhoan
            // 
            this.bttaotaikhoan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.bttaotaikhoan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.bttaotaikhoan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.bttaotaikhoan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.bttaotaikhoan.FillColor = System.Drawing.Color.Lime;
            this.bttaotaikhoan.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttaotaikhoan.ForeColor = System.Drawing.Color.Black;
            this.bttaotaikhoan.Image = ((System.Drawing.Image)(resources.GetObject("bttaotaikhoan.Image")));
            this.bttaotaikhoan.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.bttaotaikhoan.ImageSize = new System.Drawing.Size(15, 15);
            this.bttaotaikhoan.Location = new System.Drawing.Point(291, 234);
            this.bttaotaikhoan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bttaotaikhoan.Name = "bttaotaikhoan";
            this.bttaotaikhoan.Size = new System.Drawing.Size(224, 52);
            this.bttaotaikhoan.TabIndex = 8;
            this.bttaotaikhoan.Text = "Tạo Tài Khoản";
            this.bttaotaikhoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.bttaotaikhoan.Click += new System.EventHandler(this.bttaotaikhoan_Click);
            // 
            // bttaomoi
            // 
            this.bttaomoi.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.bttaomoi.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.bttaomoi.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.bttaomoi.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.bttaomoi.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.bttaomoi.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttaomoi.ForeColor = System.Drawing.Color.Black;
            this.bttaomoi.Image = ((System.Drawing.Image)(resources.GetObject("bttaomoi.Image")));
            this.bttaomoi.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.bttaomoi.ImageSize = new System.Drawing.Size(23, 23);
            this.bttaomoi.Location = new System.Drawing.Point(35, 234);
            this.bttaomoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bttaomoi.Name = "bttaomoi";
            this.bttaomoi.Size = new System.Drawing.Size(176, 52);
            this.bttaomoi.TabIndex = 9;
            this.bttaomoi.Text = "Tạo Mới";
            this.bttaomoi.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.bttaomoi.Click += new System.EventHandler(this.bttaomoi_Click);
            // 
            // dtpns
            // 
            this.dtpns.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpns.Location = new System.Drawing.Point(215, 100);
            this.dtpns.Margin = new System.Windows.Forms.Padding(4);
            this.dtpns.Name = "dtpns";
            this.dtpns.Size = new System.Drawing.Size(299, 33);
            this.dtpns.TabIndex = 19;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(29, 190);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(136, 27);
            this.label13.TabIndex = 10;
            this.label13.Text = "Nghề nghiệp";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(29, 149);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(100, 27);
            this.label12.TabIndex = 11;
            this.label12.Text = "Quốc tịch";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(29, 105);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(107, 27);
            this.label11.TabIndex = 12;
            this.label11.Text = "Ngày sinh";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(29, 62);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(136, 27);
            this.label10.TabIndex = 13;
            this.label10.Text = "Số điện thoại";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(29, 22);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(95, 27);
            this.label9.TabIndex = 14;
            this.label9.Text = "Số CCCD";
            // 
            // tbsdt
            // 
            this.tbsdt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbsdt.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbsdt.Location = new System.Drawing.Point(215, 54);
            this.tbsdt.Margin = new System.Windows.Forms.Padding(4);
            this.tbsdt.Name = "tbsdt";
            this.tbsdt.Size = new System.Drawing.Size(299, 33);
            this.tbsdt.TabIndex = 17;
            // 
            // cbnn
            // 
            this.cbnn.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbnn.FormattingEnabled = true;
            this.cbnn.Items.AddRange(new object[] {
            "Lập trình viên  ",
            "Kỹ sư phần mềm  ",
            "Thiết kế đồ họa  ",
            "Chuyên viên dữ liệu  ",
            "Giáo viên  ",
            "Bác sĩ  ",
            "Y tá  ",
            "Luật sư  ",
            "Kế toán  ",
            "Nhân viên bán hàng  ",
            "Nhân viên hành chính  ",
            "Quản lý dự án  ",
            "Kỹ thuật viên IT  ",
            "Chuyên viên marketing  ",
            "Nhà báo  ",
            "Nhiếp ảnh gia  ",
            "Kỹ sư xây dựng  ",
            "Kỹ sư điện  ",
            "Thợ sửa xe  ",
            "Thợ điện  ",
            "Thợ mộc  ",
            "Thợ hàn  ",
            "Tài xế  ",
            "Nhân viên giao hàng  ",
            "Công nhân nhà máy  ",
            "Bảo vệ  ",
            "Lễ tân  ",
            "Phục vụ nhà hàng  ",
            "Đầu bếp  ",
            "Pha chế  ",
            "Nhân viên vệ sinh  ",
            "Chuyên viên nhân sự  ",
            "Nhân viên chăm sóc khách hàng  ",
            "Nhân viên thu ngân  ",
            "Chuyên viên phân tích tài chính  ",
            "Nhân viên ngân hàng  ",
            "Phi công  ",
            "Tiếp viên hàng không  ",
            "Hướng dẫn viên du lịch  ",
            "Nhân viên xuất nhập khẩu  ",
            "Nhân viên logistics  ",
            "Biên phiên dịch  ",
            "Nhà thiết kế thời trang  ",
            "Chuyên viên SEO  ",
            "Chuyên gia tâm lý  ",
            "Dược sĩ  ",
            "Nhà khoa học  ",
            "Nhà nghiên cứu thị trường  ",
            "Streamer  ",
            "Nhà sáng tạo nội dung"});
            this.cbnn.Location = new System.Drawing.Point(215, 180);
            this.cbnn.Margin = new System.Windows.Forms.Padding(4);
            this.cbnn.Name = "cbnn";
            this.cbnn.Size = new System.Drawing.Size(299, 35);
            this.cbnn.TabIndex = 15;
            // 
            // cbqt
            // 
            this.cbqt.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbqt.FormattingEnabled = true;
            this.cbqt.Items.AddRange(new object[] {
            "Việt Nam (Vietnam)",
            "Pháp (France)",
            "Mỹ (United States)",
            "Anh (United Kingdom)",
            "Đức (Germany)",
            "Nga (Russia)",
            "Trung Quốc (China)",
            "Nhật Bản (Japan)",
            "Hàn Quốc (South Korea)",
            "Thái Lan (Thailand)",
            "Lào (Laos)",
            "Campuchia (Cambodia)",
            "Singapore (Singapore)",
            "Malaysia (Malaysia)",
            "Indonesia (Indonesia)",
            "Philippines (Philippines)",
            "Ấn Độ (India)",
            "Pakistan (Pakistan)",
            "Úc (Australia)",
            "New Zealand (New Zealand)",
            "Canada (Canada)",
            "Mexico (Mexico)",
            "Brazil (Brazil)",
            "Argentina (Argentina)",
            "Chile (Chile)",
            "Nam Phi (South Africa)",
            "Ai Cập (Egypt)",
            "Thổ Nhĩ Kỳ (Turkey)",
            "Ý (Italy)",
            "Tây Ban Nha (Spain)",
            "Bồ Đào Nha (Portugal)",
            "Hà Lan (Netherlands)",
            "Thụy Sĩ (Switzerland)",
            "Na Uy (Norway)",
            "Thụy Điển (Sweden)",
            "Phần Lan (Finland)",
            "Đan Mạch (Denmark)",
            "Ba Lan (Poland)",
            "Séc (Czech Republic)",
            "Hungary (Hungary)",
            "Ukraine (Ukraine)",
            "Kazakhstan (Kazakhstan)",
            "Ả Rập Xê Út (Saudi Arabia)",
            "Iran (Iran)",
            "Iraq (Iraq)",
            "Syria (Syria)",
            "UAE (United Arab Emirates)",
            "Israel (Israel)",
            "Bangladesh (Bangladesh)",
            "Sri Lanka (Sri Lanka)"});
            this.cbqt.Location = new System.Drawing.Point(215, 139);
            this.cbqt.Margin = new System.Windows.Forms.Padding(4);
            this.cbqt.Name = "cbqt";
            this.cbqt.Size = new System.Drawing.Size(299, 35);
            this.cbqt.TabIndex = 16;
            // 
            // tbsocccd
            // 
            this.tbsocccd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbsocccd.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbsocccd.Location = new System.Drawing.Point(215, 15);
            this.tbsocccd.Margin = new System.Windows.Forms.Padding(4);
            this.tbsocccd.Name = "tbsocccd";
            this.tbsocccd.Size = new System.Drawing.Size(299, 33);
            this.tbsocccd.TabIndex = 18;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.panel5);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(1128, 4);
            this.panel4.Margin = new System.Windows.Forms.Padding(4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(208, 294);
            this.panel4.TabIndex = 2;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.bttaianh);
            this.panel5.Controls.Add(this.pbanh);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel5.Location = new System.Drawing.Point(1, 0);
            this.panel5.Margin = new System.Windows.Forms.Padding(4);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(207, 294);
            this.panel5.TabIndex = 15;
            // 
            // bttaianh
            // 
            this.bttaianh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.bttaianh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.bttaianh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.bttaianh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.bttaianh.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.bttaianh.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttaianh.ForeColor = System.Drawing.Color.Black;
            this.bttaianh.Location = new System.Drawing.Point(32, 201);
            this.bttaianh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bttaianh.Name = "bttaianh";
            this.bttaianh.Size = new System.Drawing.Size(144, 31);
            this.bttaianh.TabIndex = 10;
            this.bttaianh.Text = "Tải Ảnh";
            this.bttaianh.Click += new System.EventHandler(this.bttaianh_Click);
            // 
            // pbanh
            // 
            this.pbanh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pbanh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbanh.Location = new System.Drawing.Point(32, 15);
            this.pbanh.Margin = new System.Windows.Forms.Padding(4);
            this.pbanh.Name = "pbanh";
            this.pbanh.Size = new System.Drawing.Size(144, 180);
            this.pbanh.TabIndex = 9;
            this.pbanh.TabStop = false;
            // 
            // btdangnhap
            // 
            this.btdangnhap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btdangnhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btdangnhap.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btdangnhap.BackgroundImage")));
            this.btdangnhap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btdangnhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btdangnhap.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btdangnhap.Location = new System.Drawing.Point(1280, 0);
            this.btdangnhap.Margin = new System.Windows.Forms.Padding(4);
            this.btdangnhap.Name = "btdangnhap";
            this.btdangnhap.Size = new System.Drawing.Size(60, 50);
            this.btdangnhap.TabIndex = 6;
            this.btdangnhap.UseVisualStyleBackColor = false;
            this.btdangnhap.Click += new System.EventHandler(this.btdangnhap_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.Title = "Kho lưu trữ file ảnh";
            // 
            // btexcel
            // 
            this.btexcel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btexcel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btexcel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btexcel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btexcel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btexcel.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btexcel.ForeColor = System.Drawing.Color.Black;
            this.btexcel.Image = ((System.Drawing.Image)(resources.GetObject("btexcel.Image")));
            this.btexcel.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btexcel.Location = new System.Drawing.Point(4, 0);
            this.btexcel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btexcel.Name = "btexcel";
            this.btexcel.Size = new System.Drawing.Size(193, 52);
            this.btexcel.TabIndex = 10;
            this.btexcel.Text = "Export Excel";
            this.btexcel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btexcel.Click += new System.EventHandler(this.btexcel_Click);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Title = "Kho lưu trữ file excel";
            // 
            // FormTaoTaiKhoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1340, 720);
            this.Controls.Add(this.btexcel);
            this.Controls.Add(this.btdangnhap);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormTaoTaiKhoan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormTaoTaiKhoan";
            this.Load += new System.EventHandler(this.FormTaoTaiKhoan_Load);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvtao)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbanh)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btdangnhap;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvtao;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.RadioButton rbnu;
        private System.Windows.Forms.RadioButton rbnam;
        private System.Windows.Forms.TextBox tbdce;
        private System.Windows.Forms.TextBox tbmk;
        private System.Windows.Forms.TextBox tbstk;
        private System.Windows.Forms.TextBox tbttk;
        private System.Windows.Forms.ComboBox cbltk;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel8;
        private Guna.UI2.WinForms.Guna2Button bttaotaikhoan;
        private Guna.UI2.WinForms.Guna2Button bttaomoi;
        private System.Windows.Forms.DateTimePicker dtpns;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbsdt;
        private System.Windows.Forms.ComboBox cbnn;
        private System.Windows.Forms.ComboBox cbqt;
        private System.Windows.Forms.TextBox tbsocccd;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private Guna.UI2.WinForms.Guna2Button bttaianh;
        private System.Windows.Forms.PictureBox pbanh;
        private System.Windows.Forms.Button btanmatkhau;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private Guna.UI2.WinForms.Guna2Button btexcel;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}