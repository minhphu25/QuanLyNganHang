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
    public partial class FormDoiMatKhau : Form
    {
        DataProvider dataProvider = new DataProvider();
        public FormDoiMatKhau()
        {
            InitializeComponent();
            Init();
        }
        private void Init()
        {
            load_cbttk();
        }
        private void load_cbttk()
        {
            DataTable dt = new DataTable();
            dt = dataProvider.excQuery("select tentaikhoan from chitiettaikhoan");
            cbtentaikhoan.DataSource = dt;
            cbtentaikhoan.DisplayMember = "tentaikhoan";
            cbtentaikhoan.ValueMember = "tentaikhoan";
            cbtentaikhoan.SelectedIndex = -1;
        }
        private void btxacnhan_Click(object sender, EventArgs e)
        {
            string ttk = cbtentaikhoan.Text;
            string mkhientai = tbmkht.Text;
            string doimkthanh = tbdmkt.Text;
            string xacnhanmk = tbxnmk.Text;

            if (string.IsNullOrEmpty(ttk) || string.IsNullOrEmpty(mkhientai) || string.IsNullOrEmpty(doimkthanh) || string.IsNullOrEmpty(xacnhanmk))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (doimkthanh != xacnhanmk)
            {
                MessageBox.Show("Mật khẩu không khớp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            StringBuilder query = new StringBuilder("Select chitiettaikhoan.tentaikhoan, taikhoan.matkhau , taikhoan.sotaikhoan ");
            query.Append("From chitiettaikhoan Join taikhoan ");
            query.Append("On chitiettaikhoan.sotaikhoan = taikhoan.sotaikhoan ");
            query.Append("Where chitiettaikhoan.tentaikhoan = N'" + ttk + "' ");
            query.Append("And taikhoan.matkhau = N'" + mkhientai + "'");
            DataTable dt = new DataTable();
            dt = dataProvider.excQuery(query.ToString());

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Tên tài khoản hoặc mật khẩu không đúng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                string stk = dt.Rows[0]["sotaikhoan"].ToString();
                StringBuilder query1 = new StringBuilder("Update taikhoan set matkhau = N'" + xacnhanmk + "'");
                query1.Append("Where sotaikhoan = N'" + stk + "'");

                int result = dataProvider.excNonQuery(query1.ToString());
                if (result > 0)
                {
                    MessageBox.Show("Đổi mật khẩu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Đổi mật khẩu thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormDoiMatKhau_Load(object sender, EventArgs e)
        {

        }
    }
}
