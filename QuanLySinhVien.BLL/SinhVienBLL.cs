using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL
{
    public class SinhVienBLL
    {
        private readonly SinhVienDAL svDAL = new SinhVienDAL();

        public List<SinhVien> LayDanhSach() => svDAL.LayDanhSach();

        public List<SinhVien> LocSinhVienDat(double diemChuan = 5.0)
            => svDAL.LocSinhVienDat(diemChuan);

        private double? ValidateDiem(string? diemText)
        {
            if (string.IsNullOrWhiteSpace(diemText)) return null;
            if (!double.TryParse(diemText.Trim(), out double diem))
                throw new Exception("Điểm phải là một số hợp lệ!");
            if (diem < 0 || diem > 10)
                throw new Exception("Điểm phải nằm trong khoảng từ 0 đến 10!");
            return diem;
        }

        public void ThemMoi(string hoTen, string? diemText)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                throw new Exception("Họ tên không được để trống!");

            double? diem = ValidateDiem(diemText);
            svDAL.ThemMoi(new SinhVien
            {
                HoTen = hoTen.Trim(),
                DiemTB = diem
            });
        }

        public void CapNhat(int id, string hoTen, string? diemText)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                throw new Exception("Họ tên không được để trống!");

            double? diem = ValidateDiem(diemText);
            svDAL.CapNhat(new SinhVien
            {
                Id = id,
                HoTen = hoTen.Trim(),
                DiemTB = diem
            });
        }

        public void Xoa(int id)
        {
            if (id <= 0)
                throw new Exception("Vui lòng chọn sinh viên cần xóa!");
            svDAL.Xoa(id);
        }
    }
}
