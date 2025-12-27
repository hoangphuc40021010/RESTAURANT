using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nhom8_QL_NhaHang
{
    class DataConnect
    {
        public static string str_con = "Data Source= MSI; Database=QL_NhaHang_DoAn_Test; Integrated Security=True;";

        public SqlConnection con { get; set; }

        public DataConnect()
        {
            con = new SqlConnection();
            con.ConnectionString = str_con;
        }

        public void Open()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }

        public void Close()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }

        public int getNonQuery(string sqlquery)
        {
            Open();
            SqlCommand cmd = new SqlCommand(sqlquery, con);
            int kq = cmd.ExecuteNonQuery();
            Close();
            return kq;
        }

        public bool executeNonQuery(string query)
        {
        
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
           
        }

        public DataTable getDataTable(string sqlquery)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sqlquery, con);
            da.Fill(dt);
            return dt;
        }

        public DataTable getDataTableWithParameters(string sqlquery, SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();

            // Tạo đối tượng SqlDataAdapter với câu lệnh SQL và kết nối
            using (SqlDataAdapter da = new SqlDataAdapter(sqlquery, con))
            {
                // Thêm các tham số vào câu lệnh SQL
                if (parameters != null)
                {
                    da.SelectCommand.Parameters.AddRange(parameters);
                }

                // Đảm bảo kết nối được mở và đóng tự động khi hoàn thành
                using (SqlConnection conn = new SqlConnection(con.ConnectionString))
                {
                    conn.Open(); // Mở kết nối
                    da.SelectCommand.Connection = conn;
                    da.Fill(dt); // Thực thi truy vấn và điền dữ liệu vào DataTable
                }
            }

            return dt;
        }

        public bool executeNonQueryWithParameters(string sqlquery, SqlParameter[] parameters)
        {
            try
            {
                Open(); // Mở kết nối
                SqlCommand cmd = new SqlCommand(sqlquery, con);

                // Thêm các tham số vào câu lệnh SQL
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                // Thực thi câu lệnh SQL và kiểm tra số dòng bị ảnh hưởng
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0; // Nếu có ít nhất một dòng bị ảnh hưởng thì trả về true
            }
            catch (Exception ex)
            {
                // Xử lý lỗi (nếu có)
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Close(); // Đảm bảo kết nối luôn được đóng
            }
        }


        public int updateTable(DataTable dtnew, string sqlquery)
        {
            SqlDataAdapter da = new SqlDataAdapter(sqlquery, con);
            SqlCommandBuilder cb = new SqlCommandBuilder(da);
            int kq = da.Update(dtnew);
            return kq;
        }


        //Test thử lại hình như bị lỗi
        public int getScalar(string sqlquery)
        {
            Open();
            SqlCommand cmd = new SqlCommand(sqlquery, con);
            int kq = (int)cmd.ExecuteScalar();
            Close();
            return kq;
        }

        public DataTable getDataTableFromProcedure(string procedureName, SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();

            try
            {
                Open(); // Mở kết nối

                // Tạo SqlCommand để thực thi Stored Procedure
                SqlCommand cmd = new SqlCommand(procedureName, con);
                cmd.CommandType = CommandType.StoredProcedure;

                // Thêm các tham số vào nếu có
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                // Sử dụng SqlDataAdapter để điền dữ liệu vào DataTable
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Close(); // Đảm bảo đóng kết nối
            }

            return dt; // Trả về kết quả là DataTable
        }

        
    }
}
