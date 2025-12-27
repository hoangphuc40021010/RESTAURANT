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
    public partial class NguyenLieuControl : UserControl
    {
        DataConnect db = new DataConnect();
        public NguyenLieuControl()
        {
            InitializeComponent();
        }
        public void HT_NguyenLieu()
        {
            string query = "SELECT MaNguyenLieu, TenNguyenLieu, DonViTinh,SoLuongTonKho FROM NguyenLieu, DonViTinh WHERE NguyenLieu.MaDonViTinhId = DonViTinh.Id";
            DataTable dt = db.getDataTable(query);
            dataGridView_NguyenLieu.DataSource = dt;
        }

        public void HT_DonViTinh()
        {
            string query = "SELECT * FROM DonViTinh";
            DataTable dt = db.getDataTable(query);
            comboBox1.DataSource = dt;
            comboBox1.ValueMember = "Id";
            comboBox1.DisplayMember = "DonViTinh";
        }

        private void NguyenLieuControl_Load(object sender, EventArgs e)
        {
            HT_NguyenLieu();
            HT_DonViTinh();
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string txtName = txt_TimKiem.Text;
            string query = "SELECT * FROM NguyenLieu WHERE TenNguyenLieu like N'%" + txtName + "%'";
            DataTable dt = db.getDataTable(query);
            dataGridView_NguyenLieu.DataSource = dt;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string ten = txt_Ten.Text;
            string madvt = comboBox1.SelectedValue.ToString();
            string soLuong = textBox1.Text;

            string query = "INSERT INTO NguyenLieu Values ('" + ma + "', N'" + ten + "', '" + madvt + "', " + soLuong + ")";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Thêm nguyên liệu thành công");
            }
            HT_NguyenLieu();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string manl = "NL";
            string sqlsel = "select top 1 MaNguyenLieu from NguyenLieu order by MaNguyenLieu desc";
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

        private void dataGridView_NguyenLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string ma = dataGridView_NguyenLieu.Rows[e.RowIndex].Cells["MaNguyenLieu"].Value.ToString();
                string tennl = dataGridView_NguyenLieu.Rows[e.RowIndex].Cells["TenNguyenLieu"].Value.ToString();
                string soluong = dataGridView_NguyenLieu.Rows[e.RowIndex].Cells["SoLuongTonKho"].Value.ToString();
                string donvitinh = dataGridView_NguyenLieu.Rows[e.RowIndex].Cells["DonViTinh"].Value.ToString();

                txt_Ma.Text = ma;
                txt_Ten.Text = tennl;
                textBox1.Text = soluong;
                comboBox1.Text = donvitinh;
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string ten = txt_Ten.Text;
            string madvt = comboBox1.SelectedValue.ToString();
            string soLuong = textBox1.Text;

            string query = "UPDATE NguyenLieu SET TenNguyenLieu = N'" + ten + "', MaDonViTinhId= '" + madvt + "', SoLuongTonKho = " + soLuong + " WHERE MaNguyenLieu = '" + ma + "'";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Cập nhập nguyên liệu thành công");
                HT_NguyenLieu();
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string query = "DELETE NguyenLieu WHERE MaNguyenLieu = '" + ma + "'";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Xóa nguyên liệu thành công");
                HT_NguyenLieu();
            }
            else
            {
                MessageBox.Show("Xóa nguyên liệu không thành công");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txt_TimKiem.Clear();
            txt_Ma.Clear();
            txt_Ten.Clear();
            textBox1.Clear();
        }

        private void btn_Xem_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                NhaCungCapControl nhacungcapControl = new NhaCungCapControl();
                mainForm.LoadControl(nhacungcapControl);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                CungUngControl cu = new CungUngControl();
                mainForm.LoadControl(cu);
            }
        }

    }
}
