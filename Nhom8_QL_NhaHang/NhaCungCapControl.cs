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
    public partial class NhaCungCapControl : UserControl
    {
        DataConnect db = new DataConnect();
        public NhaCungCapControl()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string mancc = "NCC";
            string sqlsel = "select top 1 MaNhaCungCap from NhaCungCap order by MaNhaCungCap desc";
            DataTable dt = db.getDataTable(sqlsel);
            if (dt.Rows.Count == 0)
            {
                mancc = mancc + "001";
            }
            else
            {
                string kitucuoi = (dt.Rows[0][0].ToString()).Substring(3);
                int sott = int.Parse(kitucuoi) + 1;
                if (sott.ToString().Length == 1)
                {
                    mancc = mancc + "00" + sott;
                }
                else
                {
                    if (sott.ToString().Length == 2)
                    {
                        mancc = mancc + "0" + sott;
                    }
                    else
                    {
                        mancc = mancc + sott;
                    }
                }
            }
            txt_Ma.Text = mancc;
        }
        private void HT_NCC()
        {
            string query = "SELECT * FROM NhaCungCap";
            DataTable dt = db.getDataTable(query);
            dataGridView_NCC.DataSource = dt;
        }

        private void NhaCungCapControl_Load(object sender, EventArgs e)
        {
            HT_NCC();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string ten = txt_Ten.Text;
            string sdt = textBox1.Text;
            string diachi = textBox2.Text;

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(diachi))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }


            string query = "INSERT INTO NhaCungCap VALUES ('" + ma + "', N'" + ten + "', '" + sdt + "', '" + diachi + "')";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Thêm nhà cung cấp thành công");
                HT_NCC();
            }
            else
            {
                MessageBox.Show("Có lỗi khi thêm nhà cung cấp. Vui lòng thử lại.");
            }
        }

        private void dataGridView_NCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string ma = dataGridView_NCC.Rows[e.RowIndex].Cells["MaNhaCungCap"].Value.ToString();
                string tennnc = dataGridView_NCC.Rows[e.RowIndex].Cells["TenNhaCungCap"].Value.ToString();
                string sdt = dataGridView_NCC.Rows[e.RowIndex].Cells["SoDienThoai"].Value.ToString();
                string diachi = dataGridView_NCC.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();

                txt_Ma.Text = ma;
                txt_Ten.Text = tennnc;
                textBox1.Text = sdt;
                textBox2.Text = diachi;
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string ten = txt_Ten.Text;
            string sdt = textBox1.Text;
            string diachi = textBox2.Text;


            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(diachi))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }


            string query = "UPDATE NhaCungCap SET TenNhaCungCap = N'" + ten + "', SoDienThoai = '" + sdt + "', DiaChi = '" + diachi + "' Where MaNhaCungCap = '" + ma + "'";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Sửa nhà cung cấp thành công");
                HT_NCC();
            }
            else
            {
                MessageBox.Show("Có lỗi khi sửa nhà cung cấp. Vui lòng thử lại.");
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;

            string query = "DELETE NhaCungCap WHERE MaNhaCungCap = '" + ma + "'";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Xóa nhà cung cấp thành công");
                HT_NCC();
            }
            else
            {
                MessageBox.Show("Xóa nhà cung cấp không thành công");
                HT_NCC();
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string txtName = txt_TimKiem.Text;
            string query = "SELECT * FROM NhaCungCap WHERE TenNhaCungCap like N'%" + txtName + "%'";
            DataTable dt = db.getDataTable(query);
            dataGridView_NCC.DataSource = dt;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txt_TimKiem.Clear();
            txt_Ma.Clear();
            txt_Ten.Clear();
            textBox1.Clear();
            textBox2.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                NguyenLieuControl nguyenlieuControl = new NguyenLieuControl();
                mainForm.LoadControl(nguyenlieuControl);
            }
        }











    }
}
