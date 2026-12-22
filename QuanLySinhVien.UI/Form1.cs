using QuanLySinhVien.BLL;
namespace QuanLySinhVien.UI
{
    public partial class Form1 : Form
    {
        private readonly SinhVienBLL svBLL = new SinhVienBLL();
        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TaiLai();
        }

        private void TaiLai()
        {
            var ds = svBLL.LayDanhSach();
            dgvSinhVien.DataSource = ds;
            lblTrangThai.Text = $"Trạng thái: Đã tải {ds.Count} sinh viên.";
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvSinhVien.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                txtDiem.Text = row.Cells["DiemTB"].Value?.ToString() ?? "";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                svBLL.ThemMoi(txtHoTen.Text, txtDiem.Text);
                TaiLai();
                txtHoTen.Clear();
                txtDiem.Clear();
                lblTrangThai.Text = "Trạng thái: Thêm sinh viên thành công!";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId <= 0)
                    throw new Exception("Vui lòng chọn sinh viên trên bảng!");

                svBLL.CapNhat(selectedId, txtHoTen.Text, txtDiem.Text);
                TaiLai();
                lblTrangThai.Text = "Trạng thái: Cập nhật thành công!";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId <= 0)
                    throw new Exception("Vui lòng chọn sinh viên cần xóa!");

                if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    svBLL.Xoa(selectedId);
                    selectedId = -1;
                    txtHoTen.Clear();
                    txtDiem.Clear();
                    TaiLai();
                    lblTrangThai.Text = "Trạng thái: Đã xóa sinh viên!";
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            TaiLai();
        }

        private void btnLocDat_Click(object sender, EventArgs e)
        {
            var ds = svBLL.LocSinhVienDat(5.0);
            dgvSinhVien.DataSource = ds;
            lblTrangThai.Text = $"Trạng thái: Lọc được {ds.Count} sinh viên đạt (Điểm >= 5.0).";
        }
    }
}
