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
    public partial class KhachHangControl : UserControl
    {
        public KhachHangControl()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        DataConnect data = new DataConnect();

        public void HT_DSKhachHang()
        {
            DataTable dt = data.getDataTable("SELECT * From KhachHang");
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy khách hàng nào.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dataGridView_KH.DataSource = dt;
            }

        }

        public string MaKHTuDong()
        {
            DataTable dt = data.getDataTable("SELECT TOP 1 MaKhachHang FROM KhachHang ORDER BY MaKhachHang DESC");
            string maKH = "KH";
            int stt = int.Parse(dt.Rows[0][0].ToString().Substring(2)) + 1;
            if (stt.ToString().Length == 1)
            {
                maKH = maKH + "00" + stt.ToString();
            }
            else
            {
                maKH = maKH + stt.ToString();
            }
            return maKH;
        }

        public void ClearFormData()
        {
            txt_MaKH.Text = MaKHTuDong();
            txt_TenKH.Clear();
            txt_SDT.Clear();
            txt_Email.Clear();
            txt_DiaChi.Clear();
        }


        private void KhachHangControl_Load(object sender, EventArgs e)
        {
            txt_MaKH.Text = MaKHTuDong();
            HT_DSKhachHang();
        }

        private void dataGridView_KH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_KH.Rows[e.RowIndex];
                txt_MaKH.Text = row.Cells["MaKhachHang"].Value.ToString();
                txt_TenKH.Text = row.Cells["HoTen"].Value.ToString();
                txt_SDT.Text = row.Cells["SoDienThoai"].Value.ToString();
                txt_Email.Text = row.Cells["Email"].Value.ToString();
                txt_DiaChi.Text = row.Cells["DiaChi"].Value.ToString();
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string searchKeyword = txt_TimKiem.Text.Trim();
            DataTable dt = data.getDataTable("SELECT * From KhachHang Where KhachHang.HoTen LIKE N'%" + searchKeyword + "%'");
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Tên khách hàng không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                dataGridView_KH.DataSource = dt;
            }

        }


        private void btn_Xem_Click(object sender, EventArgs e)
        {
            HT_DSKhachHang();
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

        bool KTTrung_MaKH(string maKH)
        {
            DataConnect data = new DataConnect();
            string sql = "select count(*) from KhachHang where MaKhachHang = '" + maKH + "' ";
            int kt = data.getScalar(sql);
            if (kt == 0)
                return true;
            return false;

        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string maKH = txt_MaKH.Text.Trim();
            string tenKH = txt_TenKH.Text.Trim();
            string sdt = txt_SDT.Text.Trim();
            string email = txt_Email.Text.Trim();
            string diaChi = txt_DiaChi.Text.Trim();

            if (string.IsNullOrEmpty(maKH) || string.IsNullOrEmpty(tenKH) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(diaChi))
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

            if (!KTTrung_MaKH(maKH))
            {
                MessageBox.Show("Mã khách hàng đã tồn tại. Vui lòng nhập mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sqlInsert = "INSERT INTO KhachHang (MaKhachHang, HoTen, SoDienThoai, Email, DiaChi) VALUES (@MaKhachHang, @HoTen, @SoDienThoai, @Email, @DiaChi)";
            SqlParameter[] parameters = new SqlParameter[5];
            parameters[0] = new SqlParameter("@MaKhachHang", maKH);
            parameters[1] = new SqlParameter("@HoTen", tenKH);
            parameters[2] = new SqlParameter("@SoDienThoai", sdt);
            parameters[3] = new SqlParameter("@Email", email);
            parameters[4] = new SqlParameter("@DiaChi", diaChi);

            bool isSuccess = data.executeNonQueryWithParameters(sqlInsert, parameters);
            if (isSuccess)
            {
                MessageBox.Show("Thêm khách hàng thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HT_DSKhachHang();
                ClearFormData();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi thêm khách hàng. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        public bool KT_KhachHangTrongHD(string maKH)
        {
            DataTable dt = data.getDataTable("SELECT TOP 1 * FROM DonHang WHERE MaKhachHang = '" + maKH + "'");
            if (dt.Rows.Count != 0)
            {
                return true; // Tồn tại
            }
            else
            {
                return false; // Không tồn tại
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string maKH = txt_MaKH.Text.Trim();
            string tenKH = txt_TenKH.Text.Trim();
            string sdt = txt_SDT.Text.Trim();
            string email = txt_Email.Text.Trim();
            string diaChi = txt_DiaChi.Text.Trim();

            if (string.IsNullOrEmpty(maKH) || string.IsNullOrEmpty(tenKH) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(diaChi))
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

            if (KT_KhachHangTrongHD(maKH))
            {
                MessageBox.Show("Khách hàng này có trong hóa đơn, không thể sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sqlUpdate = "UPDATE KhachHang SET HoTen = @HoTen, SoDienThoai = @SoDienThoai, Email = @Email, DiaChi = @DiaChi WHERE MaKhachHang = @MaKhachHang";
            SqlParameter[] parameters = new SqlParameter[5];
            parameters[0] = new SqlParameter("@MaKhachHang", maKH);
            parameters[1] = new SqlParameter("@HoTen", tenKH);
            parameters[2] = new SqlParameter("@SoDienThoai", sdt);
            parameters[3] = new SqlParameter("@Email", email);
            parameters[4] = new SqlParameter("@DiaChi", diaChi);

            bool isSuccess = data.executeNonQueryWithParameters(sqlUpdate, parameters);
            if (isSuccess)
            {
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HT_DSKhachHang();
                ClearFormData();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi cập nhật khách hàng. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string maKH = txt_MaKH.Text.Trim();
            if (string.IsNullOrEmpty(maKH))
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xóa.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (KTTrung_MaKH(maKH))
            {
                MessageBox.Show("Mã khách hàng không tồn tại. Vui lòng kiểm tra lại mã.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác Nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (KT_KhachHangTrongHD(maKH) == false) // điều kiện kiểm tra để thực hiện
                {
                    string sqlDelete = "DELETE FROM KhachHang WHERE MaKhachHang = @MaKhachHang";
                    SqlParameter[] parameters = new SqlParameter[1];
                    parameters[0] = new SqlParameter("@MaKhachHang", maKH);
                    bool isSuccess = data.executeNonQueryWithParameters(sqlDelete, parameters);
                    if (isSuccess)
                    {
                        MessageBox.Show("Xóa khách hàng thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HT_DSKhachHang();
                        ClearFormData();
                    }
                    else
                    {
                        MessageBox.Show("Có lỗi xảy ra khi xóa khách hàng. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Khách hàng này có trong hóa đơn, không thể xóa !!!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClearFormData();
        }

      

       


    }
}
