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
    public partial class DatBanControl : UserControl
    {
        public string maNV;
        DataConnect db = new DataConnect();
        bool flat = false;

        public DatBanControl(string maNV)
        {
            InitializeComponent();
            this.maNV = maNV;
            comboBox_DM.SelectedIndexChanged += comboBox_DM_SelectedIndexChanged;
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd-MM-yyyy HH:mm";


        }

        public void HT_DanhMuc()
        {
            DataConnect data = new DataConnect();
            string sql = "SELECT * FROM DanhMucMonAn";
            DataTable dt = data.getDataTable(sql);

            
            comboBox_DM.DataSource = dt;
            comboBox_DM.DisplayMember = "TenDanhMuc"; 
            comboBox_DM.ValueMember = "MaDanhMuc";   
        }

        public void HT_MonAn(string maDanhMuc)
        {
            DataConnect data = new DataConnect();
            string sql = "SELECT MaMonAn, TenMonAn FROM MonAn WHERE MaDanhMuc = N'" + maDanhMuc + "'";
            DataTable dt = data.getDataTable(sql);

            comboBox_MA.DataSource = dt;
            comboBox_MA.DisplayMember = "TenMonAn";
            comboBox_MA.ValueMember = "MaMonAn";
        }

        public void HT_BanAn()
        {
            DataConnect db = new DataConnect();
            DataTable dt = db.getDataTable("SELECT * FROM BanAn");

            foreach(DataRow row in dt.Rows)
            {
                String text = row["TenBan"].ToString();
                String matrangthai = row["MaTrangThai"].ToString();
                String maBanAn = row["MaBan"].ToString();
                AddTableButton(text,matrangthai,maBanAn);
            }
        }

        public string maHoaDonTuDong()
        {
            DataConnect db = new DataConnect();
            string maHD = "HD" + DateTime.Now.ToString("ddMMyyyy");
            DataTable dt = db.getDataTable("SELECT TOP 1 MaDonHang FROM DonHang WHERE MaDonHang LIKE '" + maHD + "%' ORDER BY MaDonHang DESC");
            if(dt.Rows.Count == 0)
            {
                maHD += "001";
            }
            else
            {
                int stt = int.Parse(dt.Rows[0][0].ToString().Substring(10)) + 1;
                if(stt.ToString().Length == 1)
                {
                    maHD = maHD + "00" + stt;
                }
                else if (stt.ToString().Length == 2)
                {
                    maHD = maHD + "0" + stt;
                }
                else
                {
                    maHD = maHD + stt;
                }
                
            }

            return maHD;
        }

        private void comboBox_DM_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Khi danh mục thay đổi, lấy MaDanhMuc từ comboBox_DM để cập nhật lại danh sách món ăn
            string maDanhMuc = comboBox_DM.SelectedValue.ToString();
            HT_MonAn(maDanhMuc);
        }
        private void DatBanControl_Load(object sender, EventArgs e)
        {
            textBox2.Text = this.maNV;
            HT_DanhMuc();
            if (comboBox_DM.Items.Count > 0)
            {
                string maDanhMuc = comboBox_DM.SelectedValue.ToString();
                HT_MonAn(maDanhMuc);
            }


            DataTable dt = new DataTable();
            dt.Columns.Add("Tên Món Ăn");
            dt.Columns.Add("Số Lượng");
            dt.Columns.Add("Đơn Giá");
            dt.Columns.Add("Thành Tiền");
            textBox4.Text = maHoaDonTuDong();
            HT_BanAn();
            dataGridView_DatBan.DataSource = dt;
        }


        // Hàm để lấy đơn giá từ cơ sở dữ liệu
        private int GetDonGia(string maMonAn)
        {
            DataConnect data = new DataConnect();
            string sql = "SELECT Gia FROM MonAn WHERE MaMonAn = @MaMonAn";
            SqlCommand cmd = new SqlCommand(sql, data.con);
            cmd.Parameters.AddWithValue("@MaMonAn", maMonAn);

            try
            {
                data.Open();
                object result = cmd.ExecuteScalar();
                data.Close();

                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    return 0; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy đơn giá: " + ex.Message);
                data.Close();
                return 0;
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dataGridView_DatBan.DataSource;

            if (comboBox_MA.SelectedValue != null)
            {
                string tenMonAn = comboBox_MA.Text;
                string maMonAn = comboBox_MA.SelectedValue.ToString();
                int donGia = GetDonGia(maMonAn);

                if (donGia > 0)
                {
                    // Kiểm tra món ăn có tồn tại trong bảng chưa
                    bool isMonAnTonTai = false;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["Tên Món Ăn"].ToString() == tenMonAn)
                        {
                            // Nếu món ăn đã tồn tại, cập nhật số lượng và thành tiền
                            int soLuongHienTai = int.Parse(row["Số lượng"].ToString());
                            int soLuongMoi = soLuongHienTai + (int)numericUpDown_SL.Value;
                            int thanhTienMoi = donGia * soLuongMoi;

                            // Cập nhật số lượng và thành tiền
                            row["Số lượng"] = soLuongMoi;
                            row["Thành Tiền"] = thanhTienMoi;
                            txt_TT.Text = tinhTongTien().ToString();
                            isMonAnTonTai = true;  // Đánh dấu món ăn đã tồn tại
                            break;
                        }
                    }

                    // Nếu món ăn chưa tồn tại trong bảng, thêm món ăn mới
                    if (!isMonAnTonTai)
                    {
                        int soLuong = (int)numericUpDown_SL.Value;
                        int thanhTien = donGia * soLuong;

                        DataRow dr = dt.NewRow();
                        dr["Tên Món Ăn"] = tenMonAn;
                        dr["Số lượng"] = soLuong;
                        dr["Đơn Giá"] = donGia;
                        dr["Thành Tiền"] = thanhTien;
                        dt.Rows.Add(dr);
                        txt_TT.Text = tinhTongTien().ToString();
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy đơn giá cho món ăn.");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một món ăn hợp lệ.");
            }
        }


        double tinhTongTien()
        {
            double tong = 0;
            DataTable dt = (DataTable)dataGridView_DatBan.DataSource;
            foreach (DataRow dr in dt.Rows)
            {
                tong = tong + double.Parse(dr["Đơn Giá"].ToString()) * double.Parse(dr["Số Lượng"].ToString());
            }
            return tong;
        }

        private void dataGridView_DatBan_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            txt_TT.Text = tinhTongTien().ToString();
        }

        private string TimMaMonAn(string name)
        {
            DataTable dt = db.getDataTable("SELECT * FROM MonAn");

            foreach (DataRow row in dt.Rows)
            {
                if(row["TenMonAn"].ToString() == name)
                {
                    return row["MaMonAn"].ToString();
                }
            }

            return null;
        }

        public bool kiemTraMaKhachHang(string maKhachHang)
        {
            DataTable dt = db.getDataTable("SELECT * FROM KhachHang WHERE MaKhachHang = '"+maKhachHang+"'");
            if(dt.Rows.Count == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private void button26_Click(object sender, EventArgs e)
        {
            DataTable data = (DataTable)dataGridView_DatBan.DataSource;
            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "" && data.Rows.Count != 0)
            {
                DataConnect db = new DataConnect();
                string maHD = textBox4.Text;
                string maKH = textBox1.Text;
                if (kiemTraMaKhachHang(maKH) == false)
                {
                    MessageBox.Show("Mã khách hàng không tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string maNV = textBox2.Text;
                string maBA = textBox3.Text;
                string TGBD = dateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss");
                string TG_HienTai = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                if(radioButton2.Checked)
                {
                    int kq = db.getNonQuery("INSERT INTO DonHang (MaDonHang, MaBan, MaNhanVien, MaKhachHang, ThoiGianBatDau) VALUES ('" + maHD + "', '" + maBA + "', '" + maNV + "', '" + maKH + "', '" + TG_HienTai + "')");
                    if(kq == 1)
                    {
                        DataTable dt = (DataTable)dataGridView_DatBan.DataSource;
                        foreach (DataRow row in dt.Rows)
                        {
                            string maMA = TimMaMonAn(row["Tên Món Ăn"].ToString());
                            string soLuong = row["Số lượng"].ToString();
                            int ketqua = db.getNonQuery("INSERT INTO ChiTietDonHang (MaDonHang, MaMonAn, SoLuong) VALUES ('" + maHD + "', '" + maMA + "', " + soLuong + ")");

                        }
                        DeleteDataForm();
                        panel3.Controls.Clear();
                        HT_BanAn();
                        MessageBox.Show("Thêm hóa đơn thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Thêm hóa đơn thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else // Đặt trước
                {
                    string maBan = textBox3.Text;
                    string gioHienTai = DateTime.Now.ToString("yyyy-MM-dd");

                    DataTable kiemtra = db.getDataTable("SELECT * FROM DonHang dh JOIN BanAn ba ON dh.MaBan = ba.MaBan WHERE ba.MaBan = '"+maBA+"' AND dh.ThoiGianKetThuc IS NULL AND dh.ThoiGianBatDau BETWEEN '"+gioHienTai+" 00:00:00' AND '"+gioHienTai+" 23:59:59';");
                    if (kiemtra.Rows.Count != 0)
                    {
                        MessageBox.Show("Ngày ngày này, bàn này đã có người đặt trước!!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);                        
                    }
                    else
                    {
                        int kq = db.getNonQuery("INSERT INTO DonHang (MaDonHang, MaBan, MaNhanVien, MaKhachHang, ThoiGianDatHang, ThoiGianCho, ThoiGianBatDau) VALUES ('" + maHD + "', '" + maBA + "', '" + maNV + "', '" + maKH + "', '" + TG_HienTai + "', 15, '" + TGBD + "')");
                        if (kq == 1)
                        {
                            DataTable dt = (DataTable)dataGridView_DatBan.DataSource;
                            foreach (DataRow row in dt.Rows)
                            {
                                string maMA = TimMaMonAn(row["Tên Món Ăn"].ToString());
                                string soLuong = row["Số lượng"].ToString();
                                int ketqua = db.getNonQuery("INSERT INTO ChiTietDonHang (MaDonHang, MaMonAn, SoLuong) VALUES ('" + maHD + "', '" + maMA + "', " + soLuong + ")");

                            }
                            DeleteDataForm();
                            panel3.Controls.Clear();
                            HT_BanAn();
                            MessageBox.Show("Thêm hóa đơn thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Thêm hóa đơn thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }                   
                }
            }
            else if(data.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món ăn không thể tạo hóa đơn !!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);        
            }
            else
            {
                MessageBox.Show("Không được để trống thông tin !!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);        
            }
        }

        public void DeleteDataForm()
        {
            textBox1.Clear();
            textBox3.Clear();
            textBox4.Text = maHoaDonTuDong();
            DataTable dt = (DataTable)dataGridView_DatBan.DataSource;

            // Kiểm tra DataSource có hợp lệ
            if (dt != null)
            {
                dt.Rows.Clear(); // Xóa tất cả các dòng trong DataTable
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if(mainForm != null)
            {
                DS_HoaDonControl DS_HoaDon = new DS_HoaDonControl(maNV);
                mainForm.LoadControl(DS_HoaDon);
            }
        }

        private bool KT_Sap_ToiGio(string MaBan)
        {
            // Lấy ra thời gian bắt đầu
            DataTable dt = db.getDataTable("SELECT ThoiGianBatDau FROM DonHang dh JOIN BanAn ba ON ba.MaBan = dh.MaBan WHERE ThoiGianKetThuc IS NULL AND ThoiGianDatHang IS NOT NULL AND ba.MaBan = '" + MaBan + "'");

            // Kiểm tra có dữ liệu không
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu thời gian bắt đầu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            // Lấy thời gian bắt đầu từ bảng
            DateTime thoiGianBatDau = Convert.ToDateTime(dt.Rows[0]["ThoiGianBatDau"]);

            // Lấy thời gian hiện tại
            DateTime thoiGianHienTai = DateTime.Now;

            // Kiểm tra nếu thời gian bắt đầu cách thời gian hiện tại dưới 1 giờ
            if ((thoiGianBatDau - thoiGianHienTai).TotalHours <= 1)
            {
                return true; // Gần tới giờ, không nhận khách
            }
            else
            {
                return false; // Vẫn còn đủ thời gian
            }
        }

        private void AddTableButton(string text, string MaTrangThai, string maBanAn)
        {
            // Kích thước nút
            int buttonWidth = 70;
            int buttonHeight = 70;

            // Khoảng cách giữa các nút
            int paddingX = 10; // Khoảng cách ngang (giữa các nút)
            int paddingY = 10; // Khoảng cách dọc (giữa các hàng)

            // Vị trí bắt đầu
            int startX = 10;
            int startY = 10;

            // Số nút mỗi hàng
            int buttonsPerRow = 5;

            // Tổng số nút hiện tại trong Panel
            int buttonCount = panel3.Controls.Count;

            // Xác định vị trí của nút tiếp theo
            int row = buttonCount / buttonsPerRow; // Hàng hiện tại
            int col = buttonCount % buttonsPerRow; // Cột hiện tại

            int x = startX + col * (buttonWidth + paddingX); // Tính X
            int y = startY + row * (buttonHeight + paddingY); // Tính Y

            // Tạo Button mới
            if(MaTrangThai == "TT01")
            {
                Button tableButton = new Button
                {
                    Text = text,
                    Size = new Size(buttonWidth, buttonHeight),
                    Location = new Point(x, y),
                    BackColor = Color.Red,
                    Name = maBanAn,
                };
                tableButton.Click += Button_Click;
                panel3.Controls.Add(tableButton);
            }
            else if (MaTrangThai == "TT02")
            {
                Button tableButton = new Button
                {
                   Text = text,
                     Size = new Size(buttonWidth, buttonHeight),
                     Location = new Point(x, y),
                    BackColor = Color.Gray,
                   Name = maBanAn,
                };
                tableButton.Click += Button_Click;
                panel3.Controls.Add(tableButton);
            }
            else if (MaTrangThai == "TT03")
            {
                if (KT_Sap_ToiGio(maBanAn))
                {
                    Button tableButton = new Button
                    {
                        Text = text,
                        Size = new Size(buttonWidth, buttonHeight),
                        Location = new Point(x, y),
                        BackColor = Color.Yellow,
                        Name = maBanAn,
                    };
                    tableButton.Click += Button_Click;
                    panel3.Controls.Add(tableButton);
                }
                else
                {
                    Button tableButton = new Button
                    {
                        Text = text,
                        Size = new Size(buttonWidth, buttonHeight),
                        Location = new Point(x, y),
                        BackColor = Color.Green,
                        Name = maBanAn,
                    };
                    tableButton.Click += Button_Click;
                    panel3.Controls.Add(tableButton);
                }             
            }
            else
            {
                Button tableButton = new Button
                {
                    Text = text,
                    Size = new Size(buttonWidth, buttonHeight),
                    Location = new Point(x, y),
                    BackColor = Color.Green,
                    Name = maBanAn,
                };
                tableButton.Click += Button_Click;
                panel3.Controls.Add(tableButton);
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if(btn.BackColor == Color.Red && flat == false)
            {
                MessageBox.Show("Bàn ăn đang hoạt động!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (btn.BackColor == Color.Red && flat == true)
            {
                DataTable dt2 = (DataTable)dataGridView_DatBan.DataSource;

                // Kiểm tra DataSource có hợp lệ
                if (dt2 != null)
                {
                    dt2.Rows.Clear(); // Xóa tất cả các dòng trong DataTable
                }

                textBox3.Text = btn.Name;
                DataTable dt = db.getDataTable("SELECT dh.MaDonHang,dh.MaKhachHang,dh.MaBan,ma.TenMonAn,ctdh.SoLuong,ma.Gia FROM DonHang dh JOIN ChiTietDonHang ctdh ON dh.MaDonHang = ctdh.MaDonHang JOIN MonAn ma ON ctdh.MaMonAn = ma.MaMonAn WHERE dh.ThoiGianKetThuc IS NULL AND dh.MaBan = '"+btn.Name+"'");
                if(dt.Rows.Count != 0)
                {
                    textBox4.Text = dt.Rows[0]["MaDonHang"].ToString();
                    textBox1.Text = dt.Rows[0]["MaKhachHang"].ToString();
                    textBox3.Text = dt.Rows[0]["MaBan"].ToString();
                    DataTable dt1 = (DataTable)dataGridView_DatBan.DataSource;
                    foreach(DataRow row in dt.Rows)
                    {
                        int soLuong = int.Parse(row["SoLuong"].ToString());
                        double donGia = double.Parse(row["Gia"].ToString());

                        DataRow dr = dt1.NewRow();
                        dr["Tên Món Ăn"] = row["TenMonAn"];
                        dr["Số lượng"] = soLuong;
                        dr["Đơn Giá"] = donGia;
                        dr["Thành Tiền"] = (soLuong* donGia).ToString();
                        dt1.Rows.Add(dr);
                        txt_TT.Text = tinhTongTien().ToString();
                    }
                }
                else {
                    MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


            }
            else if (btn.BackColor == Color.Gray)
            {
                MessageBox.Show("Bàn ăn đang bảo trì!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (btn.BackColor == Color.Yellow && flat == true)
            {
                DataTable dt2 = (DataTable)dataGridView_DatBan.DataSource;

                // Kiểm tra DataSource có hợp lệ
                if (dt2 != null)
                {
                    dt2.Rows.Clear(); // Xóa tất cả các dòng trong DataTable
                }

                textBox3.Text = btn.Name;
                DataTable dt = db.getDataTable("SELECT dh.MaDonHang,dh.MaKhachHang,dh.MaBan,ma.TenMonAn,ctdh.SoLuong,ma.Gia FROM DonHang dh JOIN ChiTietDonHang ctdh ON dh.MaDonHang = ctdh.MaDonHang JOIN MonAn ma ON ctdh.MaMonAn = ma.MaMonAn WHERE dh.ThoiGianKetThuc IS NULL AND dh.MaBan = '" + btn.Name + "'");
                if (dt.Rows.Count != 0)
                {
                    textBox4.Text = dt.Rows[0]["MaDonHang"].ToString();
                    textBox1.Text = dt.Rows[0]["MaKhachHang"].ToString();
                    textBox3.Text = dt.Rows[0]["MaBan"].ToString();
                    DataTable dt1 = (DataTable)dataGridView_DatBan.DataSource;
                    foreach (DataRow row in dt.Rows)
                    {
                        int soLuong = int.Parse(row["SoLuong"].ToString());
                        double donGia = double.Parse(row["Gia"].ToString());

                        DataRow dr = dt1.NewRow();
                        dr["Tên Món Ăn"] = row["TenMonAn"];
                        dr["Số lượng"] = soLuong;
                        dr["Đơn Giá"] = donGia;
                        dr["Thành Tiền"] = (soLuong * donGia).ToString();
                        dt1.Rows.Add(dr);
                        txt_TT.Text = tinhTongTien().ToString();
                    }
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (btn.BackColor == Color.Yellow && flat == false)
            {
                MessageBox.Show("Bàn ăn đã có người đặt trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);        
            }
            else
            {
                textBox3.Text = btn.Name;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                dateTimePicker1.Enabled = true;
            }
            else if (radioButton2.Checked)
            {
                dateTimePicker1.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView_DatBan.SelectedRows.Count > 0)
            {
                // Lấy dòng được chọn và xóa nó
                foreach (DataGridViewRow row in dataGridView_DatBan.SelectedRows)
                {
                    // Xóa dòng đã chọn
                    dataGridView_DatBan.Rows.Remove(row);
                }
                txt_TT.Text = tinhTongTien().ToString();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label10.Text = "Cập nhật: ON";
            flat = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {

            if(textBox3.Text != "" && flat == true)
            {
                string maBan = textBox3.Text;
                string maDH = textBox4.Text;
                db.getNonQuery("UPDATE DonHang SET MaBan = '" + maBan + "' WHERE MaDonHang = '" + maDH + "'"); // Cập nhật hóa đơn
                db.getNonQuery("DELETE FROM ChiTietDonHang WHERE MaDonHang = '" + maDH + "'"); // Cập nhật chi tiết

                DataTable dt = (DataTable)dataGridView_DatBan.DataSource;
                foreach (DataRow row in dt.Rows)
                {
                    string maMA = TimMaMonAn(row["Tên Món Ăn"].ToString());
                    string soLuong = row["Số lượng"].ToString();
                    int ketqua = db.getNonQuery("INSERT INTO ChiTietDonHang (MaDonHang, MaMonAn, SoLuong) VALUES ('" + maDH + "', '" + maMA + "', " + soLuong + ")");

                }
                DeleteDataForm();
                panel3.Controls.Clear();
                HT_BanAn();

                flat = false;
                label10.Text = "Cập nhật: OFF";
            }
            else
            {
                MessageBox.Show("Phải bật chức năng cập nhật hoặc phải điền đầy đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                flat = false;
                label10.Text = "Cập nhật: OFF";
            }
        }

        private void comboBox_MA_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maMonAn = comboBox_MA.SelectedValue.ToString();
            DataTable dt = db.getDataTable("SELECT SoLuong FROM MonAn WHERE MaMonAn = '"+maMonAn+"'");
            numericUpDown_SL.Maximum = int.Parse(dt.Rows[0][0].ToString());
        }


    }
}
