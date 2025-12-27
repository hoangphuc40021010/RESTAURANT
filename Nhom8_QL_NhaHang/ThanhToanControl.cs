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
    public partial class ThanhToanControl : UserControl
    {
        private string MaNV;
        private string maHD;
        DataConnect db = new DataConnect();
        public ThanhToanControl(string maNV, string maHD)
        {
            this.maHD = maHD;
            this.MaNV = maNV;
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                DS_HoaDonControl ds_HoaDon = new DS_HoaDonControl(MaNV);
                mainForm.LoadControl(ds_HoaDon);
            }
        }

        private void ThanhToanControl_Load(object sender, EventArgs e)
        {
            ShowReport();
        }

        private void ShowReport()
        {
            try
            {
                
                DataTable reportData = db.getDataTable("SELECT dh.MaDonHang,nv.HoTen AS 'TenKhachHang',ba.TenBan,kh.HoTen AS 'TenNhanVien',dh.ThoiGianBatDau,ctdh.SoLuong,ma.TenMonAn,ma.Gia,(ctdh.SoLuong * ma.Gia) AS 'ThanhTien' FROM DonHang dh JOIN ChiTietDonHang ctdh ON ctdh.MaDonHang = dh.MaDonHang JOIN MonAn ma ON ctdh.MaMonAn = ma.MaMonAn  JOIN KhachHang kh ON kh.MaKhachHang = DH.MaKhachHang JOIN BanAn ba ON ba.MaBan = dh.MaBan JOIN NhanVien nv ON nv.MaNhanVien = dh.MaNhanVien WHERE ctdh.MaDonHang ='"+maHD+"'");

                // Tạo đối tượng báo cáo và gán dữ liệu
                CrystalReport1 rpt = new CrystalReport1();
                rpt.SetDataSource(reportData); // Gán DataTable vào báo cáo

                // Cấu hình viewer và gán báo cáo
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayStatusBar = false;
                crystalReportViewer1.DisplayToolbar = true;
                crystalReportViewer1.ShowGroupTreeButton = false;
                crystalReportViewer1.EnableDrillDown = false;

                // Ẩn Tool Panel nếu cần
                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị báo cáo: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
