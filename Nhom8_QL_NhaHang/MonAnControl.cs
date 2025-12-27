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
    public partial class MonAnControl : UserControl
    {
        DataConnect db = new DataConnect();
        public MonAnControl()
        {
            InitializeComponent();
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

        public void HT_TrangThai()
        {
            comboBox_TT.Items.Clear();
            comboBox_TT.Items.Add("Còn hàng");
            comboBox_TT.Items.Add("Hết hàng");
            comboBox_TT.Items.Add("Tạm ngưng");
            if (comboBox_TT.Items.Count > 0)
            {
                comboBox_TT.SelectedIndex = 0;
            }
        }


        public void HT_MonAn(string searchKeyword = "")
        {
            DataConnect data = new DataConnect();
            string sql;
            SqlParameter[] parameters = null;

            // Nếu có từ khóa tìm kiếm, áp dụng vào câu truy vấn SQL
            if (!string.IsNullOrEmpty(searchKeyword))
            {
                sql = "SELECT MaMonAn, TenMonAn, Gia, TrangThai, DanhMucMonAn.TenDanhMuc, MonAn.MaDanhMuc, SoLuong FROM MonAn JOIN DanhMucMonAn ON MonAn.MaDanhMuc= DanhMucMonAn.MaDanhMuc WHERE TenMonAn LIKE @searchKeyword";
                parameters = new SqlParameter[1];
                parameters[0] = new SqlParameter("@searchKeyword", "%" + searchKeyword + "%");
            }
            else
            {
                // Nếu không có từ khóa tìm kiếm, hiển thị toàn bộ danh sách món ăn
                sql = "SELECT MaMonAn, TenMonAn, Gia, TrangThai, DanhMucMonAn.TenDanhMuc, MonAn.MaDanhMuc, SoLuong FROM MonAn JOIN DanhMucMonAn ON MonAn.MaDanhMuc= DanhMucMonAn.MaDanhMuc";
            }

            // Thực hiện truy vấn với tham số tìm kiếm (nếu có)
            DataTable dt = data.getDataTableWithParameters(sql, parameters);

            // Kiểm tra nếu không có dữ liệu trả về
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy món ăn nào.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Đảm bảo cập nhật DataGridView với nguồn dữ liệu mới
            dataGridView_MonAn.DataSource = dt;

            // Thiết lập tên cột hiển thị cho DataGridView
            dataGridView_MonAn.Columns["MaMonAn"].HeaderText = "Mã Món Ăn";
            dataGridView_MonAn.Columns["TenMonAn"].HeaderText = "Tên Món Ăn";
            dataGridView_MonAn.Columns["Gia"].HeaderText = "Đơn Giá";
            dataGridView_MonAn.Columns["TrangThai"].HeaderText = "Trạng Thái";
            dataGridView_MonAn.Columns["TenDanhMuc"].HeaderText = "Danh Mục";
            dataGridView_MonAn.Columns["MaDanhMuc"].Visible = false;
        }

        private void MonAnControl_Load(object sender, EventArgs e)
        {          
            HT_TrangThai();
            HT_DanhMuc();
            HT_MonAn();
            txt_Ma.Text = MaMonAnTuDong();
            // Gắn sự kiện CellClick cho DataGridView
            dataGridView_MonAn.CellClick += dataGridView_MonAn_CellClick;
        }

        public string MaMonAnTuDong()
        {
            DataTable dt = db.getDataTable("SELECT TOP 1 MaMonAn FROM MonAn ORDER BY MaMonAn DESC");
            string maMonAn = "MA";
            int stt = int.Parse(dt.Rows[0][0].ToString().Substring(2)) + 1;
            if(stt.ToString().Length == 1)
            {
                maMonAn = maMonAn + "00" +stt.ToString();
            }
            else if (stt.ToString().Length == 2)
            {
                maMonAn = maMonAn + "0" + stt.ToString();
            }
            else
            {
                maMonAn = maMonAn + stt.ToString();
            }
            return maMonAn;
        }

        // Sự kiện khi người dùng click vào một hàng trong DataGridView
        private void dataGridView_MonAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy dòng hiện tại (e.RowIndex là chỉ số của hàng được chọn)
                DataGridViewRow row = dataGridView_MonAn.Rows[e.RowIndex];

                txt_Ma.Text = row.Cells["MaMonAn"].Value.ToString();
                txt_Ten.Text = row.Cells["TenMonAn"].Value.ToString();
                comboBox_DM.SelectedValue = row.Cells["MaDanhMuc"].Value;
                txt_Gia.Text = row.Cells["Gia"].Value.ToString();

                // Thiết lập trạng thái cho comboBox_TT
                string trangThai = row.Cells["TrangThai"].Value.ToString();
                comboBox_TT.SelectedItem = trangThai; // Gán giá trị tương ứng vào SelectedItem
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string searchKeyword = txt_TimKiem.Text.Trim();

            HT_MonAn(searchKeyword);
        }

        private void btn_Xem_Click(object sender, EventArgs e)
        {
            HT_MonAn();
            txt_Ma.Text = MaMonAnTuDong();
        }

        bool KTTrungMaMonAn(string maMonAn)
        {
            DataConnect data = new DataConnect();
            string sqlquery = "select count(*) from MonAn Where MaMonAn='" + maMonAn + "'";
            int r = data.getScalar(sqlquery);
            if (r == 0)
                return true;
            return false;
        }

        public bool KT_maMAtrongDH(string maMonAN)
        {
            DataTable dt = db.getDataTable("SELECT TOP 1 * FROM ChiTietDonHang WHERE MaMonAn = '"+maMonAN+"'");
            if(dt.Rows.Count != 0)
            {
                return true; // Tồn tại
            }
            else{
                return false; // Không tồn tại
            }
        }

         public bool KT_maMAtrongCB(string maMonAN)
        {
            DataTable dt = db.getDataTable("SELECT TOP 1 * FROM ChiTietDonHang WHERE MaMonAn = '"+maMonAN+"'");
            if(dt.Rows.Count != 0)
            {
                return true; // Tồn tại
            }
            else{
                return false; // Không tồn tại
            }
        }




        private void btn_Them_Click(object sender, EventArgs e)
        {
            string maMonAn = txt_Ma.Text.Trim();
            string tenMonAn = txt_Ten.Text.Trim();
            decimal giaMonAn;
            bool isGiaValid = decimal.TryParse(txt_Gia.Text.Trim(), out giaMonAn);
            string maDanhMuc = comboBox_DM.SelectedValue.ToString();  
            string trangThai = comboBox_TT.SelectedItem.ToString();



            if (string.IsNullOrEmpty(maMonAn) || string.IsNullOrEmpty(tenMonAn) || !isGiaValid || string.IsNullOrEmpty(maDanhMuc))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin và giá hợp lệ!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trùng mã món ăn
            if (!KTTrungMaMonAn(maMonAn))
            {
                MessageBox.Show("Mã món ăn đã tồn tại. Vui lòng nhập mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sqlInsert = "INSERT INTO MonAn (MaMonAn, TenMonAn, Gia, TrangThai, MaDanhMuc, SoLuong) VALUES (@MaMonAn, @TenMonAn, @Gia, @TrangThai, @MaDanhMuc, @SoLuong)";

            SqlParameter[] parameters = new SqlParameter[6];
            parameters[0] = new SqlParameter("@MaMonAn", maMonAn);
            parameters[1] = new SqlParameter("@TenMonAn", tenMonAn);
            parameters[2] = new SqlParameter("@Gia", giaMonAn);
            parameters[3] = new SqlParameter("@TrangThai", trangThai);
            parameters[4] = new SqlParameter("@MaDanhMuc", maDanhMuc);
            parameters[5] = new SqlParameter("@SoLuong", "0");


            // Gọi phương thức executeNonQuery để thực thi câu lệnh SQL
            DataConnect data = new DataConnect();
            bool isSuccess = data.executeNonQueryWithParameters(sqlInsert, parameters);

         
            if (isSuccess)
            {
                MessageBox.Show("Thêm món ăn thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Cập nhật danh sách món ăn trong DataGridView
                HT_MonAn();

                ClearFormData();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi thêm món ăn. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
          
            string maMonAn = txt_Ma.Text.Trim();
            string tenMonAn = txt_Ten.Text.Trim();
            decimal giaMonAn;
            bool isGiaValid = decimal.TryParse(txt_Gia.Text.Trim(), out giaMonAn);
            string maDanhMuc = comboBox_DM.SelectedValue.ToString();  
            string trangThai = comboBox_TT.SelectedItem.ToString() ?? "Còn hàng";

            // Kiểm tra dữ liệu đầu vào hợp lệ
            if (string.IsNullOrEmpty(maMonAn) || string.IsNullOrEmpty(tenMonAn) || !isGiaValid || string.IsNullOrEmpty(maDanhMuc))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin và giá hợp lệ!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (KTTrungMaMonAn(maMonAn))
            {
                MessageBox.Show("Mã món ăn không tồn tại. Vui lòng kiểm tra lại mã.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (KT_maMAtrongDH(maMonAn) == false && KT_maMAtrongCB(maMonAn) == false)
            {
                // Câu truy vấn để cập nhật món ăn trong cơ sở dữ liệu
                string sqlUpdate = "UPDATE MonAn SET TenMonAn = @TenMonAn, Gia = @Gia, TrangThai = @TrangThai, MaDanhMuc = @MaDanhMuc WHERE MaMonAn = @MaMonAn";
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@MaMonAn", maMonAn);
                parameters[1] = new SqlParameter("@TenMonAn", tenMonAn);
                parameters[2] = new SqlParameter("@Gia", giaMonAn);
                parameters[3] = new SqlParameter("@TrangThai", trangThai);
                parameters[4] = new SqlParameter("@MaDanhMuc", maDanhMuc);

                // Gọi phương thức executeNonQuery để thực thi câu lệnh SQL
                DataConnect data = new DataConnect();
                bool isSuccess = data.executeNonQueryWithParameters(sqlUpdate, parameters);


                if (isSuccess)
                {
                    MessageBox.Show("Cập nhật món ăn thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    HT_MonAn();
                    ClearFormData();
                }
                else
                {
                    MessageBox.Show("Có lỗi xảy ra khi cập nhật món ăn. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Món ăn đã tồn tại trong hóa đơn hoặc tồn tại trong chế biến, không thể cập nhật !!!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }  
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            // Lấy mã món ăn từ textbox txt_Ma
            string maMonAn = txt_Ma.Text.Trim();

            // Kiểm tra nếu mã món ăn không có giá trị (nghĩa là không chọn món nào)
            if (string.IsNullOrEmpty(maMonAn))
            {
                MessageBox.Show("Vui lòng chọn món ăn để xóa.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra nếu mã món ăn tồn tại trong cơ sở dữ liệu
            if (KTTrungMaMonAn(maMonAn))
            {
                MessageBox.Show("Mã món ăn không tồn tại. Vui lòng kiểm tra lại mã.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Hỏi người dùng xác nhận trước khi xóa
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa món ăn này?", "Xác Nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {

                if (KT_maMAtrongDH(maMonAn) == false && KT_maMAtrongCB(maMonAn) == false)
                {
                    // Câu truy vấn để xóa món ăn trong cơ sở dữ liệu
                    string sqlDelete = "DELETE FROM MonAn WHERE MaMonAn = @MaMonAn";

                    // Khởi tạo tham số
                    SqlParameter[] parameters = new SqlParameter[1];
                    parameters[0] = new SqlParameter("@MaMonAn", maMonAn);

                    // Gọi phương thức executeNonQuery để thực thi câu lệnh SQL
                    DataConnect data = new DataConnect();
                    bool isSuccess = data.executeNonQueryWithParameters(sqlDelete, parameters);


                    if (isSuccess)
                    {
                        MessageBox.Show("Xóa món ăn thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HT_MonAn();
                        ClearFormData();
                    }
                    else
                    {
                        MessageBox.Show("Có lỗi xảy ra khi xóa món ăn. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Món ăn đã tồn tại trong hóa đơn hoặc tồn tại trong chế biến, không thể xóa !!!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }            
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClearFormData();
        }

        public void ClearFormData()
        {

            txt_Ma.Text = MaMonAnTuDong();
            txt_Ten.Clear();
            txt_Gia.Clear();
            comboBox_DM.SelectedIndex = -1;
            comboBox_TT.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                CheBienMonAn cbma = new CheBienMonAn();
                mainForm.LoadControl(cbma);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                CheBienMonAnControl cbma = new CheBienMonAnControl();
                mainForm.LoadControl(cbma);
            }
        }

    }
}
