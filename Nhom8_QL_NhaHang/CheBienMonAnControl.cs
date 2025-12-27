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
    public partial class CheBienMonAnControl : UserControl
    {
        DataConnect db = new DataConnect();
        public CheBienMonAnControl()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                MonAnControl ma = new MonAnControl();
                mainForm.LoadControl(ma);
            }
        }
        public void HT_MonAn()
        {
            DataTable dt = db.getDataTable("SELECT MaMonAn, TenMonAn FROM MonAn");
            comboBox2.DataSource = dt;
            comboBox2.DisplayMember = "TenMonAn";
            comboBox2.ValueMember = "MaMonAn";
        }

        public void HT_ds_CheBienMonAn()
        {
            DataTable dt = db.getDataTable("SELECT MaCheBien,NgayNau,TenMonAn,cbma.MaMonAn,cbma.SoLuong FROM CheBienMonAn cbma JOIN MonAn ma ON ma.MaMonAn = cbma.MaMonAn");
            dataGridView.DataSource = dt;
            dataGridView.Columns["MaMonAn"].Visible = false;
        }

        private void CheBienMonAnControl_Load(object sender, EventArgs e)
        {
            HT_MonAn();
            HT_ds_CheBienMonAn();
            TaoMaTuDong();
        }

        public void TaoMaTuDong()
        {
            string maTuDong = "CB";
            DataTable dt = db.getDataTable("SELECT TOP 1 MaCheBien FROM CheBienMonAn ORDER BY MaCheBien DESC");
            if (dt.Rows.Count == 0)
            {
                textBox1.Text = "CB001";
            }
            else
            {
                int stt = int.Parse(dt.Rows[0][0].ToString().Substring(2)) + 1;
                if (stt.ToString().Length == 1)
                {
                    textBox1.Text = maTuDong + "00" + stt.ToString();
                }
                else if (stt.ToString().Length == 2)
                {
                    textBox1.Text = maTuDong + "0" + stt.ToString();
                }
                else
                {
                    textBox1.Text = maTuDong + stt.ToString();
                }
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string search = txt_TimKiem.Text;
            if (search == "")
            {
                MessageBox.Show("Nhập thông tin để tìm kiếm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DataTable dt = db.getDataTable("SELECT MaCheBien,NgayNau,TenMonAn,cbma.MaMonAn,cbma.SoLuong FROM CheBienMonAn cbma JOIN MonAn ma ON ma.MaMonAn = cbma.MaMonAn WHERE ma.TenMonAn LIKE N'%" + search + "%'");
                if(dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dataGridView.DataSource = dt;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }
        private void LamMoiForm()
        {
            TaoMaTuDong();
            comboBox2.SelectedIndex = 0;
            numericUpDown1.Value = 1;
        }

        private void btn_Xem_Click(object sender, EventArgs e)
        {
            HT_ds_CheBienMonAn();
        }


        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string maCB = textBox1.Text;
            string maMA = comboBox2.SelectedValue.ToString();
            string soluong = numericUpDown1.Value.ToString();
            string ngayHT = DateTime.Now.ToString();
            int kq = db.getNonQuery("UPDATE CheBienMonAn SET NgayNau = '"+ngayHT+"', MaMonAn = '"+maMA+"', SoLuong = '"+soluong+"' WHERE MaCheBien = '"+maCB+"'");
            if (kq != 0)
            {
                MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HT_ds_CheBienMonAn();
                TaoMaTuDong();
            }
            else
            {
                MessageBox.Show("Sửa thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView.Rows[e.RowIndex];
                textBox1.Text = row.Cells["MaCheBien"].Value.ToString();
                comboBox2.SelectedValue = row.Cells["MaMonAn"].Value.ToString();
                numericUpDown1.Value = decimal.Parse(row.Cells["SoLuong"].Value.ToString());
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string maCB = textBox1.Text;
            string maMA = comboBox2.SelectedValue.ToString();
            string soluong = numericUpDown1.Value.ToString();
            string ngayHT = DateTime.Now.ToString();
            int kq = db.getNonQuery("INSERT INTO CheBienMonAn (MaCheBien, NgayNau, MaMonAn, SoLuong) VALUES ('" + maCB + "','" + ngayHT + "','" + maMA + "'," + soluong + ")");
            if(kq != 0)
            {
                MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HT_ds_CheBienMonAn();
                TaoMaTuDong();
            }
            else
            {
                MessageBox.Show("Thêm thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string maCB = textBox1.Text;
            int kq = db.getNonQuery("DELETE FROM CheBienMonAn WHERE MaCheBien = '"+maCB+"'");
            if (kq != 0)
            {
                MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HT_ds_CheBienMonAn();
                TaoMaTuDong();
            }
            else
            {
                MessageBox.Show("Xóa thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
