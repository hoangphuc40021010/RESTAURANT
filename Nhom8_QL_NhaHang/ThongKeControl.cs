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
using System.Windows.Forms.DataVisualization.Charting;

namespace Nhom8_QL_NhaHang
{
    public partial class ThongKeControl : UserControl
    {
        DataConnect db = new DataConnect();
        public ThongKeControl()
        {
            InitializeComponent();
        }

        private void LoadDoanhThuChart(int nam)
        {
            SqlParameter[] parameters = 
            {
                new SqlParameter("@Nam", SqlDbType.Int) { Value = nam }
            };

            DataTable dt = db.getDataTableFromProcedure("GetDoanhThuTheoThang", parameters);

            // Xử lý dữ liệu từ dt và hiển thị trên chart
            chart1.Series["DoanhThu"].Points.Clear();
            foreach (DataRow row in dt.Rows)
            {
                int thang = Convert.ToInt32(row["Thang"]);
                decimal doanhThu = Convert.ToDecimal(row["DoanhThu"]);
                chart1.Series["DoanhThu"].Points.AddXY(thang, doanhThu);
            }
        }

        private void ConfigureChart()
        {
            // Đảm bảo rằng bạn đã thêm một Chart control vào form (ví dụ chart1)
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            // Tạo chart area
            ChartArea chartArea = new ChartArea("MainArea");
            chart1.ChartAreas.Add(chartArea);

            // Tạo series DoanhThu và cấu hình
            Series series = new Series("DoanhThu");
            series.ChartType = SeriesChartType.Line;
            series.XValueType = ChartValueType.Int32;  // Giá trị trục X là tháng
            series.YValueType = ChartValueType.Double;  // Giá trị trục Y là doanh thu

            // Thêm series vào chart
            chart1.Series.Add(series);
        }


        public void TK_KH()
        {
            string query = "SELECT COUNT(*) as SoLuongKhachHang FROM KhachHang";
            DataTable dt = db.getDataTable(query);
            textBox1.Text = Environment.NewLine + "Số lượng khách hàng" + Environment.NewLine + dt.Rows[0]["SoLuongKhachHang"].ToString();
        }

        public void TK_DH()
        {
            string query = "SELECT COUNT(*) as SoLuongDonHang FROM DonHang";
            DataTable dt = db.getDataTable(query);
            textBox2.Text = Environment.NewLine + "Số lượng đơn hàng" + Environment.NewLine + dt.Rows[0]["SoLuongDonHang"].ToString();
        }

        public void TK_NV()
        {
            string query = "SELECT COUNT(*) as SoLuongNhanVien FROM NhanVien";
            DataTable dt = db.getDataTable(query);
            textBox3.Text = Environment.NewLine + "Số lượng nhân viên" + Environment.NewLine + dt.Rows[0]["SoLuongNhanVien"].ToString();
        }

        public void TK_MA()
        {
            string query = "SELECT COUNT(*) as SoLuongMonAn FROM MonAn";
            DataTable dt = db.getDataTable(query);
            textBox4.Text = Environment.NewLine + "Số lượng món ăn" + Environment.NewLine + dt.Rows[0]["SoLuongMonAn"].ToString();
        }

        private void ThongKeControl_Load_1(object sender, EventArgs e)
        {
            ConfigureChart();
            comboBox1.Items.Add("2022");
            comboBox1.Items.Add("2023");
            comboBox1.Items.Add("2024");
            comboBox1.Text = "2024";

            // Tải dữ liệu doanh thu từ stored procedure cho năm 2024
            LoadDoanhThuChart(2024);
            TK_KH();
            TK_DH();
            TK_NV();
            TK_MA();
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            string nam = comboBox1.Text;
            LoadDoanhThuChart(int.Parse(nam));
        }
    }
}
