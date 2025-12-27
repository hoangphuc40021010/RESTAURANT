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
    public partial class HienThiTreeView : UserControl
    {
        DataConnect db = new DataConnect();
        public HienThiTreeView()
        {
            InitializeComponent();
        }

        private void HienThiTreeView_Load(object sender, EventArgs e)
        {
            DataTable dt = db.getDataTable("SELECT dm.MaDanhMuc, dm.TenDanhMuc, ma.MaMonAn, ma.TenMonAn FROM DanhMucMonAn dm LEFT JOIN MonAn ma ON dm.MaDanhMuc = ma.MaDanhMuc ORDER BY dm.MaDanhMuc;");
            PopulateTreeView(dt);
        }

        private void PopulateTreeView(DataTable dt)
        {
            TreeView treeView = treeView1; // TreeView từ giao diện
            treeView.Nodes.Clear(); // Xóa dữ liệu cũ (nếu có)

            TreeNode currentCategoryNode = null;
            string lastCategoryId = null;

            foreach (DataRow row in dt.Rows)
            {
                string maDanhMuc = row["MaDanhMuc"].ToString();
                string tenDanhMuc = row["TenDanhMuc"].ToString();
                string maMonAn = row["MaMonAn"] != DBNull.Value ? row["MaMonAn"].ToString() : null;
                string tenMonAn = row["TenMonAn"] != DBNull.Value ? row["TenMonAn"].ToString() : null;

                // Nếu là danh mục mới, tạo node danh mục
                if (lastCategoryId == null || lastCategoryId != maDanhMuc)
                {
                    currentCategoryNode = new TreeNode(tenDanhMuc)
                    {
                        Name = maDanhMuc // Dùng Name để lưu mã danh mục
                    };
                    treeView.Nodes.Add(currentCategoryNode);
                    lastCategoryId = maDanhMuc;
                }

                // Thêm node món ăn nếu có
                if (!string.IsNullOrEmpty(maMonAn))
                {
                    TreeNode dishNode = new TreeNode(tenMonAn)
                    {
                        Name = maMonAn // Dùng Name để lưu mã món ăn
                    };
                    currentCategoryNode.Nodes.Add(dishNode);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.ParentForm as MainForm;
            if (mainForm != null)
            {
                DanhMucControl danhMuc = new DanhMucControl();
                mainForm.LoadControl(danhMuc);
            }
        }
    }
}
