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
    public partial class FormQuenMatKhau : Form
    {
        DataProvider dataProvider = new DataProvider();
        public FormQuenMatKhau()
        {
            InitializeComponent();
        }

        private void btquaylai_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormDangNhap fdn = new FormDangNhap();
            fdn.ShowDialog();
        }

        private void btkhoiphuc_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            string email = tbemail.Text;
            string cccd = tbsocccd.Text;
            string mk = tbmk.Text;

            if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(cccd))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ email và số cccd!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                StringBuilder query1 = new StringBuilder("Select * from chitiettaikhoan ");
                query1.Append("Where email = '" + email + "'");
                query1.Append("And cccd = '" + cccd + "' ");
                dt = dataProvider.excQuery(query1.ToString());
                if (dt.Rows.Count > 0)
                {
                    string stk = dt.Rows[0]["sotaikhoan"].ToString();
                    string mkmoi = RandomPassword();
                    StringBuilder query2 = new StringBuilder("Update taikhoan set matkhau = N'" + mkmoi + "' where sotaikhoan = N'" + stk +"'");
                    tbmk.Text = mkmoi;
                    dt = dataProvider.excQuery(query2.ToString());
                    MessageBox.Show("Khôi phục mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy tài khoản phù hợp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khôi phục mật khẩu thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string RandomPassword(int length = 10)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            StringBuilder query = new StringBuilder();
            Random random = new Random();
            for (int i = 0; i <length; i++)
            {
                query.Append(chars[random.Next(chars.Length)]);
            }
            return query.ToString();
        }
    }
}
