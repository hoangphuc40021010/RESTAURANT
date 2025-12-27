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
    public partial class DoanhThuControl : UserControl
    {
        DataConnect db = new DataConnect();
        public DoanhThuControl()
        {
            InitializeComponent();
        }

        private void DoanhThuControl_Load(object sender, EventArgs e)
        {
            string query = "SELECT dh.MaDonHang, dh.MaBan, dh.MaNhanVien, dh.MaKhachHang, dh.ThoiGianDatHang, dh.ThoiGianCho, dh.ThoiGianBatDau, dh.ThoiGianKetThuc, SUM(ctdh.SoLuong * ma.Gia) AS TongTien FROM DonHang dh JOIN ChiTietDonHang ctdh ON dh.MaDonHang = ctdh.MaDonHang JOIN MonAn ma ON ctdh.MaMonAn = ma.MaMonAn Where dh.ThoiGianKetThuc IS NOT NULL  GROUP BY dh.MaDonHang, dh.MaBan, dh.MaNhanVien, dh.MaKhachHang, dh.ThoiGianDatHang, dh.ThoiGianCho, dh.ThoiGianBatDau, dh.ThoiGianKetThuc";
            DataTable dt = db.getDataTable(query);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime tgbd = dateTimePicker1.Value;
            DateTime tgkt = dateTimePicker2.Value;

            if (tgbd > tgkt)
            {
                MessageBox.Show("Ngày bắt đầu không thể lớn hơn ngày kết thúc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            string queryTgbd = tgbd.ToString("yyyy-MM-dd") + " 00:00:00.000";
            string queryTgkt = tgkt.ToString("yyyy-MM-dd") + " 23:59:59.000";

            string query = "SELECT dh.MaDonHang, dh.MaBan, dh.MaNhanVien, dh.MaKhachHang, dh.ThoiGianDatHang, dh.ThoiGianCho, dh.ThoiGianBatDau, dh.ThoiGianKetThuc, SUM(ctdh.SoLuong * ma.Gia) AS TongTien FROM DonHang dh JOIN ChiTietDonHang ctdh ON dh.MaDonHang = ctdh.MaDonHang JOIN MonAn ma ON ctdh.MaMonAn = ma.MaMonAn WHERE dh.ThoiGianKetThuc IS NOT NULL  AND ThoiGianKetThuc >= '" + queryTgbd + "' AND ThoiGianKetThuc <= '" + queryTgkt + "' GROUP BY dh.MaDonHang, dh.MaBan, dh.MaNhanVien, dh.MaKhachHang, dh.ThoiGianDatHang, dh.ThoiGianCho, dh.ThoiGianBatDau, dh.ThoiGianKetThuc";

            DataTable dt = db.getDataTable(query);
            dataGridView1.DataSource = dt;


            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có đơn hàng trong khoảng thời gian đã chọn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Text = "0";
                return;
            }

            // Tính tổng doanh thu
            double doanhthu = 0;
            foreach (DataRow dr in dt.Rows)
            {
                if (dr["TongTien"] != DBNull.Value)
                {
                    doanhthu += Convert.ToDouble(dr["TongTien"]);
                }
            }

            // Hiển thị doanh thu vào TextBox
            textBox1.Text = doanhthu.ToString("N2");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                ThongKeControl thongkeControl = new ThongKeControl();
                mainForm.LoadControl(thongkeControl);
            }
        }
    }
}
