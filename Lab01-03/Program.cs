using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Student> danhSachSV = new List<Student>();
            List<Teacher> danhSachGV = new List<Teacher>();
            bool tiepTuc = true;

            while (tiepTuc)
            {
                Console.WriteLine("===== QUAN LY SINH VIEN VA GIANG VIEN =====");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Them giao vien");
                Console.WriteLine("3. Xuat danh sach sinh vien");
                Console.WriteLine("4. Xuat danh sach giao vien");
                Console.WriteLine("5. So luong tung danh sach (tong so sinh vien, tong so giao vien)");
                Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
                Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua \"Lap trinh\"");
                Console.WriteLine("8. Xuat sinh vien co diem trung binh cao nhat va thuoc khoa \"CNTT\"");
                Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang: ");
                string? luaChon = Console.ReadLine();

                switch (luaChon)
                {
                    case "1": ThemSinhVien(); break;
                    case "2": ThemGiaoVien(); break;
                    case "3": XuatDanhSachSV(danhSachSV); break;
                    case "4": XuatDanhSachGV(danhSachGV); break;
                    case "5": DemSoLuong(); break;
                    case "6": XuatSinhVienKhoaCNTT(); break;
                    case "7": XuatGiaoVienChuyenMonLapTrinh(); break;
                    case "8": XuatSinhVienDiemCaoNhatCNTT(); break;
                    case "9": ThongKeXepLoai(); break;
                    case "0": tiepTuc = false; break;
                    default: Console.WriteLine("Lua chon khong hop le!"); break;
                }

                if (tiepTuc)
                {
                    Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
                    Console.ReadKey();
                }
            }

            // ===== Các hàm chức năng =====

            void ThemSinhVien()
            {
                Console.WriteLine("\n--- THEM SINH VIEN ---");

                string maSo = NhapMaSoMoi("Ma so: ", danhSachSV.Select(x => x.MaSo));
                string hoTen = NhapChuoi("Ho ten: ");
                string khoa = NhapChuoi("Khoa: ");
                double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

                Console.Write("So dien thoai (co the bo trong): ");
                string? sdtInput = Console.ReadLine();
                string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput.Trim();

                danhSachSV.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
                Console.WriteLine("=> Them sinh vien thanh cong!");
            }

            void ThemGiaoVien()
            {
                Console.WriteLine("\n--- THEM GIAO VIEN ---");

                string maSo = NhapMaSoMoi("Ma so: ", danhSachGV.Select(x => x.MaSo));
                string hoTen = NhapChuoi("Ho ten: ");
                string khoa = NhapChuoi("Khoa: ");
                string chuyenMon = NhapChuoi("Chuyen mon: ");

                danhSachGV.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));
                Console.WriteLine("=> Them giao vien thanh cong!");
            }

            void XuatDanhSachSV(IEnumerable<Student> ds)
            {
                Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
                if (!ds.Any())
                {
                    Console.WriteLine("(Khong co du lieu)");
                    return;
                }
                foreach (var sv in ds)
                    Console.WriteLine(sv);
            }

            void XuatDanhSachGV(IEnumerable<Teacher> ds)
            {
                Console.WriteLine("\n--- DANH SACH GIAO VIEN ---");
                if (!ds.Any())
                {
                    Console.WriteLine("(Khong co du lieu)");
                    return;
                }
                foreach (var gv in ds)
                    Console.WriteLine(gv);
            }

            void DemSoLuong()
            {
                Console.WriteLine("\n--- SO LUONG ---");
                Console.WriteLine("Tong so sinh vien: {0}", danhSachSV.Count());
                Console.WriteLine("Tong so giao vien: {0}", danhSachGV.Count());
            }

            void XuatSinhVienKhoaCNTT()
            {
                var ketQua = danhSachSV.Where(x =>
                    x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine("\n(Sinh vien thuoc khoa CNTT)");
                XuatDanhSachSV(ketQua);
            }

            void XuatGiaoVienChuyenMonLapTrinh()
            {
                var ketQua = danhSachGV.Where(x =>
                    x.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase)
                    || x.ChuyenMon.Contains("Lập trình", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine("\n(Giao vien co chuyen mon chua \"Lap trinh\")");
                XuatDanhSachGV(ketQua);
            }

            void XuatSinhVienDiemCaoNhatCNTT()
            {
                var dsCNTT = danhSachSV.Where(x =>
                    x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase)).ToList();

                Console.WriteLine("\n(Sinh vien co diem TB cao nhat thuoc khoa CNTT)");
                if (!dsCNTT.Any())
                {
                    Console.WriteLine("(Khong co sinh vien nao thuoc khoa CNTT)");
                    return;
                }

                double diemCaoNhat = dsCNTT.OrderByDescending(x => x.DiemTB).First().DiemTB;
                // Lấy tất cả sinh viên có điểm bằng điểm cao nhất (trường hợp đồng điểm)
                XuatDanhSachSV(dsCNTT.Where(x => x.DiemTB == diemCaoNhat));
            }

            void ThongKeXepLoai()
            {
                Console.WriteLine("\n--- THONG KE THEO XEP LOAI ---");
                if (!danhSachSV.Any())
                {
                    Console.WriteLine("(Khong co du lieu)");
                    return;
                }

                var thongKe = danhSachSV.GroupBy(x => XepLoai(x.DiemTB));
                string[] cacXepLoai = { "Xuat sac", "Gioi", "Kha", "Trung binh", "Yeu", "Kem" };

                foreach (string loai in cacXepLoai)
                {
                    var nhom = thongKe.FirstOrDefault(g => g.Key == loai);
                    int soLuong = nhom == null ? 0 : nhom.Count();
                    Console.WriteLine("{0,-12}: {1}", loai, soLuong);
                }
            }

            string XepLoai(double diemTB)
            {
                if (diemTB >= 9.0) return "Xuat sac";
                if (diemTB >= 8.0) return "Gioi";
                if (diemTB >= 7.0) return "Kha";
                if (diemTB >= 5.0) return "Trung binh";
                if (diemTB >= 4.0) return "Yeu";
                return "Kem";
            }

            // ===== Các hàm nhập liệu có kiểm tra =====

            string NhapChuoi(string thongBao)
            {
                while (true)
                {
                    Console.Write(thongBao);
                    string giaTri = (Console.ReadLine() ?? "").Trim();
                    if (giaTri.Length > 0)
                        return giaTri;
                    Console.WriteLine("=> Khong duoc de trong, nhap lai.");
                }
            }

            string NhapMaSoMoi(string thongBao, IEnumerable<string> cacMaSoDaCo)
            {
                while (true)
                {
                    string maSo = NhapChuoi(thongBao);
                    bool biTrung = cacMaSoDaCo.Any(m =>
                        m.Equals(maSo, StringComparison.OrdinalIgnoreCase));
                    if (!biTrung)
                        return maSo;
                    Console.WriteLine("=> Ma so da ton tai, nhap ma so khac.");
                }
            }

            double NhapSoThuc(string thongBao, double min, double max)
            {
                while (true)
                {
                    Console.Write(thE04S0651ongBao);
                    string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                    if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double gtri)
                        && gtri >= min && gtri <= max)
                        return gtri;
                    Console.WriteLine("=> Gia tri khong hop le, nhap lai (tu " + min + " den " + max + ").");
                }
            }
        }
    }
}