using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Manage
{
    public partial class FormDangNhap : Form
    {
        DataProvider dataProvider = new DataProvider();
        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            FormQuenMatKhau fqmk = new FormQuenMatKhau();
            fqmk.ShowDialog();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            FormTaoTaiKhoan fttk = new FormTaoTaiKhoan();
            fttk.ShowDialog();
        }

        private void btdangnhap_Click(object sender, EventArgs e)
        {
            string ttk = tbttk.Text;
            string mk = tbmk.Text;

            if (string.IsNullOrEmpty(ttk) || string.IsNullOrEmpty(mk))
            {
                MessageBox.Show("Tên tài khoản và mật khẩu không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                StringBuilder query = new StringBuilder("Select * from quantrivien ");
                query.Append("Where tentaikhoan = '" + ttk + "' ");
                query.Append("And matkhau = '" + mk + "' ");

                DataTable dt = new DataTable();
                dt = dataProvider.excQuery(query.ToString());

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Đăng nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    Form1 f1 = new Form1();
                    f1.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Tên tài khoản hoặc mật khẩu không đúng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đăng nhập thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormDangNhap_Load(object sender, EventArgs e)
        {

        }
    }
}
