using System;
using System.Globalization;
using System.Windows.Forms;

namespace ThucHanh2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // default chọn hôm nay, format ngày dd/MM/yyyy khi hiển thị
            dtNgaySinh.Value = DateTime.Today;
        }

        private void ClearInputs()
        {
            txtHoTen.Text = "";
            txtLop.Text = "";
            txtDiaChi.Text = "";
            dtNgaySinh.Value = DateTime.Today;
            txtHoTen.Focus();
        }

        // Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            var hoten = txtHoTen.Text.Trim();
            if (hoten.Length == 0)
            {
                MessageBox.Show("Họ tên không được rỗng!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            var item = new ListViewItem(hoten);
            item.SubItems.Add(dtNgaySinh.Value.ToString("d", CultureInfo.CurrentCulture));
            item.SubItems.Add(txtLop.Text.Trim());
            item.SubItems.Add(txtDiaChi.Text.Trim());

            lvSinhVien.Items.Add(item);
            ClearInputs();
        }

        // Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn 1 dòng để sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var hoten = txtHoTen.Text.Trim();
            if (hoten.Length == 0)
            {
                MessageBox.Show("Họ tên không được rỗng!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            var sel = lvSinhVien.SelectedItems[0];
            sel.Text = hoten;
            sel.SubItems[1].Text = dtNgaySinh.Value.ToString("d", CultureInfo.CurrentCulture);
            sel.SubItems[2].Text = txtLop.Text.Trim();
            sel.SubItems[3].Text = txtDiaChi.Text.Trim();
        }

        // Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn 1 dòng để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Xóa dòng đã chọn?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                lvSinhVien.Items.Remove(lvSinhVien.SelectedItems[0]);
                ClearInputs();
            }
        }

        // Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Chọn dòng -> đổ về ô nhập
        private void lvSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count == 0) return;
            var sel = lvSinhVien.SelectedItems[0];
            txtHoTen.Text = sel.Text;
            DateTime d;
            if (DateTime.TryParse(sel.SubItems[1].Text, out d))
                dtNgaySinh.Value = d;
            else
                dtNgaySinh.Value = DateTime.Today;
            txtLop.Text = sel.SubItems[2].Text;
            txtDiaChi.Text = sel.SubItems[3].Text;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
