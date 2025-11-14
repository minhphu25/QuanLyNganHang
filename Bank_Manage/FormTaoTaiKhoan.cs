using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using OfficeOpenXml;
using Excel = Microsoft.Office.Interop.Excel;

namespace Bank_Manage
{
    public partial class FormTaoTaiKhoan : Form
    {
        DataProvider dataProvider = new DataProvider();
        public FormTaoTaiKhoan()
        {
            InitializeComponent();
            Init();
        }

        private void btdangnhap_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormDangNhap fdn = new FormDangNhap();
            fdn.ShowDialog();
        }

        private void FormTaoTaiKhoan_Load(object sender, EventArgs e)
        {

        }
        private void Init()
        {
            load_dgvtao();
        }
        private void load_dgvtao()
        {
            DataTable dt = new DataTable();
            StringBuilder query = new StringBuilder("SELECT tentaikhoan AS [Tên tài khoản]");
            query.Append(", chitiettaikhoan.sotaikhoan as [Số tài khoản]");
            query.Append(", taikhoan.matkhau as [Mật khẩu]");
            query.Append(", loaitaikhoan.loaitaikhoan as [Loại tài khoản]");
            query.Append(", email as [Địa chỉ email]");
            query.Append(", gioitinh as [Giới tính]");
            query.Append(", cccd as [Số CCCD]");
            query.Append(", sdt as [Số điện thoại]");
            query.Append(", ngaysinh as [Ngày sinh]");
            query.Append(", quoctich as [Quốc tịch]");
            query.Append(", nghenghiep as [Nghề nghiệp]");
            query.Append(", anhdaidien as [Ảnh đại diện]");
            query.Append(" FROM chitiettaikhoan, loaitaikhoan, taikhoan ");
            query.Append("WHERE chitiettaikhoan.sotaikhoan = taikhoan.sotaikhoan");
            query.Append(" AND loaitaikhoan.maloai = taikhoan.maloai");

            dt = dataProvider.excQuery(query.ToString());
            dgvtao.DataSource = dt;

            dgvtao.Columns["Mật khẩu"].Visible = false;
            dgvtao.Columns["Ảnh đại diện"].Visible = false;
        }

        private void dgvtao_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowId = e.RowIndex;
            if (rowId < 0)
            {
                rowId = 0;
            }
            if (rowId >= dgvtao.Rows.Count)
            {
                return;
            }
            DataGridViewRow row = dgvtao.Rows[rowId];
            tbttk.Text = row.Cells[0].Value.ToString();
            tbstk.Text = row.Cells[1].Value.ToString();
            tbmk.Text = row.Cells[2].Value.ToString();
            cbltk.Text = row.Cells[3].Value.ToString();
            tbdce.Text = row.Cells[4].Value.ToString();
            string gt = row.Cells[5].Value.ToString();
            if(gt == "Nam")
            {
                rbnam.Checked = true;
            }
            else if (gt == "Nữ")
            {
                rbnu.Checked = true;
            }
            tbsocccd.Text = row.Cells[6].Value.ToString();
            tbsdt.Text = row.Cells[7].Value.ToString();
            dtpns.Text = row.Cells[8].Value.ToString();
            cbqt.Text = row.Cells[9].Value.ToString();
            cbnn.Text = row.Cells[10].Value.ToString();
            string add = row.Cells[11].Value.ToString();
            if (!string.IsNullOrEmpty(add) && System.IO.File.Exists(add))
            {
                pbanh.Image = Image.FromFile(add);
                pbanh.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void bttaomoi_Click(object sender, EventArgs e)
        {
            tbttk.Clear();
            tbstk.Clear();
            tbmk.Clear();
            cbltk.SelectedIndex = -1;
            tbdce.Clear();
            rbnam.Checked = false;
            rbnu.Checked = false;
            tbsocccd.Clear();
            tbsdt.Clear();
            dtpns.Value = DateTime.Now;
            cbqt.SelectedIndex = -1; 
            cbnn.SelectedIndex = -1; 
            pbanh.Image = null;
        }
        private void bttaianh_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pbanh.Image = Image.FromFile(openFileDialog1.FileName);
                pbanh.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }
        private void bttaotaikhoan_Click(object sender, EventArgs e)
        {
            string ttk = tbttk.Text;
            string stk = tbstk.Text;
            string mk = tbmk.Text;
            string ltk = cbltk.Text;
            string email = tbdce.Text;
            string cccd = tbsocccd.Text;
            string sdt = tbsdt.Text;
            string ns = this.dtpns.Value.ToString("yyyy-MM-dd");
            string qt = cbqt.Text;
            string nn = cbnn.Text;
            string anhdd = openFileDialog1.FileName;
            try
            {
                if (string.IsNullOrEmpty(ttk) || string.IsNullOrEmpty(stk) || string.IsNullOrEmpty
                (mk) || string.IsNullOrEmpty(ltk) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(cccd) || string.IsNullOrEmpty(ns) || string.IsNullOrEmpty(qt) ||
                string.IsNullOrEmpty(nn) || !rbnam.Checked && !rbnu.Checked || pbanh.Image == null)
                {
                    MessageBox.Show("Các trường không được để trống.\n Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                else
                {
                    StringBuilder query1 = new StringBuilder("INSERT INTO loaitaikhoan(loaitaikhoan) VALUES(");
                    query1.Append("N'" + ltk + "')");
                    int dt = dataProvider.excNonQuery(query1.ToString());

                    StringBuilder query2 = new StringBuilder("INSERT INTO taikhoan(sotaikhoan, matkhau, maloai) VALUES(");
                    query2.Append("'" + stk + "',");
                    query2.Append("N'" + mk + "',");
                    query2.Append("(SELECT TOP 1 maloai FROM loaitaikhoan WHERE loaitaikhoan = N'" + ltk + "'))");
                    dt = dataProvider.excNonQuery(query2.ToString());

                    StringBuilder query = new StringBuilder("INSERT INTO chitiettaikhoan" +
                    "(tentaikhoan, sotaikhoan, email, gioitinh, cccd, sdt, ngaysinh, quoctich, nghenghiep, anhdaidien) VALUES(");
                    query.Append("N'" + ttk + "',");
                    query.Append("'" + stk + "',");
                    query.Append("N'" + email + "',");
                    if (rbnam.Checked)
                    {
                        query.Append("' Nam',");
                    }
                    else if (rbnu.Checked)
                    {
                        query.Append("' Nữ',");
                    }
                    query.Append("'" + cccd + "',");
                    query.Append("'" + sdt + "',");
                    query.Append("'" + ns + "',");
                    query.Append("N'" + qt + "',");
                    query.Append("N'" + nn + "',");
                    query.Append("N'" + anhdd.Replace("'", "''") + "')");
                    dt = dataProvider.excNonQuery(query.ToString());

                    load_dgvtao();
                    MessageBox.Show("Tạo tài khoản thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tạo tài khoản thất bại" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btanmatkhau_Click(object sender, EventArgs e)
        {
            if (tbmk.UseSystemPasswordChar)
            {
                tbmk.UseSystemPasswordChar = false;
            }
            else
            {
                tbmk.UseSystemPasswordChar = true;
            }
        }

        private void ExportExcel(string path)
        {
            Excel.Application application = new Excel.Application();
            application.Workbooks.Add(Type.Missing);

            int d = 1;
            for (int i = 0; i < dgvtao.Columns.Count; i++)
            {
                string header = dgvtao.Columns[i].HeaderText;
                if (header != "Mật khẩu" && header != "Ảnh đại diện")
                {
                    application.Cells[1, d] = header;
                    d++;
                }
            }

            // Ghi dữ liệu
            for (int i = 0; i < dgvtao.Rows.Count; i++)
            {
                d = 1; 
                for (int j = 0; j < dgvtao.Columns.Count; j++)
                {
                    string header = dgvtao.Columns[j].HeaderText;
                    if (header != "Mật khẩu" && header != "Ảnh đại diện")
                    {
                        object gt = dgvtao.Rows[i].Cells[j].Value;
                        application.Cells[i + 2, d] = gt != null ? "'" + gt.ToString() : "";
                        d++;
                    }
                }
            }

            application.Columns.AutoFit();
            application.ActiveWorkbook.SaveCopyAs(path);
            application.ActiveWorkbook.Saved = true;
            application.Quit();


        }

        private void btexcel_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Excel Files|*.xlsx";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportExcel(saveFileDialog1.FileName);
                    MessageBox.Show("Xuất file thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Xuất file thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}