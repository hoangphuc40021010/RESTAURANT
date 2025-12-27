using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Nhom8_QL_NhaHang
{
    public partial class NhanVienControl : UserControl
    {
        public NhanVienControl()
        {
            InitializeComponent();
        }

        DataConnect data = new DataConnect();

        public string MaNhanVienTuDong()
        {
            DataTable dt = data.getDataTable("SELECT TOP 1 MaNhanVien FROM NhanVien ORDER BY MaNhanVien DESC");
            string maNN = "NV";
            int stt = int.Parse(dt.Rows[0][0].ToString().Substring(2)) + 1;
            if (stt.ToString().Length == 1)
            {
                maNN = maNN + "0" + stt.ToString();
            }
            else
            {
                maNN = maNN + stt.ToString();
            }
            return maNN;
        }

        public void ClearFormData()
        {
            textBox_Ma.Text = MaNhanVienTuDong();
            textBox_Ten.Clear();
            textBox_Mail.Clear();
            textBox_SDT.Clear();
            textBox_DN.Clear();
            textBox_MK.Clear();
            comboBox_VaiTro.SelectedIndex = 0;
        }

        private void LoadVaiTroToComboBox()
        {
            string sql = "select * from VaiTro";
            DataTable dt = data.getDataTable(sql);
            comboBox_VaiTro.DataSource = dt;
            comboBox_VaiTro.ValueMember = "MaVaiTro";
            comboBox_VaiTro.DisplayMember = "TenVaiTro";
            if (comboBox_VaiTro.Items.Count > 0)
            {
                comboBox_VaiTro.SelectedIndex = 0;
            }
        }

        private void LoadTrangThaiToComboBox()
        {
            string sql = "select * from TrangThaiNhanVien";
            DataTable dt = data.getDataTable(sql);
            comboBox_TT.DataSource = dt;
            comboBox_TT.ValueMember = "MaTrangThai";
            comboBox_TT.DisplayMember = "TenTrangThai";
            if (comboBox_VaiTro.Items.Count > 0)
            {
                comboBox_TT.SelectedIndex = 0;
            }
        }

        public void HT_DSNhanVien()
        {
            DataTable dt = data.getDataTable("SELECT NhanVien.MaNhanVien, NhanVien.HoTen, NhanVien.Email, NhanVien.SoDienThoai, NhanVien.MaVaiTro, NhanVien.TenDangNhap, NhanVien.MatKhau, NhanVien.MaTrangThai, VaiTro.TenVaiTro, TrangThaiNhanVien.TenTrangThai From NhanVien, VaiTro, TrangThaiNhanVien WHERE NhanVien.MaVaiTro = VaiTro.MaVaiTro And NhanVien.MaTrangThai = TrangThaiNhanVien.MaTrangThai");
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhân viên nào.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dataGridView_nv.DataSource = dt;
                dataGridView_nv.Columns["MaVaiTro"].Visible = false;
                dataGridView_nv.Columns["MaTrangThai"].Visible = false;
            }

        }

        private void NhanVienControl_Load(object sender, EventArgs e)
        {
            textBox_Ma.Text = MaNhanVienTuDong();
            LoadVaiTroToComboBox();
            LoadTrangThaiToComboBox();
            HT_DSNhanVien();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClearFormData();
        }

        private void dataGridView_nv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_nv.Rows[e.RowIndex];
                textBox_Ma.Text = row.Cells["MaNhanVien"].Value.ToString();
                textBox_Ten.Text = row.Cells["HoTen"].Value.ToString();
                textBox_Mail.Text = row.Cells["Email"].Value.ToString();
                textBox_SDT.Text = row.Cells["SoDienThoai"].Value.ToString();
                textBox_DN.Text = row.Cells["TenDangNhap"].Value.ToString();
                textBox_MK.Text = row.Cells["MatKhau"].Value.ToString();
                string vaiTro = row.Cells["MaVaiTro"].Value.ToString();
                string trangThaiNV = row.Cells["MaTrangThai"].Value.ToString();
                comboBox_VaiTro.SelectedValue = vaiTro;
                comboBox_TT.SelectedValue = trangThaiNV;
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string searchKeyword = textBox_TK.Text.Trim();
            DataTable dt = data.getDataTable("SELECT * From NhanVien WHERE NhanVien.HoTen LIKE N'%" + searchKeyword + "%'");
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Tên nhân viên không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                dataGridView_nv.DataSource = dt;
            }
        }

        private void btn_Xem_Click(object sender, EventArgs e)
        {
            HT_DSNhanVien();
        }

        bool KTTrung_MaNV(string maNV)
        {
            DataConnect data = new DataConnect();
            string sql = "select count(*) from NhanVien where MaNhanVien = '" + maNV + "' ";
            int kt = data.getScalar(sql);
            if (kt == 0)
                return true;
            return false;

        }

        // Kiểm tra định dạng email
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Kiểm tra định dạng số điện thoại
        private bool IsValidPhoneNumber(string phoneNumber)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^\d{10}$");
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string maNV = textBox_Ma.Text.Trim();
            string tenNV = textBox_Ten.Text.Trim();
            string email = textBox_Mail.Text.Trim();
            string sdt = textBox_SDT.Text.Trim();
            string tenDN = textBox_DN.Text.Trim();
            string matKhau = textBox_MK.Text.Trim();
            string maVaiTro = comboBox_VaiTro.SelectedValue.ToString();
            string maTrangThai = comboBox_TT.SelectedValue.ToString();

            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(tenNV) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Email không hợp lệ. Vui lòng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!IsValidPhoneNumber(sdt))
            {
                MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!KTTrung_MaNV(maNV))
            {
                MessageBox.Show("Mã nhân viên đã tồn tại. Vui lòng nhập mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sqlInsert = "INSERT INTO NhanVien (MaNhanVien, HoTen, Email, SoDienThoai, TenDangNhap, MatKhau, MaVaiTro, MaTrangThai) VALUES (@MaNhanVien, @HoTen, @Email, @SoDienThoai, @TenDangNhap, @MatKhau, @MaVaiTro, @MaTrangThai)";
            SqlParameter[] parameters = new SqlParameter[8];
            parameters[0] = new SqlParameter("@MaNhanVien", maNV);
            parameters[1] = new SqlParameter("@HoTen", tenNV);
            parameters[2] = new SqlParameter("@Email", email);
            parameters[3] = new SqlParameter("@SoDienThoai", sdt);
            parameters[4] = new SqlParameter("@TenDangNhap", tenDN);
            parameters[5] = new SqlParameter("@MatKhau", matKhau);
            parameters[6] = new SqlParameter("@MaVaiTro", maVaiTro);
            parameters[7] = new SqlParameter("@MaTrangThai", maTrangThai);

            bool isSuccess = data.executeNonQueryWithParameters(sqlInsert, parameters);
            if (isSuccess)
            {
                MessageBox.Show("Thêm nhân viên thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HT_DSNhanVien();
                ClearFormData();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi thêm nhân viên. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool KT_NhanVienTrongPN(string maNV)
        {
            DataTable dt = data.getDataTable("SELECT TOP 1 * FROM NhapNguyenLieu WHERE MaNhanVien = '" + maNV + "'");
            if (dt.Rows.Count != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maNV = textBox_Ma.Text.Trim();
            string tenNV = textBox_Ten.Text.Trim();
            string email = textBox_Mail.Text.Trim();
            string sdt = textBox_SDT.Text.Trim();
            string tenDN = textBox_DN.Text.Trim();
            string matKhau = textBox_MK.Text.Trim();
            string maVaiTro = comboBox_VaiTro.SelectedValue.ToString();
            string maTrangThai = comboBox_TT.SelectedValue.ToString();

            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(tenNV) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Email không hợp lệ. Vui lòng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!IsValidPhoneNumber(sdt))
            {
                MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sqlUpdate = "UPDATE NhanVien SET HoTen = @HoTen, Email = @Email, SoDienThoai = @SoDienThoai, TenDangNhap = @TenDangNhap, MatKhau = @MatKhau, MaVaiTro = @MaVaiTro, MaTrangThai = @MaTrangThai WHERE MaNhanVien = @MaNhanVien";
            SqlParameter[] parameters = new SqlParameter[8];
            parameters[0] = new SqlParameter("@MaNhanVien", maNV);
            parameters[1] = new SqlParameter("@HoTen", tenNV);
            parameters[2] = new SqlParameter("@Email", email);
            parameters[3] = new SqlParameter("@SoDienThoai", sdt);
            parameters[4] = new SqlParameter("@TenDangNhap", tenDN);
            parameters[5] = new SqlParameter("@MatKhau", matKhau);
            parameters[6] = new SqlParameter("@MaVaiTro", maVaiTro);
            parameters[7] = new SqlParameter("@MaTrangThai", maTrangThai);

            bool isSuccess = data.executeNonQueryWithParameters(sqlUpdate, parameters);
            if (isSuccess)
            {
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HT_DSNhanVien();
                ClearFormData();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi cập nhật nhân viên. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool KT_NhanVienTrongHD(string maNV)
        {
            DataTable dt = data.getDataTable("SELECT TOP 1 * FROM DonHang WHERE MaNhanVien = '" + maNV + "'");
            if (dt.Rows.Count != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string maNV = textBox_Ma.Text.Trim();
            if (string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xóa.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (KTTrung_MaNV(maNV))
            {
                MessageBox.Show("Mã nhân viên không tồn tại. Vui lòng kiểm tra lại mã.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác Nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (KT_NhanVienTrongHD(maNV) == false && KT_NhanVienTrongPN(maNV) == false) // điều kiện kiểm tra để thực hiện
                {
                    string sqlDelete = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNhanVien";
                    SqlParameter[] parameters = new SqlParameter[1];
                    parameters[0] = new SqlParameter("@MaNhanVien", maNV);
                    bool isSuccess = data.executeNonQueryWithParameters(sqlDelete, parameters);
                    if (isSuccess)
                    {
                        MessageBox.Show("Xóa nhân viên thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HT_DSNhanVien();
                        ClearFormData();
                    }
                    else
                    {
                        MessageBox.Show("Có lỗi xảy ra khi xóa nhân viên. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Nhân viên này có trong hóa đơn hoặc phiếu nhập, không thể xóa !!!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                VaiTroControl vaitroControl = new VaiTroControl();
                mainForm.LoadControl(vaitroControl);
            }
        }
    }
}
