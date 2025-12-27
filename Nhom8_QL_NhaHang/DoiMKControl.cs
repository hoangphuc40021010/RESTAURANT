using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom8_QL_NhaHang
{
    public partial class DoiMKControl : UserControl
    {
        private string maNV;
        public DoiMKControl(string maNV)
        {
            this.maNV = maNV;
            InitializeComponent();
            HienThiThongTinNhanVien_DoiMK();
        }

        public void HienThiThongTinNhanVien_DoiMK()
        {
            DataConnect data = new DataConnect();
            string sql = "SELECT TenDangNhap, HoTen FROM NhanVien, VaiTro WHERE MaNhanVien = '" + maNV + "' and NhanVien.MaVaiTro = VaiTro.MaVaiTro ";
            DataTable dt = data.getDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                ht_dangnhap.Text = dr["TenDangNhap"].ToString();
                ht_ten.Text = dr["HoTen"].ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin nhân viên");
            }

        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            // Lấy form cha (MainForm) chứa control này
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                TrangChuControl trangChuControl = new TrangChuControl(maNV);
                mainForm.LoadControl(trangChuControl);
            }
        }

        private void btn_capnhat_Click(object sender, EventArgs e)
        {
            string currentPassword = ht_mk.Text;
            string newPassword = ht_mkNew.Text;
            string repeatPassword = ht_mkRepeat.Text;

            // Kiểm tra xem mật khẩu mới có khớp với mật khẩu nhập lại hay không
            if (newPassword != repeatPassword)
            {
                MessageBox.Show("Mật khẩu không khớp. Vui lòng kiểm tra lại!");
                return; 
            }

            // Kiểm tra xem mật khẩu cũ có đúng không
            DataConnect data = new DataConnect();
            string sqlCheckPassword = "SELECT MatKhau FROM NhanVien, VaiTro WHERE MaNhanVien = '"+maNV+"' and NhanVien.MaVaiTro = VaiTro.MaVaiTro";
            DataTable dt = data.getDataTable(sqlCheckPassword);

            if (dt.Rows.Count > 0)
            {
                string dbCurrentPassword = dt.Rows[0]["MatKhau"].ToString();
                if (dbCurrentPassword != currentPassword)
                {
                    MessageBox.Show("Mật khẩu hiện tại không đúng.");
                    return; 
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy tài khoản.");
                return; 
            }

            // Thực hiện cập nhật mật khẩu mới vào cơ sở dữ liệu
            string sqlUpdatePassword = "UPDATE NhanVien SET MatKhau = '" + newPassword + "' WHERE MaNhanVien = '"+maNV+"'";
            bool isUpdated = data.executeNonQuery(sqlUpdatePassword);

            if (isUpdated)
            {
                MessageBox.Show("Cập nhật mật khẩu thành công.");
                MainForm mainForm = this.ParentForm as MainForm;
                if (mainForm != null)
                {
                    ThongTinCaNhanControl thongTinCaNhanControl = new ThongTinCaNhanControl(maNV);
                    mainForm.LoadControl(thongTinCaNhanControl);
                }
            }
            else
            {
                MessageBox.Show("Cập nhật mật khẩu thất bại. Vui lòng thử lại.");
            }
        }
    }
}
