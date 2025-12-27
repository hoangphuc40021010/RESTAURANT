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
    public partial class CungUngControl : UserControl
    {
        DataConnect db = new DataConnect();
        public CungUngControl()
        {
            InitializeComponent();
        }
        private void HT_CungUng()
        {
            string query = "SELECT MaCungUng, NguyenLieu.TenNguyenLieu, NhaCungCap.TenNhaCungCap, GiaNhap FROM CungUng, NguyenLieu, NhaCungCap WHERE CungUng.MaNhaCungCap = NhaCungCap.MaNhaCungCap AND CungUng.MaNguyenLieu = NguyenLieu.MaNguyenLieu";
            DataTable dt = db.getDataTable(query);
            dataGridView_CungUng.DataSource = dt;
        }

        private void HT_NhaCungCap()
        {
            string query = "SELECT * FROM NhaCungCap";
            DataTable dt = db.getDataTable(query);
            comboBox1.DataSource = dt;
            comboBox1.ValueMember = "MaNhaCungCap";
            comboBox1.DisplayMember = "TenNhaCungCap";
        }

        private void HT_NguyenLieu()
        {
            string query = "SELECT * FROM NguyenLieu";
            DataTable dt = db.getDataTable(query);
            comboBox2.DataSource = dt;
            comboBox2.ValueMember = "MaNguyenLieu";
            comboBox2.DisplayMember = "TenNguyenLieu";
        }

        private void CungUngControl_Load(object sender, EventArgs e)
        {
            HT_CungUng();
            HT_NhaCungCap();
            HT_NguyenLieu();
        }

        private void btn_quaylai_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                NguyenLieuControl nguyenlieuControl = new NguyenLieuControl();
                mainForm.LoadControl(nguyenlieuControl);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string manl = "CU";
            string sqlsel = "select top 1 MaCungUng from CungUng order by MaCungUng desc";
            DataTable dt = db.getDataTable(sqlsel);
            if (dt.Rows.Count == 0)
            {
                manl = manl + "001";
            }
            else
            {
                string kitucuoi = (dt.Rows[0][0].ToString()).Substring(2);
                int sott = int.Parse(kitucuoi) + 1;
                if (sott.ToString().Length == 1)
                {
                    manl = manl + "00" + sott;
                }
                else
                {
                    if (sott.ToString().Length == 2)
                    {
                        manl = manl + "0" + sott;
                    }
                    else
                    {
                        manl = manl + sott;
                    }
                }
            }
            txt_Ma.Text = manl;
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string txtName = txt_TimKiem_NL.Text;
            string query = "SELECT MaCungUng, NguyenLieu.TenNguyenLieu, NhaCungCap.TenNhaCungCap, GiaNhap FROM CungUng, NguyenLieu, NhaCungCap WHERE CungUng.MaNhaCungCap = NhaCungCap.MaNhaCungCap AND CungUng.MaNguyenLieu = NguyenLieu.MaNguyenLieu AND NguyenLieu.TenNguyenLieu like N'%" + txtName + "%'";
            DataTable dt = db.getDataTable(query);
            dataGridView_CungUng.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string txtName = txt_TimKiem_NCC.Text;
            string query = "SELECT MaCungUng, NguyenLieu.TenNguyenLieu, NhaCungCap.TenNhaCungCap, GiaNhap FROM CungUng, NguyenLieu, NhaCungCap WHERE CungUng.MaNhaCungCap = NhaCungCap.MaNhaCungCap AND CungUng.MaNguyenLieu = NguyenLieu.MaNguyenLieu AND NhaCungCap.TenNhaCungCap like N'%" + txtName + "%'";
            DataTable dt = db.getDataTable(query);
            dataGridView_CungUng.DataSource = dt;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string manl = comboBox2.SelectedValue.ToString();
            string mancc = comboBox1.SelectedValue.ToString();
            string gia = textBox1.Text;

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(manl) || string.IsNullOrEmpty(mancc) || string.IsNullOrEmpty(gia))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            string query = "INSERT INTO CungUng VALUES ('" + ma + "', '" + manl + "', '" + mancc + "', " + gia + ")";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Thêm cung ứng thành công");
                HT_CungUng();
            }
            else
            {
                MessageBox.Show("Có lỗi khi thêm cung ứng. Vui lòng thử lại.");
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string manl = comboBox2.SelectedValue.ToString();
            string mancc = comboBox1.SelectedValue.ToString();
            string gia = textBox1.Text;

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(manl) || string.IsNullOrEmpty(mancc) || string.IsNullOrEmpty(gia))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            string query = "UPDATE CungUng SET MaNguyenLieu = '" + manl + "', MaNhaCungCap = '" + mancc + "', GiaNhap = " + double.Parse(gia) + "Where MaCungUng = '" + ma + "'";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Cập nhập cung ứng thành công");
                HT_CungUng();
            }
            else
            {
                MessageBox.Show("Có lỗi khi sửa cung ứng. Vui lòng thử lại.");
            }
        }

        private void dataGridView_CungUng_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string ma = dataGridView_CungUng.Rows[e.RowIndex].Cells["MaCungUng"].Value.ToString();
                string tennl = dataGridView_CungUng.Rows[e.RowIndex].Cells["TenNguyenLieu"].Value.ToString();
                string tenncc = dataGridView_CungUng.Rows[e.RowIndex].Cells["TenNhaCungCap"].Value.ToString();
                string gia = dataGridView_CungUng.Rows[e.RowIndex].Cells["GiaNhap"].Value.ToString();




                txt_Ma.Text = ma;
                SetComboBoxSelectedItem(comboBox2, tennl); // Chọn nguyên liệu theo tên hiển thị
                SetComboBoxSelectedItem(comboBox1, tenncc);
                textBox1.Text = gia;
            }
        }

        private void SetComboBoxSelectedItem(ComboBox comboBox, string value)
        {
            foreach (var item in comboBox.Items)
            {
                // Kiểm tra phần tử của ComboBox với DisplayMember
                if (comboBox.GetItemText(item).ToString() == value)
                {
                    comboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txt_TimKiem_NCC.Clear();
            txt_TimKiem_NL.Clear();
            txt_Ma.Clear();
            textBox1.Clear();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string query = "DELETE CungUng WHERE MaCungUng = '" + ma + "'";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Xóa cung ứng thành công");
                HT_CungUng();
            }
            else
            {
                MessageBox.Show("Xóa cung ứng không thành công");
                HT_CungUng();
            }
        }






    }
}
