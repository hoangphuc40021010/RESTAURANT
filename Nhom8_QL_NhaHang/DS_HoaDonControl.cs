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
    public partial class DS_HoaDonControl : UserControl
    {
        DataConnect db = new DataConnect();
        public string maNV;
        public string maHD;
        public DS_HoaDonControl(String maNV)
        {
            InitializeComponent();
            this.maNV = maNV;
            HT_DsHoaDon();

            // Định dạng DateTimePicker
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd-MM-yyyy HH:mm:ss"; // Định dạng ngày tháng
        }

        public void HT_DsHoaDon()
        {
            DataTable dt = db.getDataTable("SELECT dh.MaDonHang,dh.MaBan,dh.MaKhachHang,dh.ThoiGianDatHang, dh.ThoiGianBatDau,dh.ThoiGianKetThuc,COUNT(ctdh.MaChiTietDonHang) AS 'SoLuongMonAn',SUM(ctdh.SoLuong * ma.Gia) AS 'TongTien' FROM DonHang dh JOIN ChiTietDonHang ctdh ON ctdh.MaDonHang = dh.MaDonHang JOIN MonAn ma ON ctdh.MaMonAn = ma.MaMonAn WHERE dh.ThoiGianKetThuc  IS NULL GROUP BY dh.MaDonHang,dh.MaBan,dh.MaKhachHang,dh.ThoiGianDatHang, dh.ThoiGianBatDau,dh.ThoiGianKetThuc");
            dataGridView1.DataSource = dt;
            //dataGridView1.Columns[""].Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "")
            {
                MessageBox.Show("Chưa chọn bàn để cập nhật !!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);                
            }
            else
            {
                string ThoiGianKetThuc = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                int ketqua = db.getNonQuery("UPDATE DonHang SET ThoiGianKetThuc = '" + ThoiGianKetThuc + "' WHERE MaDonHang = '"+textBox1.Text+"'");
                if(ketqua == 1)
                {
                    HT_DsHoaDon();
                    MessageBox.Show("Cập nhật thành công !!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);                                   
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại !!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);                                   
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                DatBanControl datBan = new DatBanControl(maNV);
                mainForm.LoadControl(datBan);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            dateTimePicker2.Value = DateTime.Now;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["MaDonHang"].Value.ToString();
                textBox2.Text = row.Cells["MaBan"].Value.ToString();
                textBox3.Text = row.Cells["MaKhachHang"].Value.ToString();

                maHD = textBox1.Text;
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string search = txt_Search.Text;
            DataTable dt = db.getDataTable("SELECT dh.MaDonHang,dh.MaBan,dh.MaKhachHang,dh.ThoiGianDatHang, dh.ThoiGianBatDau,dh.ThoiGianKetThuc,COUNT(ctdh.MaChiTietDonHang) AS 'SoLuongMonAn',SUM(ctdh.SoLuong * ma.Gia) FROM DonHang dh JOIN ChiTietDonHang ctdh ON ctdh.MaDonHang = dh.MaDonHang JOIN MonAn ma ON ctdh.MaMonAn = ma.MaMonAn WHERE dh.ThoiGianKetThuc  IS NULL AND dh.MaBan = '"+search+"' GROUP BY dh.MaDonHang,dh.MaBan,dh.MaKhachHang,dh.ThoiGianDatHang, dh.ThoiGianBatDau,dh.ThoiGianKetThuc");
            if(dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else{
                DataTable dt1 = (DataTable)dataGridView1.DataSource;

                // Kiểm tra DataSource có hợp lệ
                if (dt1 != null)
                {
                    dt1.Rows.Clear(); // Xóa tất cả các dòng trong DataTable
                }
                dataGridView1.DataSource = dt;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(radioButton1.Checked)
            {
                DataTable dt1 = (DataTable)dataGridView1.DataSource;

                // Kiểm tra DataSource có hợp lệ
                if (dt1 != null)
                {
                    dt1.Rows.Clear(); // Xóa tất cả các dòng trong DataTable
                }
                DataTable dt2 = db.getDataTable("SELECT dh.MaDonHang,dh.MaBan,dh.MaKhachHang,dh.ThoiGianDatHang, dh.ThoiGianBatDau,dh.ThoiGianKetThuc,COUNT(ctdh.MaChiTietDonHang) AS 'SoLuongMonAn',SUM(ctdh.SoLuong * ma.Gia) AS 'TongTien' FROM DonHang dh JOIN ChiTietDonHang ctdh ON ctdh.MaDonHang = dh.MaDonHang JOIN MonAn ma ON ctdh.MaMonAn = ma.MaMonAn WHERE dh.ThoiGianKetThuc  IS NULL AND dh.ThoiGianDatHang IS NOT NULL GROUP BY dh.MaDonHang,dh.MaBan,dh.MaKhachHang,dh.ThoiGianDatHang, dh.ThoiGianBatDau,dh.ThoiGianKetThuc");
                dataGridView1.DataSource = dt2;
            }
            else if (radioButton2.Checked)
            {
                DataTable dt1 = (DataTable)dataGridView1.DataSource;

                // Kiểm tra DataSource có hợp lệ
                if (dt1 != null)
                {
                    dt1.Rows.Clear(); // Xóa tất cả các dòng trong DataTable
                }
                DataTable dt2 = db.getDataTable("SELECT dh.MaDonHang,dh.MaBan,dh.MaKhachHang,dh.ThoiGianDatHang, dh.ThoiGianBatDau,dh.ThoiGianKetThuc,COUNT(ctdh.MaChiTietDonHang) AS 'SoLuongMonAn',SUM(ctdh.SoLuong * ma.Gia) AS 'TongTien' FROM DonHang dh JOIN ChiTietDonHang ctdh ON ctdh.MaDonHang = dh.MaDonHang JOIN MonAn ma ON ctdh.MaMonAn = ma.MaMonAn WHERE dh.ThoiGianKetThuc  IS NULL AND dh.ThoiGianDatHang IS NULL GROUP BY dh.MaDonHang,dh.MaBan,dh.MaKhachHang,dh.ThoiGianDatHang, dh.ThoiGianBatDau,dh.ThoiGianKetThuc");
                dataGridView1.DataSource = dt2;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Phải chọn 1 hóa đơn để xuất hóa đơn !!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MainForm mainForm = this.ParentForm as MainForm;
                if (mainForm != null)
                {
                    maHD = textBox1.Text;
                    ThanhToanControl thanhToan = new ThanhToanControl(maNV, maHD);
                    mainForm.LoadControl(thanhToan);
                }
            }

        }
    }
}
