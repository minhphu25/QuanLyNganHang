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
    public partial class Form1 : Form
    {
        private Form currentChildForm;
        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }
            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnform.Controls.Add(childForm);
            pnform.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void bthome_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormHome());
        }

        private void btguitien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormGuiTien());
        }

        private void btchuyenkhoan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormChuyenKhoan());
        }

        private void btruttien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormRutTien());
        }

        private void btktsd_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormKiemTraSoDu());
        }

        private void btcaidat_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                contextMenuStrip1.Show(btcaidat, new Point(0, btcaidat.Height));
            }
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();
                FormDangNhap fdn = new FormDangNhap();
                fdn.ShowDialog();
            }
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDoiMatKhau fdmk = new FormDoiMatKhau();
            fdmk.ShowDialog();
        }

        private void xóaTàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormXoaTaiKhoan());
        }
    }
}
