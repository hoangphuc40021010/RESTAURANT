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
    public partial class VaiTroControl : UserControl
    {
        DataConnect db = new DataConnect();
        bool isLoad;
        public VaiTroControl()
        {
            InitializeComponent();
        }

        public void HT_Vaitro()
        {
            string query = "SELECT * FROM VaiTro";
            DataTable dt = db.getDataTable(query);
            listBox1.DataSource = dt;
            listBox1.DisplayMember = "TenVaiTro";
            listBox1.ValueMember = "MaVaiTro";
        }

        private void VaiTroControl1_Load(object sender, EventArgs e)
        {
            HT_Vaitro();
            isLoad = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string mancc = "VT";
            string sqlsel = "select top 1 MaVaiTro from VaiTro order by MaVaiTro desc";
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

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string ten = txt_Ten.Text;

            string query = "INSERT INTO VaiTro Values ('" + ma + "',N'" + ten + "')";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Thêm thành công");
                HT_Vaitro();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txt_Ma.Clear();
            txt_Ten.Clear();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string ten = txt_Ten.Text;
            string query = "UPDATE VaiTro SET TenVaiTro = N'" + ten + "' WHERE MaVaiTro = '" + ma + "'";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Sửa vai trò thành công");
                HT_Vaitro();
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoad)
            {
                txt_Ten.Text = listBox1.Text;
                txt_Ma.Text = listBox1.SelectedValue.ToString();
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string ma = txt_Ma.Text;
            string query = "DELETE VaiTro WHERE MaVaiTro = '" + ma + "'";
            int kq = db.getNonQuery(query);
            if (kq == 1)
            {
                MessageBox.Show("Xóa vai trò thành công");
                HT_Vaitro();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                NhanVienControl nhanVien = new NhanVienControl();
                mainForm.LoadControl(nhanVien);
            }
        }

    }
}
