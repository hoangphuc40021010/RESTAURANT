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
    public partial class DangNhap : Form
    {

        DataConnect data = new DataConnect();

       
        public DangNhap()
        {
            InitializeComponent();
        }

        private void btn_dangnhap_Click(object sender, EventArgs e)
        {
            string tendn = txt_dangnhap.Text;
            string pass = txt_mk.Text;

            if (string.IsNullOrWhiteSpace(tendn) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                return;
            }

            string sql = "select * from NhanVien, VaiTro ";
            sql += "where NhanVien.MaVaiTro = VaiTro.MaVaiTro and TenDangNhap = '" + tendn + "' and MatKhau = '" + pass + "' AND MaTrangThai != 'TT03'";
            DataTable dt = data.getDataTable(sql);
            if(dt.Rows.Count == 0)
            {
                MessageBox.Show("Đăng nhập thất bại !");
                txt_dangnhap.Clear();
                txt_mk.Clear();
            }
            else
            {
                MessageBox.Show(" Đăng nhập thành công !");
                MainForm form = new MainForm();
                MainForm.vaitro = dt.Rows[0]["TenVaiTro"].ToString();
                MainForm.tennv = dt.Rows[0]["HoTen"].ToString();
                MainForm.tendangnhap = dt.Rows[0]["TenDangNhap"].ToString();
                MainForm.manv = dt.Rows[0]["MaNhanVien"].ToString();
                form.Show();
                this.Hide();
            }
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Nếu đang ẩn mật khẩu thì hiển thị chữ
            if (txt_mk.UseSystemPasswordChar)
            {
                txt_mk.UseSystemPasswordChar = false; // Hiển thị chữ
            }
            else
            {
                txt_mk.UseSystemPasswordChar = true; // Hiển thị dấu ...
            }
        }
    }
}
