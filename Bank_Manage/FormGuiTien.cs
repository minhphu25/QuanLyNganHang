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
using System.Globalization;

namespace Bank_Manage
{
    public partial class FormGuiTien : Form
    {
        DataProvider dataProvider = new DataProvider();
        public FormGuiTien()
        {
            InitializeComponent();
            Init();
        }
        private void FormGuiTien_Load(object sender, EventArgs e)
        {

        }
        private void Init()
        {
            load_dgvgui();
            load_cbstk();
            load_cbttk();
            //cbsotienmuongui.Items.Clear();
            //cbsotienmuongui.Items.Add("50000");
            //cbsotienmuongui.Items.Add("100000");
            //cbsotienmuongui.Items.Add("200000");
            //cbsotienmuongui.Items.Add("500000");
            //cbsotienmuongui. Items.Add("1000000");
            //cbsotienmuongui.Items.Add("2000000");
            //cbsotienmuongui.Items.Add("5000000");
            //cbsotienmuongui.Text = "";
        }
        private void load_dgvgui()
        {
            DataTable dt = new DataTable();
            StringBuilder query = new StringBuilder("Select tentaikhoan as [Tên tài khoản]");
            query.Append(", chitiettaikhoan.sotaikhoan as [Số tài khoản]");
            query.Append(", cccd as [Số CCCD]");
            query.Append(", isnull(taikhoan.sotienhientai, 0) as [Số tiền hiện tại]");
            query.Append("from chitiettaikhoan, taikhoan ");
            query.Append("Where chitiettaikhoan.sotaikhoan = taikhoan.sotaikhoan");
            dt = dataProvider.excQuery(query.ToString());
            dgvgui.DataSource = dt;
        }
        private void load_cbstk()
        {
            DataTable dt = new DataTable();
            dt = dataProvider.excQuery("Select * from chitiettaikhoan");
            cbsotaikhoan.DataSource = dt;
            cbsotaikhoan.DisplayMember = "sotaikhoan";
            cbsotaikhoan.ValueMember = "sotaikhoan";
            cbsotaikhoan.SelectedIndex = -1;
        }
        private void load_cbttk()
        {
            DataTable dt = new DataTable();
            dt = dataProvider.excQuery("Select * from chitiettaikhoan");
            cbtentaikhoan.DataSource = dt;
            cbtentaikhoan.DisplayMember = "tentaikhoan";
            cbtentaikhoan.ValueMember = "tentaikhoan";
            cbtentaikhoan.SelectedIndex = -1;
        }
        private void btkiemtra_Click(object sender, EventArgs e)
        {
            string stk = cbsotaikhoan.Text;
            string ttk = cbtentaikhoan.Text;

            StringBuilder query = new StringBuilder();
            query.Append("Select chitiettaikhoan.*, taikhoan.sotienhientai ");
            query.Append("From chitiettaikhoan join taikhoan ");
            query.Append("on chitiettaikhoan.sotaikhoan = taikhoan.sotaikhoan ");
            if (!string.IsNullOrEmpty(stk))
            {
                query.Append("Where chitiettaikhoan.sotaikhoan = N'" + stk + "'");
            }
            else if (!string.IsNullOrEmpty(ttk))
            {
                query.Append("Where chitiettaikhoan.tentaikhoan = N'" + ttk + "'");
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

                if (row["sotienhientai"] != DBNull.Value)
                {
                    float sotien = Convert.ToSingle(row["sotienhientai"]);
                    lbstht.Text = sotien.ToString("N0") + "VNĐ";
                }
                else
                {
                    lbstht.Text = "0 VNĐ";
                }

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
        }

        private void btguitien_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbttk.Text) && string.IsNullOrEmpty(lbstk.Text) && string.IsNullOrEmpty(lbdce.Text) && string.IsNullOrEmpty(lbsocccd.Text))
            {
                MessageBox.Show("Vui lòng kiểm tra tài khoản trước khi gửi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(cbsotienmuongui.Text))
            {
                MessageBox.Show("Vui lòng chọn số tiền muốn gửi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StringBuilder query = new StringBuilder("Select sotienhientai from taikhoan where sotaikhoan = " + lbstk.Text + "");
            DataTable dt = new DataTable();
            dt = dataProvider.excQuery(query.ToString());

            float sotienmuongui = 0;
            float.TryParse(cbsotienmuongui.Text, out sotienmuongui);
            float sotienhientai = 0;
            float.TryParse(dt.Rows[0]["sotienhientai"].ToString(), out sotienhientai);
            float sotienmoi = sotienhientai + sotienmuongui;

            StringBuilder query1 = new StringBuilder("Update taikhoan set sotienhientai = " + sotienmoi.ToString(CultureInfo.InvariantCulture) + " where sotaikhoan = " + lbstk.Text + "");
            int dt1 = dataProvider.excNonQuery(query1.ToString());
            if (dt1 > 0)
            {
                MessageBox.Show("Gửi tiền thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lbstht.Text = sotienmoi.ToString("N0");
                load_dgvgui();
                cbsotienmuongui.SelectedIndex = -1;
            }
            else
            {
                MessageBox.Show("Gửi tiền thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbsotienmuongui_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
