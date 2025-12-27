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
    public partial class NhapNguyenLieuControl : UserControl
    {
        public NhapNguyenLieuControl()
        {
            InitializeComponent();
        }
        DataConnect db = new DataConnect();
        bool isLoad = false;
        public void HT_NguyenLieu()
        {
            string query = "SELECT * FROM NguyenLieu";
            DataTable dt = db.getDataTable(query);
            comboBox2.DataSource = dt;
            comboBox2.ValueMember = "MaNguyenLieu";
            comboBox2.DisplayMember = "TenNguyenLieu";
        }

        public void HT_NhaCungCap()
        {
            string query = "SELECT * FROM NhaCungCap";
            DataTable dt = db.getDataTable(query);
            comboBox1.DataSource = dt;
            comboBox1.ValueMember = "MaNhaCungCap";
            comboBox1.DisplayMember = "TenNhaCungCap";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                PhieuNhapControl phieuNhapControler = new PhieuNhapControl();
                mainForm.LoadControl(phieuNhapControler);
            }
        }

        public int checkExist(string tennl, string tenncc)
        {

            string tennl1 = tennl;
            string tencc1 = tenncc;
            DataTable dt = (DataTable)dataGridView1.DataSource;
            foreach (DataRow dr in dt.Rows)
            {
                if (dr["Nguyên liệu"].ToString() == tennl1 && dr["Nhà cung cấp"].ToString() == tencc1)
                {
                    return 1;
                }
            }
            return 0;
        }

        private void NhapNguyenLieuControl_Load(object sender, EventArgs e)
        {
            HT_NguyenLieu();
            HT_NhaCungCap();
            isLoad = true;

            DataTable dt = new DataTable();
            dt.Columns.Add("Nguyên liệu");
            dt.Columns.Add("Nhà cung cấp");
            dt.Columns.Add("Giá nhập");
            dt.Columns.Add("Số lượng");

            dataGridView1.DataSource = dt;
        }
        private string LayMaCungUng(string tennl, string ncc)
        {
            string query = "SELECT CungUng.MaCungUng FROM NguyenLieu, CungUng  ,NhaCungCap Where CungUng.MaNguyenLieu = NguyenLieu.MaNguyenLieu AND CungUng.MaNhaCungCap = NhaCungCap.MaNhaCungCap AND NguyenLieu.TenNguyenLieu = N'" + tennl + "' AND NhaCungCap.TenNhaCungCap = N'" + ncc + "'";
            DataTable dt = db.getDataTable(query);
            if (dt.Rows.Count > 0)
            {
                string macu = dt.Rows[0]["MaCungUng"].ToString();
                return macu;
            }
            else
            {
                return null;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoad)
            {
                comboBox1.DataSource = null;
                string ma = "";
                if (comboBox2.SelectedValue != null)
                {
                    ma = comboBox2.SelectedValue.ToString();
                }
                string query = "SELECT * FROM NguyenLieu, CungUng  ,NhaCungCap Where CungUng.MaNguyenLieu = NguyenLieu.MaNguyenLieu AND CungUng.MaNhaCungCap = NhaCungCap.MaNhaCungCap AND CungUng.MaNguyenLieu = '" + ma + "'";

                DataTable dt = db.getDataTable(query);
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "TenNhaCungCap";
                comboBox1.ValueMember = "MaNhaCungCap";

                string mnnc = "";
                if (comboBox1.SelectedValue != null)
                {
                    mnnc = comboBox1.SelectedValue.ToString();
                }


                string query1 = "SELECT GiaNhap FROM CungUng WHERE MaNguyenLieu = '" + ma + "' AND MaNhaCungCap = '" + mnnc + "'";
                DataTable dt2 = db.getDataTable(query1);
                if (dt2.Rows.Count > 0)
                {
                    textBox1.Text = dt2.Rows[0]["GiaNhap"].ToString();
                }

            }         
        }

        public double tinhTongTien()
        {
            double tong = 0;
            DataTable dt = (DataTable)dataGridView1.DataSource;
            foreach (DataRow dr in dt.Rows)
            {

                double giaNhap = double.Parse(dr["Giá nhập"].ToString());
                int soLuong = int.Parse(dr["Số lượng"].ToString());


                tong += giaNhap * soLuong;
            }
            return tong;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string maNhaCungCap = comboBox1.SelectedValue != null ? comboBox1.SelectedValue.ToString() : string.Empty;
            string maNguyenLieu = comboBox2.SelectedValue != null ? comboBox2.SelectedValue.ToString() : string.Empty;
            string giaNhapText = textBox1.Text;
            string soLuongText = textBox4.Text;

            double giaNhap;
            int soLuong;


            if (double.TryParse(giaNhapText, out giaNhap) && int.TryParse(soLuongText, out soLuong))
            {

                DataTable dt = (DataTable)dataGridView1.DataSource;
                int checkExist1 = checkExist(comboBox2.Text, comboBox1.Text);
                if (checkExist1 == 1)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (dr["Nguyên liệu"].ToString() == comboBox2.Text && dr["Nhà cung cấp"].ToString() == comboBox1.Text)
                        {
                            // Cộng thêm số lượng mới vào số lượng hiện tại
                            dr["Số lượng"] = int.Parse(dr["Số lượng"].ToString()) + soLuong;
                            break; // Thoát vòng lặp sau khi tìm thấy và cập nhật
                        }
                    }
                }
                else
                {
                    DataRow dr = dt.NewRow();
                    dr["Nguyên liệu"] = comboBox2.Text;
                    dr["Nhà cung cấp"] = comboBox1.Text;
                    dr["Giá nhập"] = giaNhap.ToString("N2");
                    dr["Số lượng"] = soLuong;
                    dt.Rows.Add(dr);
                }


                textBox7.Text = tinhTongTien().ToString("N2");
            }
            else
            {

                MessageBox.Show("Vui lòng nhập đúng giá trị vào các trường Giá nhập và Số lượng.");
            }
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2 || e.ColumnIndex == 3)
            {
                textBox7.Text = tinhTongTien().ToString("N2");
                int index = e.RowIndex;
                DataTable dt = (DataTable)dataGridView1.DataSource;

                dataGridView1.DataSource = dt;
            }
        }

        private void dataGridView1_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            textBox7.Text = tinhTongTien().ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox6.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string manl = "NH";
            string sqlsel = "select top 1 MaNhapHang from NhapNguyenLieu order by MaNhapHang desc";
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
            textBox5.Text = manl;
        }

        private void ResetDataGridView()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Nguyên liệu");
            dt.Columns.Add("Nhà cung cấp");
            dt.Columns.Add("Giá nhập");
            dt.Columns.Add("Số lượng");
            textBox1.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            dataGridView1.DataSource = dt;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string mapn = textBox5.Text;
            string ngaynhap = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string manv = MainForm.manv;
            string thanhtien = textBox7.Text;


            string sql_insert = "INSERT INTO NhapNguyenLieu VALUES ('" + mapn + "','" + manv + "','" + ngaynhap + "'," + double.Parse(thanhtien) + ")";
            int kq = db.getNonQuery(sql_insert);
            if (kq == 1)
            {
                DataTable dt = (DataTable)dataGridView1.DataSource;
                foreach (DataRow dr in dt.Rows)
                {
                    string nl = dr["Nguyên liệu"].ToString();
                    string ncc = dr["Nhà cung cấp"].ToString();


                    string macu = LayMaCungUng(nl, ncc);


                    int sl = 0;
                    string soLuongText = dr["Số lượng"].ToString();
                    if (int.TryParse(soLuongText, out sl))
                    {

                        string sql_insertCTPN = "INSERT INTO ChiTietNhapNguyenLieu VALUES ('" + mapn + "','" + macu + "'," + sl + ")";
                        int kq_CTPN = db.getNonQuery(sql_insertCTPN);
                        if (kq_CTPN == 1)
                        {
                            MessageBox.Show("Tạo phiếu nhập thành công");
                        }
                    }
                    else
                    {

                        MessageBox.Show("Số lượng không hợp lệ: " + soLuongText + " tại nguyên liệu: " + nl);
                    }
                }
                ResetDataGridView();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ResetDataGridView();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];


                dataGridView1.Rows.Remove(row);
                textBox7.Text = tinhTongTien().ToString();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.");
            }
        }

       


    }
}
