using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace lab4_2
{
    public partial class Form1 : Form
    {
        SqlConnection sqlCon = null;
        string strCon =
@"Data Source=DESKTOP-NG5TJ8L\MSSQLSERVER01;Initial Catalog=QLDiemSV;Integrated Security=True";



        public Form1()
        {
            InitializeComponent();
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                if (sqlCon == null)
                    sqlCon = new SqlConnection(strCon);
                if (sqlCon.State == ConnectionState.Closed)
                    sqlCon.Open();

                // Tạo đối tượng thực thi truy vấn
                SqlCommand sqlCmd = new SqlCommand();
                sqlCmd.CommandType = CommandType.Text;
                sqlCmd.CommandText = "SELECT COUNT(*) FROM SinhVien";
                sqlCmd.Connection = sqlCon;

                // Nhận kết quả
                int soLuong = Convert.ToInt32(sqlCmd.ExecuteScalar());
                MessageBox.Show("Số lượng sinh viên là: " + soLuong);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Có thể để trống
        }
        private void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strCon))
                {
                    con.Open();
                    MessageBox.Show("✅ Kết nối SQL Server thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi: " + ex.Message);
            }
        }

    }
}
