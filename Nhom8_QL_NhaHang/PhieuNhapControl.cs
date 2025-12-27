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
    public partial class PhieuNhapControl : UserControl
    {
        DataConnect db = new DataConnect();
        public PhieuNhapControl()
        {
            InitializeComponent();
        }

        private void PhieuNhapControl_Load(object sender, EventArgs e)
        {
            string query = "SELECT * FROM NhapNguyenLieu";
            DataTable dt = db.getDataTable(query);
            dataGridView_NNL.DataSource = dt;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                NhapNguyenLieuControl nhapNguyenLieuControl = new NhapNguyenLieuControl();
                mainForm.LoadControl(nhapNguyenLieuControl);
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string txtName = txt_TimKiem.Text;
            string query = "SELECT * FROM NhapNguyenLieu WHERE MaNhapHang like '%" + txtName + "%'";
            DataTable dt = db.getDataTable(query);
            dataGridView_NNL.DataSource = dt;
        }
    }
}
