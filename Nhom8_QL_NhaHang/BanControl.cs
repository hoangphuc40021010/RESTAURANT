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
    public partial class BanControl : UserControl
    {
        DataConnect db = new DataConnect();
        public BanControl()
        {
            InitializeComponent();
        }

        public void HT_TrangThai()
        {
            DataTable dt = db.getDataTable("SELECT * FROM TrangThaiBanAn WHERE MaTrangThai = 'TT02' OR MaTrangThai = 'TT04'");
            comboBox_TTBan.DataSource = dt;
            comboBox_TTBan.ValueMember = "MaTrangThai";
            comboBox_TTBan.DisplayMember = "TenTrangThai";

            if(comboBox_TTBan.Items.Count > 0)
            {
                comboBox_TTBan.SelectedIndex = 0;
            }
        }

        public void HT_DSBan()
        {
            
            DataTable dt = db.getDataTable("SELECT BanAn.MaBan,BanAn.TenBan,BanAn.MaTrangThai,TrangThaiBanAn.TenTrangThai From TrangThaiBanAn, BanAn WHERE BanAn.MaTrangThai = TrangThaiBanAn.MaTrangThai");
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy bàn ăn nào.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dataGridView_Ban.DataSource = dt;
                dataGridView_Ban.Columns["MaTrangThai"].Visible = false;
            }
        }

        public bool KT_maBanTrongHD(string maBan)
        {
            DataTable dt = db.getDataTable("SELECT TOP 1 * FROM DonHang WHERE MaBan = '"+maBan+"'");
            if(dt.Rows.Count != 0)
            {
                return true; // Tồn tại
            }
            else{
                return false; // Không tồn tại
            }
        }

        private void BanControl_Load(object sender, EventArgs e)
        {
            txt_MaBan.Text = MaBanTuDong();
            HT_TrangThai();
            HT_DSBan();            
        }

        private void dataGridView_Ban_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >=0)
            {
                DataGridViewRow row = dataGridView_Ban.Rows[e.RowIndex];
                txt_MaBan.Text = row.Cells["MaBan"].Value.ToString();
                txt_TenBan.Text = row.Cells["TenBan"].Value.ToString();
                string trangThai = row.Cells["MaTrangThai"].Value.ToString();

                comboBox_TTBan.SelectedValue = trangThai;
            }
        }

        // nút tìm kiếm
        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string searchKeyword = txt_TimKiem.Text.Trim();
            DataTable dt = db.getDataTable("SELECT BanAn.MaBan,BanAn.TenBan,BanAn.MaTrangThai,TrangThaiBanAn.TenTrangThai From TrangThaiBanAn, BanAn WHERE BanAn.MaTrangThai = TrangThaiBanAn.MaTrangThai AND BanAn.TenBan LIKE '%"+searchKeyword+"%'");
            if(dt.Rows.Count == 0)
            {
                MessageBox.Show("Tên bàn không tồn  tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                dataGridView_Ban.DataSource = dt;
            }
        }


        public bool KTTMaBan(string maBan)
        {
            DataConnect data = new DataConnect();
            string sql = "select count(*) from BanAn where MaBan = '" + maBan + "'";
            int kt = data.getScalar(sql);
            if (kt == 0)
                return true;
            return false;

        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string maBan = txt_MaBan.Text.Trim();
            string tenBan = txt_TenBan.Text.Trim();
            string matrangThai = comboBox_TTBan.SelectedValue.ToString();
            if(string.IsNullOrEmpty(maBan) || string.IsNullOrEmpty(tenBan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin !", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if(!KTTMaBan(maBan))
            {
                MessageBox.Show("Mã bàn đã tồn tại. Vui lòng nhập mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sqlInsert = "INSERT INTO BanAn (MaBan, TenBan, MaTrangThai) VALUES (@MaBan, @TenBan, @TrangThai)";
            SqlParameter[] parameters = new SqlParameter[3];
            parameters[0] = new SqlParameter("@MaBan", maBan);
            parameters[1] = new SqlParameter("@TenBan", tenBan);
            parameters[2] = new SqlParameter("@TrangThai", matrangThai);


            DataConnect data = new DataConnect();
            bool isSuccess = data.executeNonQueryWithParameters(sqlInsert, parameters);
            if (isSuccess)
            {
                MessageBox.Show("Thêm bàn thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Cập nhật danh bàn ăn trong DataGridView
                HT_DSBan();

                ClearFormData();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi thêm bàn. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Xem_Click(object sender, EventArgs e)
        {
            HT_DSBan();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string maBan = txt_MaBan.Text;
            string tenBan = txt_TenBan.Text.Trim();
            string trangThai = comboBox_TTBan.SelectedValue.ToString();
            if (string.IsNullOrEmpty(tenBan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin !", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (KT_maBanTrongHD(maBan) == false) // điều kiện kiểm tra để thực hiện
            {
                string query = "UPDATE BanAn SET TenBan = N'" + tenBan + "', MaTrangThai = '" + trangThai + "' WHERE MaBan = '" + maBan + "'";
                int kq = db.getNonQuery(query);
                if (kq != 0)
                {
                    HT_DSBan();
                    MessageBox.Show("Cập nhật thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Mã bàn đã tồn tại trong hóa đơn, không thể sửa !!!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string maBan = txt_MaBan.Text.Trim();
            if (string.IsNullOrEmpty(maBan))
            {
                MessageBox.Show("Vui lòng chọn bàn để xóa.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (KTTMaBan(maBan))
            {
                MessageBox.Show("Mã bàn không tồn tại. Vui lòng kiểm tra lại mã.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa bàn này?", "Xác Nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if(result == DialogResult.Yes)
            {
                if (KT_maBanTrongHD(maBan) == false)// điều kiện kiểm tra để thực hiện
                {
                    string sqlDelete = "DELETE FROM BanAn WHERE MaBan = @MaBan";
                    SqlParameter[] parameters = new SqlParameter[1];
                    parameters[0] = new SqlParameter("@MaBan", maBan);
                    DataConnect data = new DataConnect();
                    bool isSuccess = data.executeNonQueryWithParameters(sqlDelete, parameters);
                    if(isSuccess)
                    {
                        MessageBox.Show("Xóa bàn thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HT_DSBan();
                        ClearFormData();
                    }
                    else
                    {
                        MessageBox.Show("Có lỗi xảy ra khi xóa bàn ăn. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else{
                    MessageBox.Show("Mã bàn đã tồn tại trong hóa đơn, không thể xóa !!!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // nút làm mới
        private void button1_Click(object sender, EventArgs e)
        {
            ClearFormData();
        }

        public void ClearFormData()
        {
            txt_MaBan.Text = MaBanTuDong();
            txt_TenBan.Clear();
            comboBox_TTBan.SelectedIndex = 0;
        }


        // mã tự động
        public string MaBanTuDong()
        {
            DataTable dt = db.getDataTable("SELECT TOP 1 MaBan FROM BanAn ORDER BY MaBan DESC");
            string maMonAn = "BA";
            int stt = int.Parse(dt.Rows[0][0].ToString().Substring(2)) + 1;
            if (stt.ToString().Length == 1)
            {
                maMonAn = maMonAn + "0" + stt.ToString();
            }
            else
            {
                maMonAn = maMonAn + stt.ToString();
            }
            return maMonAn;
        }

        private List<string> GetSelectedTrangThai()
        {
            List<string> selectedStatuses = new List<string>();

            foreach (CheckBox checkbox in groupBox1.Controls.OfType<CheckBox>())
            {
                if (checkbox.Checked)
                {
                    selectedStatuses.Add(checkbox.Text.ToString());
                }
            }

            return selectedStatuses;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<string> selectedStatuses = GetSelectedTrangThai();

            if (selectedStatuses.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một trạng thái để lọc!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string statusFilter = "";
            foreach (string status in selectedStatuses)
            {
                if (statusFilter.Length > 0)
                {
                    statusFilter += ",";
                }
                statusFilter += "N'" + status + "'";
            }

            string query = "SELECT BanAn.MaBan,BanAn.TenBan,BanAn.MaTrangThai,TrangThaiBanAn.TenTrangThai From TrangThaiBanAn, BanAn WHERE BanAn.MaTrangThai = TrangThaiBanAn.MaTrangThai AND TenTrangThai IN (" + statusFilter + ")";

            DataTable dt = db.getDataTable(query);
            dataGridView_Ban.DataSource = dt;
        }



    }
}
