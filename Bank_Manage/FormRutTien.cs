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
    public partial class FormRutTien : Form
    {
        private DataProvider dataProvider = new DataProvider();

        public FormRutTien()
        {
            InitializeComponent();
            this.Load += FormRutTien_Load;
            SetupDataGridView();
            timer1.Interval = 1000;
            timer1.Start();
        }

        private void FormRutTien_Load(object sender, EventArgs e)
        {
            InitializeComboBoxes();    
            LoadAllAccountsToDataGridView();
        }

        private void InitializeComboBoxes()
        {
            LoadSoTaiKhoanToComboBox(cbsotaikhoan);
            LoadTenTaiKhoanToComboBox(cbtentaikhoan);

            cbsotiencanrut.Items.Clear();
            cbsotiencanrut.Items.Add("50000");
            cbsotiencanrut.Items.Add("100000");
            cbsotiencanrut.Items.Add("200000");
            cbsotiencanrut.Items.Add("500000");
            cbsotiencanrut.Items.Add("1000000");
            cbsotiencanrut.Items.Add("2000000");
            cbsotiencanrut.Items.Add("5000000");
            cbsotiencanrut.Text = "";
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

        private void SetupDataGridView()
        {
            dgvrut.AutoGenerateColumns = true;
            dgvrut.ReadOnly = true;
            dgvrut.AllowUserToAddRows = false;
            dgvrut.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
  
        }
        private void LoadAllAccountsToDataGridView()
        {
            string query = @"
                SELECT
                    tk.sotaikhoan,
                    ctk.tentaikhoan,
                    ctk.email,
                    ctk.cccd,
                    tk.sotienhientai
                FROM
                    taikhoan tk
                JOIN
                    chitiettaikhoan ctk ON tk.sotaikhoan = ctk.sotaikhoan";

            DataTable dt = dataProvider.excQuery(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                dgvrut.DataSource = dt;

                if (dgvrut.Columns.Contains("sotaikhoan")) dgvrut.Columns["sotaikhoan"].HeaderText = "Số tài khoản";
                if (dgvrut.Columns.Contains("tentaikhoan")) dgvrut.Columns["tentaikhoan"].HeaderText = "Tên tài khoản";
                if (dgvrut.Columns.Contains("email")) dgvrut.Columns["email"].HeaderText = "Email";
                if (dgvrut.Columns.Contains("cccd")) dgvrut.Columns["cccd"].HeaderText = "CCCD";
                if (dgvrut.Columns.Contains("sotienhientai"))
                {
                    dgvrut.Columns["sotienhientai"].HeaderText = "Số tiền hiện tại";
                    dgvrut.Columns["sotienhientai"].DefaultCellStyle.Format = "N0";
                    dgvrut.Columns["sotienhientai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            else
            {
                MessageBox.Show("Không có dữ liệu tài khoản nào để hiển thị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvrut.DataSource = null;
                ClearAccountDetailsFields();
            }
        }

        private void DisplaySelectedAccountDetails(DataRow row)
        {
            lbttk.Text = row["tentaikhoan"].ToString();

            if (double.TryParse(row["sotienhientai"].ToString(), out double currentBalance))
            {
                lbsdht.Text = currentBalance.ToString("N0");
            }
            else
            {
                lbsdht.Text = "0";
            }
        }

        private void ClearAccountDetailsFields()
        {
            lbttk.Text = "";
            lbsdht.Text = "";
        }
    
        private void FindAndSelectAccountInDataGridView(string soTaiKhoan)
        {
            if (dgvrut.DataSource == null || string.IsNullOrEmpty(soTaiKhoan)) return;

  

            dgvrut.ClearSelection();

            foreach (DataGridViewRow row in dgvrut.Rows)
            {
                if (row.Cells["sotaikhoan"].Value != null && row.Cells["sotaikhoan"].Value.ToString() == soTaiKhoan)
                {
                    row.Selected = true;
                    dgvrut.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
  
        }

        private void cbsotaikhoan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbsotaikhoan.SelectedValue != null && cbsotaikhoan.SelectedValue != DBNull.Value && !string.IsNullOrEmpty(cbsotaikhoan.SelectedValue.ToString()))
            {
                string selectedSoTaiKhoan = cbsotaikhoan.SelectedValue.ToString();
           
                FindAndSelectAccountInDataGridView(selectedSoTaiKhoan);
                ClearAccountDetailsFields();
            }
            else
            {
                ClearAccountDetailsFields();
                dgvrut.ClearSelection(); 
            }
        }

        private void cbtentaikhoan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbtentaikhoan.SelectedValue != null && cbtentaikhoan.SelectedValue != DBNull.Value && !string.IsNullOrEmpty(cbtentaikhoan.SelectedValue.ToString()))
            {
                string selectedTenTaiKhoan = cbtentaikhoan.SelectedValue.ToString();
                string query = "SELECT sotaikhoan FROM chitiettaikhoan WHERE tentaikhoan = @tenTaiKhoan";
                DataTable dt = dataProvider.excQuery(query, new SqlParameter[] { new SqlParameter("@tenTaiKhoan", selectedTenTaiKhoan) });
                if (dt != null && dt.Rows.Count > 0)
                {
                  
                    FindAndSelectAccountInDataGridView(dt.Rows[0]["sotaikhoan"].ToString());
                    ClearAccountDetailsFields(); 
                }
                else
                {
                    ClearAccountDetailsFields();
                    dgvrut.ClearSelection(); 
                }
            }
            else
            {
                ClearAccountDetailsFields();
                dgvrut.ClearSelection();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbtime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void btruttien_Click(object sender, EventArgs e)
        {
            string soTaiKhoanNguon = string.Empty;
            if (dgvrut.SelectedRows.Count > 0)
            {
                soTaiKhoanNguon = dgvrut.SelectedRows[0].Cells["sotaikhoan"].Value.ToString();
            }

            if (string.IsNullOrEmpty(soTaiKhoanNguon))
            {
                MessageBox.Show("Vui lòng chọn một tài khoản từ danh sách để rút tiền.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double soTienMuonRut;
            if (!double.TryParse(cbsotiencanrut.Text.Replace(".", "").Replace(",", ""), out soTienMuonRut) || soTienMuonRut <= 0)
            {
                MessageBox.Show("Số tiền muốn rút không hợp lệ. Vui lòng nhập một số dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double soTienHienTaiNguon;
            string queryCurrentBalance = "SELECT sotienhientai FROM taikhoan WHERE sotaikhoan = @soTaiKhoan";
            DataTable dtCurrentBalance = dataProvider.excQuery(queryCurrentBalance, new SqlParameter[] { new SqlParameter("@soTaiKhoan", soTaiKhoanNguon) });

            if (dtCurrentBalance == null || dtCurrentBalance.Rows.Count == 0 || !double.TryParse(dtCurrentBalance.Rows[0]["sotienhientai"].ToString(), out soTienHienTaiNguon))
            {
                MessageBox.Show("Không thể lấy số dư hiện tại của tài khoản. Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (soTienMuonRut > soTienHienTaiNguon)
            {
                MessageBox.Show("Số dư trong tài khoản không đủ để thực hiện giao dịch.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show($"Bạn có chắc chắn muốn rút {soTienMuonRut.ToString("N0")} VND từ tài khoản {soTaiKhoanNguon} không?", "Xác nhận rút tiền", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            using (SqlConnection conn = dataProvider.GetConnection())
            {
                if (conn == null)
                {
                    MessageBox.Show("Không thể thiết lập kết nối đến cơ sở dữ liệu.", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SqlTransaction transaction = null;
                try
                {
                    if (conn.State != ConnectionState.Open)
                    {
                        conn.Open();
                    }
                    transaction = conn.BeginTransaction();

                    string updateNguonQuery = "UPDATE taikhoan SET sotienhientai = sotienhientai - @soTienMuonRut WHERE sotaikhoan = @soTaiKhoanNguon";
                    SqlParameter[] paramNguon = new SqlParameter[]
                    {
                        new SqlParameter("@soTienMuonRut", soTienMuonRut),
                        new SqlParameter("@soTaiKhoanNguon", soTaiKhoanNguon)
                    };
                    int rowsAffected = dataProvider.excNonQuery(updateNguonQuery, paramNguon, conn, transaction);

                    if (rowsAffected == 0)
                    {
                        throw new Exception("Không tìm thấy tài khoản hoặc lỗi cập nhật số dư. Giao dịch bị hủy.");
                    }

                    transaction.Commit();

                    MessageBox.Show($"Rút tiền thành công! Bạn đã rút {soTienMuonRut.ToString("N0")} VND.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cbsotiencanrut.Text = "";                   
                    LoadAllAccountsToDataGridView();
                    FindAndSelectAccountInDataGridView(soTaiKhoanNguon); // Chọn lại để hàng đó vẫn được chọn
                  
                    string updatedQuery = @"
                        SELECT tentaikhoan, sotienhientai
                        FROM taikhoan tk JOIN chitiettaikhoan ctk
                        ON tk.sotaikhoan = ctk.sotaikhoan
                        WHERE tk.sotaikhoan = @soTaiKhoanNguon";
                    DataTable updatedDt = dataProvider.excQuery(updatedQuery, new SqlParameter[] { new SqlParameter("@soTaiKhoanNguon", soTaiKhoanNguon) });
                    if (updatedDt != null && updatedDt.Rows.Count > 0)
                    {
                        DisplaySelectedAccountDetails(updatedDt.Rows[0]);
                    }
                    else
                    {
                        ClearAccountDetailsFields();
                    }
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception rollbackEx)
                        {
                            MessageBox.Show("Lỗi khi hoàn tác giao dịch: " + rollbackEx.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    MessageBox.Show("Rút tiền thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        
        private void btkiemtra_Click(object sender, EventArgs e)
        {
            string soTaiKhoan = cbsotaikhoan.Text.Trim();
            string tenTaiKhoan = cbtentaikhoan.Text.Trim();

            LoadAllAccountsToDataGridView();
            dgvrut.ClearSelection(); 

            ClearAccountDetailsFields();

            if (string.IsNullOrEmpty(soTaiKhoan) && string.IsNullOrEmpty(tenTaiKhoan))
            {
                MessageBox.Show("Vui lòng nhập Số tài khoản hoặc Tên tài khoản để kiểm tra.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string query = @"
                SELECT
                    tk.sotaikhoan,
                    ctk.tentaikhoan,
                    tk.sotienhientai
                FROM
                    taikhoan tk
                JOIN
                    chitiettaikhoan ctk ON tk.sotaikhoan = ctk.sotaikhoan
                WHERE 1=1";

            var parameters = new List<SqlParameter>();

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

            DataTable searchResultDt = dataProvider.excQuery(query, parameters.ToArray());

            if (searchResultDt != null && searchResultDt.Rows.Count > 0)
            {
                string foundSoTaiKhoan = searchResultDt.Rows[0]["sotaikhoan"].ToString();

                FindAndSelectAccountInDataGridView(foundSoTaiKhoan);
                DisplaySelectedAccountDetails(searchResultDt.Rows[0]);
            
                cbsotaikhoan.SelectedIndexChanged -= cbsotaikhoan_SelectedIndexChanged;
                cbsotaikhoan.Text = foundSoTaiKhoan;
                cbsotaikhoan.SelectedIndexChanged += cbsotaikhoan_SelectedIndexChanged;

                cbtentaikhoan.SelectedIndexChanged -= cbtentaikhoan_SelectedIndexChanged;
                cbtentaikhoan.Text = searchResultDt.Rows[0]["tentaikhoan"].ToString();
                cbtentaikhoan.SelectedIndexChanged += cbtentaikhoan_SelectedIndexChanged;

            }
            else
            {
                MessageBox.Show("Không tìm thấy tài khoản nào khớp với tiêu chí tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAccountDetailsFields(); 
                cbsotaikhoan.Text = "";
                cbtentaikhoan.Text = "";
            }
        }
    }
}