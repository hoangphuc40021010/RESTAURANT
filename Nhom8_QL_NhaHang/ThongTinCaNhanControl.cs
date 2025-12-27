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
    public partial class ThongTinCaNhanControl : UserControl
    {
        string maNV;
        public ThongTinCaNhanControl(string maNV)
        {
            this.maNV = maNV;
            InitializeComponent();         
            ht_dangnhap.ReadOnly = true;
            ht_ten.ReadOnly = true;
            ht_vaitro.ReadOnly = true;
            ht_email.ReadOnly = true;
            ht_sdt.ReadOnly = true;
            HienThiThongTinNhanVien();
        }

        //PT hiển thị thông tin người dùng
        public void HienThiThongTinNhanVien()
        {
            DataConnect data = new DataConnect();
            string sql = "SELECT TenDangNhap, HoTen, TenVaiTro, Email, SoDienThoai FROM NhanVien, VaiTro WHERE MaNhanVien = '"+ maNV +"' and NhanVien.MaVaiTro = VaiTro.MaVaiTro ";
            DataTable dt = data.getDataTable(sql);
            if(dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                ht_dangnhap.Text = dr["TenDangNhap"].ToString();
                ht_ten.Text = dr["HoTen"].ToString();
                ht_vaitro.Text = dr["TenVaiTro"].ToString();
                ht_email.Text = dr["Email"].ToString();
                ht_sdt.Text = dr["SoDienThoai"].ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin nhân viên");
            }

        }


        private void btn_thoat_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;

            if (mainForm != null)
            {
                TrangChuControl trangChuControl = new TrangChuControl(maNV);
                mainForm.LoadControl(trangChuControl);
            }
        }
    }
}
