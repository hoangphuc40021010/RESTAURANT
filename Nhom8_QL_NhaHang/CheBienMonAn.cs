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
    public partial class CheBienMonAn : UserControl
    {
        DataConnect db = new DataConnect();
        bool flag = false;
        public CheBienMonAn()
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

        public void HT_NguyenLieu()
        {
            DataTable dt = db.getDataTable("SELECT MaNguyenLieu, TenNguyenLieu FROM NguyenLieu");
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "TenNguyenLieu";
            comboBox1.ValueMember = "MaNguyenLieu";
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
            DataTable dt = db.getDataTable("SELECT ctna.MaCongThuc,ma.MaMonAn,ma.TenMonAn,nl.MaNguyenLieu,nl.TenNguyenLieu,ctna.SoLuongCanDung FROM CongThucNauAn ctna JOIN MonAn ma ON ma.MaMonAn = ctna.MaMonAn JOIN NguyenLieu nl ON nl.MaNguyenLieu = ctna.MaNguyenLieu");
            dataGridView.DataSource = dt;
            dataGridView.Columns["MaMonAn"].Visible = false;
            dataGridView.Columns["MaNguyenLieu"].Visible = false;
        }

        private void CheBienMonAn_Load(object sender, EventArgs e)
        {
            HT_NguyenLieu();
            HT_MonAn();
            HT_ds_CheBienMonAn();
            TaoMaTuDong();
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            flag = true;
        }

        //
        public void TaoMaTuDong()
        {
            string maTuDong = "CT";
            DataTable dt = db.getDataTable("SELECT TOP 1 MaCongThuc FROM CongThucNauAn ORDER BY MaCongThuc DESC");
            if(dt.Rows.Count == 0)
            {
                textBox1.Text = "CT001";
            }
            else{
                int stt = int.Parse(dt.Rows[0][0].ToString().Substring(2)) + 1;
                if (stt.ToString().Length == 1)
                {
                    textBox1.Text = maTuDong + "00" + stt.ToString();
                }
                else if (stt.ToString().Length == 2)
                {
                    textBox1.Text = maTuDong +"0"+ stt.ToString();
                }
                else
                {
                    textBox1.Text = maTuDong + stt.ToString();
                }
            }
        }

        //
        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string search = txt_TimKiem.Text;
            if(search == "")
            {
                MessageBox.Show("Nhập thông tin để tìm kiếm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DataTable dt = db.getDataTable("SELECT ctna.MaCongThuc,ma.MaMonAn,ma.TenMonAn,nl.MaNguyenLieu,nl.TenNguyenLieu,ctna.SoLuongCanDung FROM CongThucNauAn ctna JOIN MonAn ma ON ma.MaMonAn = ctna.MaMonAn JOIN NguyenLieu nl ON nl.MaNguyenLieu = ctna.MaNguyenLieu WHERE ma.TenMonAn LIKE N'%" + search + "%'");
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dataGridView.DataSource = dt;
                }
            }

        }

        //
        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {            
                DataGridViewRow row = dataGridView.Rows[e.RowIndex];
                textBox1.Text = row.Cells["MaCongThuc"].Value.ToString();
                comboBox1.SelectedValue = row.Cells["MaNguyenLieu"].Value.ToString();
                comboBox2.SelectedValue = row.Cells["MaMonAn"].Value.ToString();
                numericUpDown1.Value = decimal.Parse(row.Cells["SoLuongCanDung"].Value.ToString());
            }
        }

        private void LamMoiForm()
        {
            TaoMaTuDong();
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            numericUpDown1.Value = 1;
        }

        //
        private void button2_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(flag)
            {
                string maNL = comboBox1.SelectedValue.ToString();
                DataTable dt = db.getDataTable("SELECT SoLuongTonKho FROM NguyenLieu WHERE MaNguyenLieu = '"+maNL+"'");
                if(dt.Rows.Count == 0)
                {
                    MessageBox.Show("Nhập thông tin để tìm kiếm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    numericUpDown1.Maximum = decimal.Parse(dt.Rows[0][0].ToString());
                }
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string MaCT = textBox1.Text;
            string MaNL = comboBox1.SelectedValue.ToString();
            string MaMA = comboBox2.SelectedValue.ToString();
            string SL_NguyenLieu = numericUpDown1.Value.ToString();

            if (MaCT != "" && MaNL != "" && MaMA != "" && SL_NguyenLieu != "")
            {
                int kq = db.getNonQuery("INSERT INTO CongThucNauAn(MaCongThuc,MaNguyenLieu,MaMonAn,SoLuongCanDung) VALUES ('" + MaCT + "','" + MaNL + "','" + MaMA + "'," + SL_NguyenLieu + ");");
                if(kq != 0)
                {
                    MessageBox.Show("Thêm chế biến thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HT_ds_CheBienMonAn();
                    TaoMaTuDong();
                }
                else
                {
                    MessageBox.Show("Thêm chế biến thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Nhập đầy đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_Xem_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        public bool KT_CongThuc()
        {
            string maCT = textBox1.Text;
            DataTable dt = db.getDataTable("SELECT * FROM CongThucNauAn ctna JOIN MonAn ma ON ctna.MaMonAn = ma.MaMonAn JOIN CheBienMonAn cbma ON cbma.MaMonAn = ma.MaMonAn  WHERE cbma.MaMonAn = '" + maCT + "'");
            if(dt.Rows.Count == 0)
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
            if(KT_CongThuc())
            {
                string maCT = textBox1.Text;
                string maNL = comboBox1.SelectedValue.ToString();
                string maMA = comboBox2.SelectedValue.ToString();
                string SoLuong = numericUpDown1.Value.ToString();
                MessageBox.Show(maCT + maNL + maMA + SoLuong, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int kq = db.getNonQuery("UPDATE CongThucNauAn SET MaMonAn = '" + maMA + "',MaNguyenLieu = '" + maNL + "', SoLuongCanDung = " + SoLuong + " WHERE MaCongThuc = '" + maCT + "'");
                if(kq != 0)
                {              
                    MessageBox.Show("Cập nhật thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HT_ds_CheBienMonAn();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (KT_CongThuc())
            {
                string maCT = textBox1.Text;
                int kq = db.getNonQuery("DELETE FROM CongThucNauAn WHERE MaCongThuc = '" + maCT + "'");
                if (kq != 0)
                {
                    MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HT_ds_CheBienMonAn();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btn_Xem_Click_1(object sender, EventArgs e)
        {
            HT_ds_CheBienMonAn();
        }

        
    }
}
