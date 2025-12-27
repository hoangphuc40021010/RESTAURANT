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
    public partial class DanhMucControl : UserControl
    {
        DataConnect data = new DataConnect();
        public DanhMucControl()
        {
            InitializeComponent();
        }

        public void HT_DSDanhMuc()
        {
            DataTable dt = data.getDataTable("SELECT * From DanhMucMonAn");
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy danh mục nào.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dataGridView_DM.DataSource = dt;
            }
        }


        private void DanhMucControl_Load(object sender, EventArgs e)
        {
            txt_MaDM.Text = MaDanhMucTuDong();
            HT_DSDanhMuc();

        }

        private void dataGridView_DM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_DM.Rows[e.RowIndex];
                txt_MaDM.Text = row.Cells["MaDanhMuc"].Value.ToString();
                txt_TenDM.Text = row.Cells["TenDanhMuc"].Value.ToString();
            }
        }

        

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string searchKeyword = txt_TimKiem.Text.Trim();
            DataTable dt = data.getDataTable("SELECT * From DanhMucMonAn WHERE TenDanhMuc LIKE N'%" + searchKeyword + "%'");
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Tên danh mục không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                dataGridView_DM.DataSource = dt;
            }
        }

        private void btn_Xem_Click(object sender, EventArgs e)
        {
            HT_DSDanhMuc();
        }

        public bool KTTrung_MaDM(string maDM)
        {
            DataConnect data = new DataConnect();
            string sql = "select count(*) from DanhMucMonAn where MaDanhMuc = '" + maDM + "'";
            int kt = data.getScalar(sql);
            if (kt == 0)
                return true;
            return false;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string maDM = txt_MaDM.Text.Trim();
            string tenDM = txt_TenDM.Text.Trim();

            if (string.IsNullOrEmpty(maDM) || string.IsNullOrEmpty(tenDM))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin !", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KTTrung_MaDM(maDM))
            {
                MessageBox.Show("Danh mục đã tồn tại. Vui lòng nhập mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sqlInsert = "INSERT INTO DanhMucMonAn (MaDanhMuc, TenDanhMuc) VALUES (@MaDanhMuc, @TenDanhMuc)";
            SqlParameter[] parameters = new SqlParameter[2];
            parameters[0] = new SqlParameter("@MaDanhMuc", maDM);
            parameters[1] = new SqlParameter("@TenDanhMuc", tenDM);



            DataConnect data = new DataConnect();
            bool isSuccess = data.executeNonQueryWithParameters(sqlInsert, parameters);
            if (isSuccess)
            {
                MessageBox.Show("Thêm danh mục thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Cập nhật danh bàn ăn trong DataGridView
                HT_DSDanhMuc();
                ClearFormData();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi thêm danh mục. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kiểm tra xem danh mục có món ăn nào trong hóa đơn không
        public bool KT_DanhMucTrongHD(string maDanhMuc)
        {
            DataTable dt = data.getDataTable("SELECT * FROM ChiTietDonHang CTDH " +
                                             "JOIN MonAn MA ON CTDH.MaMonAn = MA.MaMonAn " +
                                             "WHERE MA.MaDanhMuc = '" + maDanhMuc + "'");
            if (dt.Rows.Count != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string maDM = txt_MaDM.Text;
            string tenDM = txt_TenDM.Text.Trim();
            if (string.IsNullOrEmpty(maDM) || string.IsNullOrEmpty(tenDM))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (KT_DanhMucTrongHD(maDM) == false) // điều kiện kiểm tra để thực hiện
            {
                string sqlUpdate = "UPDATE DanhMucMonAn SET TenDanhMuc = N'" + tenDM + "' WHERE MaDanhMuc = '" + maDM + "'";
                int kq = data.getNonQuery(sqlUpdate);
                if (kq != 0)
                {
                    HT_DSDanhMuc();
                    MessageBox.Show("Cập nhật danh mục thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFormData();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Danh mục này có món ăn nằm trong hóa đơn, không thể sửa !!!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string maDM = txt_MaDM.Text.Trim();
            if (string.IsNullOrEmpty(maDM))
            {
                MessageBox.Show("Vui lòng chọn danh mục để xóa.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (KTTrung_MaDM(maDM))
            {
                MessageBox.Show("Mã danh mục không tồn tại. Vui lòng kiểm tra lại mã.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa danh mục này?", "Xác Nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (KT_DanhMucTrongHD(maDM) == false) // điều kiện kiểm tra để thực hiện
                {
                    string sqlDelete = "DELETE FROM DanhMucMonAn WHERE MaDanhMuc = @MaDanhMuc";
                    SqlParameter[] parameters = new SqlParameter[1];
                    parameters[0] = new SqlParameter("@MaDanhMuc", maDM);
                    bool isSuccess = data.executeNonQueryWithParameters(sqlDelete, parameters);
                    if (isSuccess)
                    {
                        MessageBox.Show("Xóa danh mục thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HT_DSDanhMuc();
                        ClearFormData();
                    }
                    else
                    {
                        MessageBox.Show("Có lỗi xảy ra khi xóa danh mục. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Danh mục này có món ăn nằm trong hóa đơn, không thể xóa !!!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void ClearFormData()
        {
            txt_MaDM.Text = MaDanhMucTuDong();
            txt_TenDM.Clear();
        }

        private string MaDanhMucTuDong()
        {
            DataTable dt = data.getDataTable("SELECT TOP 1 MaDanhMuc FROM DanhMucMonAn ORDER BY MaDanhMuc DESC");
            string maDanhMuc = "DM";
            if (dt.Rows.Count > 0)
            {
                int stt = int.Parse(dt.Rows[0][0].ToString().Substring(2)) + 1;
                maDanhMuc += stt.ToString("D3"); // Đảm bảo mã danh mục có định dạng DMxxx với x là số thứ tự
            }
            else
            {
                maDanhMuc += "001";
            }
            return maDanhMuc;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClearFormData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                HienThiTreeView HT = new HienThiTreeView();
                mainForm.LoadControl(HT);
            }
        }
   
    }
}
