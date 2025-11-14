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
    public partial class FormChuyenKhoan : Form
    {
        DataProvider dataProvider = new DataProvider();
        public FormChuyenKhoan()
        {
            InitializeComponent();
            this.Load += FormChuyenKhoan_Load;
            SetupDataGridView();
        }
        private void FormChuyenKhoan_Load(object sender, EventArgs e)
        {
            InitializeComboBoxes();
            LoadAllAccountsToDataGridView();
        }

        private void InitializeComboBoxes()
        {
            LoadSoTaiKhoanToComboBox(cbsotaikhoan);
            LoadTenTaiKhoanToComboBox(cbtentaikhoan);
            LoadSoTaiKhoanToComboBox(cbdentaikhoan);
        }

        private void LoadSoTaiKhoanToComboBox(ComboBox comboBox)
        {
            string query = "SELECT sotaikhoan FROM taikhoan";
            DataTable dt = dataProvider.excQuery(query);

            if (dt != null && dt.Rows.Count > 0)
            {            
                comboBox.DisplayMember = "sotaikhoan";
                comboBox.ValueMember = "sotaikhoan";
                comboBox.DataSource = dt;
                comboBox.SelectedIndex = -1;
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
                comboBox.DisplayMember = "tentaikhoan";
                comboBox.ValueMember = "tentaikhoan";
                comboBox.DataSource = dt;
                comboBox.SelectedIndex = -1;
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
            dgvchuyen.AutoGenerateColumns = true;
            dgvchuyen.ReadOnly = true;
            dgvchuyen.AllowUserToAddRows = false;
            dgvchuyen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvchuyen.SelectionChanged += dgvchuyen_SelectionChanged;
            pbanh.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void LoadAllAccountsToDataGridView()
        {
            string query = @"
                SELECT
                    tk.sotaikhoan,
                    ctk.tentaikhoan,
                    ctk.email,
                    ctk.cccd,
                    ctk.anhdaidien,
                    tk.sotienhientai
                FROM
                    taikhoan tk
                JOIN
                    chitiettaikhoan ctk ON tk.sotaikhoan = ctk.sotaikhoan";

            DataTable dt = dataProvider.excQuery(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                dgvchuyen.DataSource = dt;
                HideDataGridViewColumn("anhdaidien");

                if (dgvchuyen.Rows.Count > 0)
                {
                    dgvchuyen.Rows[0].Selected = true;
                    DisplaySelectedAccountDetails(dt.Rows[0]);
                }
            }
            else
            {
                MessageBox.Show("Không có dữ liệu tài khoản nào để hiển thị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvchuyen.DataSource = null;
                ClearAccountDetailsFields();
            }
        }

        private void HideDataGridViewColumn(string columnName)
        {
            if (dgvchuyen.Columns.Contains(columnName))
            {
                dgvchuyen.Columns[columnName].Visible = false;
            }
        }
        private void btkiemtra_Click(object sender, EventArgs e)
        {
            string soTaiKhoan = cbsotaikhoan.Text.Trim();
            string tenTaiKhoan = cbtentaikhoan.Text.Trim();

            if (string.IsNullOrEmpty(soTaiKhoan) && string.IsNullOrEmpty(tenTaiKhoan))
            {
                LoadAllAccountsToDataGridView();
                if (dgvchuyen.Rows.Count > 0)
                {
                    dgvchuyen.ClearSelection();
                    dgvchuyen.Rows[0].Selected = true;
                    dgvchuyen.FirstDisplayedScrollingRowIndex = 0;
                }
                else
                {
                    ClearAccountDetailsFields();
                }
                return;
            }


            string query = @"
                SELECT
                    tk.sotaikhoan,
                    ctk.tentaikhoan,
                    ctk.email,
                    ctk.cccd,
                    ctk.anhdaidien,
                    tk.sotienhientai
                FROM
                    taikhoan tk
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

            DataTable searchResultDt = dataProvider.excQuery(query, parameters.ToArray());

            if (searchResultDt != null && searchResultDt.Rows.Count > 0)
            {
                string foundSoTaiKhoan = searchResultDt.Rows[0]["sotaikhoan"].ToString();

                bool foundInGrid = false;
                foreach (DataGridViewRow row in dgvchuyen.Rows)
                {
                    if (row.Cells["sotaikhoan"].Value != null && row.Cells["sotaikhoan"].Value.ToString() == foundSoTaiKhoan)
                    {
                        dgvchuyen.ClearSelection();
                        row.Selected = true;
                        dgvchuyen.FirstDisplayedScrollingRowIndex = row.Index;
                        DisplaySelectedAccountDetails(searchResultDt.Rows[0]);
                        foundInGrid = true;
                        break;
                    }
                }

                if (!foundInGrid)
                {

                    MessageBox.Show("Tìm thấy tài khoản nhưng không thể chọn trong danh sách hiển thị. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ClearAccountDetailsFields();
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy tài khoản nào khớp với tiêu chí tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAccountDetailsFields();
                dgvchuyen.ClearSelection();
            }

        }
        private void dgvchuyen_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvchuyen.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvchuyen.SelectedRows[0];
                DataRowView drv = selectedRow.DataBoundItem as DataRowView;
                if (drv != null)
                {
                    DisplaySelectedAccountDetails(drv.Row);
                }
            }
            else
            {
                ClearAccountDetailsFields();
            }
        }
        private void DisplaySelectedAccountDetails(DataRow row)
        {
            lbttk.Text = row["tentaikhoan"].ToString();
            lbstk.Text = row["sotaikhoan"].ToString();
            lbdce.Text = row["email"].ToString();
            lbsocccd.Text = row["cccd"].ToString();

            if (double.TryParse(row["sotienhientai"].ToString(), out double currentBalance))
            {
                lbstht.Text = currentBalance.ToString("N0");
            }
            else
            {
                lbstht.Text = "0";
            }

            if (row.Table.Columns.Contains("anhdaidien"))
            {
                string anhDaiDienPath = row["anhdaidien"].ToString();
                if (!string.IsNullOrEmpty(anhDaiDienPath) && File.Exists(anhDaiDienPath))
                {
                    try
                    {
                        using (FileStream fs = new FileStream(anhDaiDienPath, FileMode.Open, FileAccess.Read))
                        {
                            pbanh.Image = Image.FromStream(fs);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi tải ảnh đại diện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        pbanh.Image = null;
                    }
                }
                else
                {
                    pbanh.Image = null;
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
            lbstht.Text = "";
            pbanh.Image = null;
        }


        private void FindAndSelectAccountInDataGridView(string soTaiKhoan)
        {
            if (dgvchuyen.DataSource == null) return;

            foreach (DataGridViewRow row in dgvchuyen.Rows)
            {
                if (row.Cells["sotaikhoan"].Value != null && row.Cells["sotaikhoan"].Value.ToString() == soTaiKhoan)
                {
                    dgvchuyen.ClearSelection();
                    row.Selected = true;
                    dgvchuyen.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        private void btchuyentien_Click(object sender, EventArgs e)
        {
            string soTaiKhoanNguon = lbstk.Text.Trim();
            string soTaiKhoanDich = cbdentaikhoan.Text.Trim();
            double soTienMuonChuyen;
            double soTienHienTaiNguon;

            if (string.IsNullOrEmpty(soTaiKhoanNguon))
            {
                MessageBox.Show("Vui lòng tìm kiếm và chọn tài khoản nguồn trước khi chuyển tiền.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(soTaiKhoanDich) || soTaiKhoanDich == cbdentaikhoan.Items[0].ToString())
            {
                MessageBox.Show("Vui lòng chọn tài khoản đích.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (soTaiKhoanNguon == soTaiKhoanDich)
            {
                MessageBox.Show("Không thể chuyển tiền cho chính tài khoản của bạn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!double.TryParse(combotienmuonchuyen.Text, out soTienMuonChuyen) || soTienMuonChuyen <= 0)
            {
                MessageBox.Show("Số tiền muốn chuyển không hợp lệ. Vui lòng nhập một số dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!double.TryParse(lbstht.Text.Replace(".", "").Replace(",", ""), out soTienHienTaiNguon))
            {
                MessageBox.Show("Không thể lấy số tiền hiện tại của tài khoản nguồn. Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (soTienMuonChuyen > soTienHienTaiNguon)
            {
                MessageBox.Show("Số dư trong tài khoản không đủ để thực hiện giao dịch.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = null;
            SqlTransaction transaction = null;
            try
            {
                conn = dataProvider.GetConnection();
                if (conn == null)
                {
                    return;
                }

                transaction = conn.BeginTransaction();

                string updateNguonQuery = "UPDATE taikhoan SET sotienhientai = sotienhientai - @soTienMuonChuyen WHERE sotaikhoan = @soTaiKhoanNguon";
                SqlParameter[] paramNguon = new SqlParameter[]
                {
                    new SqlParameter("@soTienMuonChuyen", soTienMuonChuyen),
                    new SqlParameter("@soTaiKhoanNguon", soTaiKhoanNguon)
                };
                int rowsNguon = dataProvider.excNonQuery(updateNguonQuery, paramNguon, conn, transaction);

                if (rowsNguon == 0)
                {
                    throw new Exception("Không tìm thấy tài khoản nguồn hoặc lỗi cập nhật số dư. Giao dịch bị hủy.");
                }

                string updateDichQuery = "UPDATE taikhoan SET sotienhientai = sotienhientai + @soTienMuonChuyen WHERE sotaikhoan = @soTaiKhoanDich";
                SqlParameter[] paramDich = new SqlParameter[]
                {
                    new SqlParameter("@soTienMuonChuyen", soTienMuonChuyen),
                    new SqlParameter("@soTaiKhoanDich", soTaiKhoanDich)
                };
                int rowsDich = dataProvider.excNonQuery(updateDichQuery, paramDich, conn, transaction);

                if (rowsDich == 0)
                {
                    throw new Exception("Không tìm thấy tài khoản đích hoặc lỗi cập nhật số dư. Giao dịch bị hủy.");
                }

                transaction.Commit();
                MessageBox.Show("Chuyển tiền thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);


                lbstht.Text = (soTienHienTaiNguon - soTienMuonChuyen).ToString("N0");
                combotienmuonchuyen.Text = "";


                InitializeComboBoxes();
                LoadAllAccountsToDataGridView();
                FindAndSelectAccountInDataGridView(soTaiKhoanNguon);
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
                MessageBox.Show("Chuyển tiền thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose();
                }
            }
        }       
        private void cbtentaikhoan_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
