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
    public partial class TrangChuControl : UserControl
    {
        private string maNV;
        public TrangChuControl(string nhanVien)
        {
            this.maNV = nhanVien;
            InitializeComponent();
        }

        private void btn_trangcanhan_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                ThongTinCaNhanControl thongTinCaNhanControl = new ThongTinCaNhanControl(maNV);
                mainForm.LoadControl(thongTinCaNhanControl);
            }
        }

        private void btn_doimk_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                DoiMKControl doiMK = new DoiMKControl(maNV);
                mainForm.LoadControl(doiMK);
            }
        }

        private void btn_dangxuat_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;

            // Tạo instance của Form Đăng nhập
            DangNhap formDangNhap = new DangNhap();

            // Hiển thị Form Đăng nhập
            formDangNhap.Show();

            // Đóng Form hiện tại (MainForm)
            mainForm.Close();
        }

    }
}
