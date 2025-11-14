using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Manage
{
    public partial class FormXoaTaiKhoan : Form
    {
        DataProvider dataProvider = new DataProvider();
        public FormXoaTaiKhoan()
        {
            InitializeComponent();
            Init();
        }
        private void Init()
        {
            load_cbstk();
            load_cbttk();
            load_dgvxoa();
        }
        private void load_cbstk()
        {
            DataTable dt = new DataTable();
            dt = dataProvider.excQuery("SELECT * FROM taikhoan");
            cbsotaikhoan.DataSource = dt;
            cbsotaikhoan.DisplayMember = "sotaikhoan";
            cbsotaikhoan.ValueMember = "sotaikhoan";
            cbsotaikhoan.SelectedIndex = -1;
        }
        private void load_cbttk()
        {
            DataTable dt = new DataTable();
            dt = dataProvider.excQuery("SELECT * FROM chitiettaikhoan");
            cbtentaikhoan.DataSource = dt;
            cbtentaikhoan.DisplayMember = "tentaikhoan";
            cbtentaikhoan.ValueMember = "tentaikhoan";
            cbtentaikhoan.SelectedIndex = -1;
        }
        private void load_dgvxoa()
        {
            DataTable dt = new DataTable();
            StringBuilder query = new StringBuilder("Select tentaikhoan as [Tên tài khoản]");
            query.Append(", sotaikhoan as [Số tài khoản]");
            query.Append(", email as [Địa chỉ email]");
            query.Append(", cccd as [Số CCCD]");
            query.Append(", ngaysinh as [Ngày sinh]");
            query.Append(" from chitiettaikhoan");

            dt = dataProvider.excQuery(query.ToString());
            dgvxoa.DataSource = dt;
        }
        private void btkiemtra_Click(object sender, EventArgs e)
        {
            string stk = cbsotaikhoan.Text;
            string ttk = cbtentaikhoan.Text;

            StringBuilder query = new StringBuilder();
            if (!string.IsNullOrEmpty(stk))
            {
                query.Append("select * from chitiettaikhoan where sotaikhoan = N'" + stk + "'");
            }
            else if (!string.IsNullOrEmpty(ttk))
            {
                query.Append("select * from chitiettaikhoan where tentaikhoan = N'" + ttk + "'");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một trong hai tiêu chí để kiểm tra!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataTable dt = new DataTable();
            dt = dataProvider.excQuery(query.ToString());
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                lbttk.Text = row["tentaikhoan"].ToString();
                lbstk.Text = row["sotaikhoan"].ToString();
                lbdce.Text = row["email"].ToString();
                lbsocccd.Text = row["cccd"].ToString();
                string addpath = row["anhdaidien"].ToString();
                if (File.Exists(addpath))
                {
                    pbanh.Image = Image.FromFile(addpath);
                    pbanh.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    pbanh.Image = null;
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy tài khoản cần tìm", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btxoataikhoan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbttk.Text) && string.IsNullOrEmpty(lbstk.Text) && string.IsNullOrEmpty(lbdce.Text) && string.IsNullOrEmpty(lbsocccd.Text))
            {
                MessageBox.Show("Vui lòng kiểm tra tài khoản trước khi xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này không", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string stk = lbstk.Text;
                string ttk = lbttk.Text;
                StringBuilder query = new StringBuilder();
                if (!string.IsNullOrEmpty(stk))
                {
                    query.Append("Delete from chitiettaikhoan where sotaikhoan = N'" + stk + "';");
                    query.Append("Delete from taikhoan where sotaikhoan = N'" + stk + "';");
                }
                if (!string.IsNullOrEmpty(ttk))
                {
                    DataTable dt = new DataTable();
                    dt = dataProvider.excQuery("Select sotaikhoan from chitiettaikhoan where tentaikhoan = '" + ttk + "'");
                    if (dt.Rows.Count >0)
                    {
                        stk = dt.Rows[0]["sotaikhoan"].ToString();
                        query.Append("Delete from chitiettaikhoan where tentaikhoan = N'" + ttk + "';");
                        query.Append("Delete from taikhoan where sotaikhoan = N'" + stk + "';");
                    }
                }
                int dt1 = dataProvider.excNonQuery(query.ToString());
                if (dt1 > 0)
                {
                    MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lbttk.Text = "";
                    lbstk.Text = "";
                    lbdce.Text = "";
                    lbsocccd.Text = "";
                    cbsotaikhoan.SelectedIndex = -1;
                    cbtentaikhoan.SelectedIndex = -1;
                    pbanh.Image = null;
                    load_dgvxoa();
                }
            }
            load_cbstk();
            load_cbttk();
        }

        private void FormXoaTaiKhoan_Load(object sender, EventArgs e)
        {

        }
    }
}
