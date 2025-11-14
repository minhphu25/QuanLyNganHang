using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Bank_Manage
{
    public partial class FormKiemTraSoDu : Form
    {

        private DataProvider dataProvider = new DataProvider();

        public FormKiemTraSoDu()
        {
            InitializeComponent();           
            this.Load += FormKiemTraSoDu_Load;
            cbsotaikhoan.SelectedIndexChanged += cbsotaikhoan_SelectedIndexChanged;
            cbtentaikhoan.SelectedIndexChanged += cbtentaikhoan_SelectedIndexChanged;
        }

        private void FormKiemTraSoDu_Load(object sender, EventArgs e)
        {
            InitializeComboBoxes(); 
            ClearAccountDetailsFields(); 
        }

        private void InitializeComboBoxes()
        {
            LoadSoTaiKhoanToComboBox(cbsotaikhoan); 
            LoadTenTaiKhoanToComboBox(cbtentaikhoan); 
        }

        private void LoadSoTaiKhoanToComboBox(ComboBox comboBox)
        {
            string query = "SELECT sotaikhoan FROM taikhoan";
            DataTable dt = dataProvider.excQuery(query);

            if (dt != null && dt.Rows.Count > 0)
            {
               
                comboBox.SelectedIndexChanged -= cbsotaikhoan_SelectedIndexChanged;              
                comboBox.DisplayMember = "sotaikhoan";
                comboBox.ValueMember = "sotaikhoan";
                comboBox.DataSource = dt;
                comboBox.SelectedIndex = -1; 

                comboBox.SelectedIndexChanged += cbsotaikhoan_SelectedIndexChanged;
            }
            else
            {
                comboBox.DataSource = null;
                comboBox.Items.Clear();
                comboBox.Text = "";
            }
        }

        private void LoadTenTaiKhoanToComboBox(ComboBox comboBox)
        {
            string query = "SELECT tentaikhoan FROM chitiettaikhoan";
            DataTable dt = dataProvider.excQuery(query);

            if (dt != null && dt.Rows.Count > 0)
            {
             
                comboBox.SelectedIndexChanged -= cbtentaikhoan_SelectedIndexChanged;

                comboBox.DisplayMember = "tentaikhoan";
                comboBox.ValueMember = "tentaikhoan";
                comboBox.DataSource = dt;
                comboBox.SelectedIndex = -1; 
               
                comboBox.SelectedIndexChanged += cbtentaikhoan_SelectedIndexChanged;
            }
            else
            {
                comboBox.DataSource = null;
                comboBox.Items.Clear();
                comboBox.Text = "";
            }
        }  
      
        private void DisplayAccountDetails(DataRow row)
        {
            lbttk.Text = row["tentaikhoan"].ToString();
            lbstk.Text = row["sotaikhoan"].ToString();
            lbdce.Text = row["email"].ToString();
            lbsocccd.Text = row["cccd"].ToString();

            lbltk.Text = row["loaitaikhoan"].ToString(); 

            if (double.TryParse(row["sotienhientai"].ToString(), out double currentBalance))
            {
                lbsdht.Text = currentBalance.ToString("N0") + " VND"; 
            }
            else
            {
                lbsdht.Text = "0 VND";
            }

            if (row["anhdaidien"] != DBNull.Value && !string.IsNullOrEmpty(row["anhdaidien"].ToString()))
            {
                string imagePath = row["anhdaidien"].ToString();
                try
                {
                    if (File.Exists(imagePath))
                    {

                        using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                        {
                            pbanh.Image = Image.FromStream(fs);
                        }
                        pbanh.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    else
                    {
                        MessageBox.Show($"Tệp ảnh không tồn tại tại đường dẫn: {imagePath}", "Lỗi Tệp Ảnh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        pbanh.Image = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể tải ảnh đại diện từ đường dẫn. Chi tiết lỗi: " + ex.Message, "Lỗi Tải Ảnh", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    pbanh.Image = null; 
                    Console.WriteLine("Lỗi khi tải ảnh từ đường dẫn: " + ex.ToString()); // Ghi log chi tiết hơn để debug
                }
            }
            else
            {              
                pbanh.Image = null;               
            }
        }

        private void ClearAccountDetailsFields()
        {
            lbttk.Text = "";
            lbstk.Text = "";
            lbdce.Text = "";
            lbsocccd.Text = "";
            lbltk.Text = "";
            lbsdht.Text = "";
            pbanh.Image = null;
        }

       
        private void cbsotaikhoan_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            if (cbsotaikhoan.SelectedValue != null && !string.IsNullOrEmpty(cbsotaikhoan.SelectedValue.ToString()))
            {
               
                cbtentaikhoan.SelectedIndexChanged -= cbtentaikhoan_SelectedIndexChanged;
              
                string selectedSoTaiKhoan = cbsotaikhoan.SelectedValue.ToString();
                string query = "SELECT tentaikhoan FROM chitiettaikhoan WHERE sotaikhoan = @soTaiKhoan";
                DataTable dt = dataProvider.excQuery(query, new SqlParameter[] { new SqlParameter("@soTaiKhoan", selectedSoTaiKhoan) });
                if (dt != null && dt.Rows.Count > 0)
                {
                    cbtentaikhoan.Text = dt.Rows[0]["tentaikhoan"].ToString();
                }
                else
                {
                    cbtentaikhoan.Text = ""; 
                }
               
                cbtentaikhoan.SelectedIndexChanged += cbtentaikhoan_SelectedIndexChanged;
            }
            else
            {
                cbtentaikhoan.Text = "";
            }
            ClearAccountDetailsFields(); 
        }
    
        private void cbtentaikhoan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbtentaikhoan.SelectedValue != null && !string.IsNullOrEmpty(cbtentaikhoan.SelectedValue.ToString()))
            {
                cbsotaikhoan.SelectedIndexChanged -= cbsotaikhoan_SelectedIndexChanged;
                string selectedTenTaiKhoan = cbtentaikhoan.SelectedValue.ToString();
                string query = "SELECT sotaikhoan FROM chitiettaikhoan WHERE tentaikhoan = @tenTaiKhoan";
                DataTable dt = dataProvider.excQuery(query, new SqlParameter[] { new SqlParameter("@tenTaiKhoan", selectedTenTaiKhoan) });
                if (dt != null && dt.Rows.Count > 0)
                {
                    cbsotaikhoan.Text = dt.Rows[0]["sotaikhoan"].ToString();
                }
                else
                {
                    cbsotaikhoan.Text = ""; 
                }
                cbsotaikhoan.SelectedIndexChanged += cbsotaikhoan_SelectedIndexChanged;
            }
            else
            {
                cbsotaikhoan.Text = "";
            }
            ClearAccountDetailsFields();
        }

        private void btkiemtra_Click(object sender, EventArgs e)
        {
            string soTaiKhoan = cbsotaikhoan.Text.Trim();
            string tenTaiKhoan = cbtentaikhoan.Text.Trim();

            if (string.IsNullOrEmpty(soTaiKhoan) && string.IsNullOrEmpty(tenTaiKhoan))
            {
                MessageBox.Show("Vui lòng nhập Số tài khoản hoặc Tên tài khoản để kiểm tra.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAccountDetailsFields();
                return;
            }

            string query = @"
                SELECT
                    tk.sotaikhoan,
                    ctk.tentaikhoan,
                    ctk.email,
                    ctk.cccd,
                    ltk.loaitaikhoan,
                    ctk.anhdaidien, 
                    tk.sotienhientai
                FROM
                    taikhoan tk
                JOIN
                    loaitaikhoan ltk ON tk.maloai = ltk.maloai
                JOIN
                    chitiettaikhoan ctk ON tk.sotaikhoan = ctk.sotaikhoan
                WHERE 1=1";

            var parameters = new System.Collections.Generic.List<SqlParameter>();

            if (!string.IsNullOrEmpty(soTaiKhoan))
            {
                query += " AND tk.sotaikhoan = @soTaiKhoan";
                parameters.Add(new SqlParameter("@soTaiKhoan", soTaiKhoan));
            }

            if (!string.IsNullOrEmpty(tenTaiKhoan))
            {
                query += " AND ctk.tentaikhoan LIKE @tenTaiKhoan + '%'";
                parameters.Add(new SqlParameter("@tenTaiKhoan", tenTaiKhoan));
            }

            DataTable dt = dataProvider.excQuery(query, parameters.ToArray());

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                DisplayAccountDetails(row);
            }
            else
            {
                MessageBox.Show("Không tìm thấy tài khoản nào khớp với tiêu chí tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAccountDetailsFields();
            }
        }
    }
}