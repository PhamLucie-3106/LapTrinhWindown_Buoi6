using QuanLySinhVien.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien.DAL
{
    public class SinhVienDAL
    {
        public List<SinhVien> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.OrderBy(sv => sv.HoTen).ToList();
        }

        public void ThemMoi(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();
            db.SinhViens.Add(sv);
            db.SaveChanges();
        }

        public void CapNhat(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();
            var svDb = db.SinhViens.FirstOrDefault(x => x.Id == sv.Id);
            if (svDb == null)
                throw new Exception("Không tìm thấy sinh viên cần sửa!");

            svDb.HoTen = sv.HoTen;
            svDb.DiemTB = sv.DiemTB;
            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            var svDb = db.SinhViens.FirstOrDefault(x => x.Id == id);
            if (svDb != null)
            {
                db.SinhViens.Remove(svDb);
                db.SaveChanges();
            }
        }

        public List<SinhVien> LocSinhVienDat(double diemChuan = 5.0)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens
                     .Where(sv => sv.DiemTB.HasValue && sv.DiemTB.Value >= diemChuan)
                     .OrderByDescending(sv => sv.DiemTB)
                     .ToList();
        }
    }
}
