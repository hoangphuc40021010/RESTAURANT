using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom8_QL_NhaHang
{
    public partial class MainForm : Form
    {

        DataConnect db = new DataConnect();
        public MainForm()
        {
            InitializeComponent();
        }

        public static string tennv;
        public static string vaitro;
        public static string tendangnhap;
        public static string manv;

        public void LoadControl(UserControl control)
        {
            // Xóa UserControl hiện tại trong panel
            panel_Right.Controls.Clear();

            // Đặt Dock cho UserControl để nó vừa với panel
            control.Dock = DockStyle.Fill;

            // Thêm UserControl vào panel
            panel_Right.Controls.Add(control);
        }

        private void Trangchu_Click(object sender, EventArgs e)
        {
            TrangChuControl trangchuControl = new TrangChuControl(manv);
            LoadControl(trangchuControl);
        }
  

        private void MainForm_Load(object sender, EventArgs e)
        {
            TrangChuControl trangchuControl = new TrangChuControl(manv);
            LoadControl(trangchuControl);

            
            MessageBox.Show("Xin chào " + vaitro);
            ten_nv.Text = tennv;
            ApplyRolePermissions();

        }

        private void ApplyRolePermissions()
        {
            // Reset trạng thái của tất cả các panel
            Datban.Enabled = true;
            Danhmuc.Enabled = true;
            Nhanvien.Enabled = true;
            Monan.Enabled = true;
            Khachhang.Enabled = true;
            Ban.Enabled = true;
            Nguyenlieu.Enabled = true;
            Doanhthu.Enabled = true;
            Taikhoan.Enabled = true;              
            // Phân quyền theo vai trò
            switch (vaitro)
            {
                case "Quản lý":
                    // Admin được phép truy cập tất cả
                    break;
                case "Phục vụ":
                    // Disable các chức năng không liên quan
                    Nhanvien.Enabled = false;
                    Monan.Enabled = false;
                    Nguyenlieu.Enabled = false;
                    Doanhthu.Enabled = false;
                    Taikhoan.Enabled = false;
                    break;
                case "Kế toán":
                    // Disable các chức năng không liên quan
                    Datban.Enabled = false;
                    Danhmuc.Enabled = false;
                    Nhanvien.Enabled = false;
                    Monan.Enabled = false;
                    Ban.Enabled = false;
                    Khachhang.Enabled = false;
                    Nguyenlieu.Enabled = false;
                    Taikhoan.Enabled = false;
                    break;
                case "Nhập kho":
                    // Disable các chức năng không liên quan
                    Datban.Enabled = false;
                    Danhmuc.Enabled = false;
                    Nhanvien.Enabled = false;
                    Monan.Enabled = false;
                    Khachhang.Enabled = false;
                    Ban.Enabled = false;
                    Doanhthu.Enabled = false;
                    break;
                case "Đầu bếp":
                    // Disable các chức năng không liên quan
                    Datban.Enabled = false;
                    Danhmuc.Enabled = false;
                    Nhanvien.Enabled = false;
                    Khachhang.Enabled = false;
                    Ban.Enabled = false;
                    Doanhthu.Enabled = false;
                    Taikhoan.Enabled = false;
                    break;
                default:
                    // Vai trò không hợp lệ, disable tất cả
                    Datban.Enabled = false;
                    Danhmuc.Enabled = false;
                    Nhanvien.Enabled = false;
                    Monan.Enabled = false;
                    Khachhang.Enabled = false;
                    Ban.Enabled = false;
                    Nguyenlieu.Enabled = false;
                    Doanhthu.Enabled = false;
                    Taikhoan.Enabled = false;
                    break;
            }
        }


        private void Datban_Click(object sender, EventArgs e)
        {
            DataTable dt = db.getDataTable("SELECT MaNhanVien FROM NhanVien WHERE TenDangNhap = '"+tendangnhap+"'");
            string maNV = dt.Rows[0][0].ToString();
            DatBanControl datbanControl = new DatBanControl(maNV);

            LoadControl(datbanControl);
        }

        private void Danhmuc_Click(object sender, EventArgs e)
        {
            DanhMucControl danhmucControl = new DanhMucControl();
            LoadControl(danhmucControl);
        }

        private void Nhanvien_Click(object sender, EventArgs e)
        {
            NhanVienControl nhanvienControl = new NhanVienControl();
            LoadControl(nhanvienControl);
        }

        private void Monan_Click(object sender, EventArgs e)
        {
            MonAnControl monanControl = new MonAnControl();
            LoadControl(monanControl);
        }

        private void Khachhang_Click(object sender, EventArgs e)
        {
            KhachHangControl khachhangControl = new KhachHangControl();
            LoadControl(khachhangControl);
        }

        private void Ban_Click(object sender, EventArgs e)
        {
            BanControl banControl = new BanControl();
            LoadControl(banControl);
        }

        private void Nguyenlieu_Click(object sender, EventArgs e)
        {
            NguyenLieuControl nguyenlieuControl = new NguyenLieuControl();
            LoadControl(nguyenlieuControl);
        }

        private void Doanhthu_Click(object sender, EventArgs e)
        {
            DoanhThuControl doanhthuControl = new DoanhThuControl();
            LoadControl(doanhthuControl);
        }

        private void Taikhoan_Click(object sender, EventArgs e)
        {
            PhieuNhapControl pn = new PhieuNhapControl();
            LoadControl(pn);
        }
    }
}
