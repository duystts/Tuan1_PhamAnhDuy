using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai02
{
    internal class Program
    {
        static List<SinhVien> danhSach = new List<SinhVien>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int choice;
            do
            {
                Console.WriteLine("\n=== QUẢN LÝ SINH VIÊN ===");
                Console.WriteLine("1 - Thêm sinh viên");
                Console.WriteLine("2 - Xuất danh sách sinh viên");
                Console.WriteLine("0 - Thoát");
                Console.Write("Chọn chức năng: ");
                
                if (int.TryParse(Console.ReadLine(), out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            ThemSinhVien();
                            break;
                        case 2:
                            XuatDanhSach();
                            break;
                        case 0:
                            Console.WriteLine("Tạm biệt!");
                            break;
                        default:
                            Console.WriteLine("Lựa chọn không hợp lệ!");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Vui lòng nhập số!");
                }
            } while (choice != 0);
        }

        static void ThemSinhVien()
        {
            SinhVien sv = new SinhVien();
            
            Console.Write("Nhập mã số: ");
            sv.MaSo = Console.ReadLine();
            
            Console.Write("Nhập họ tên: ");
            sv.HoTen = Console.ReadLine();
            
            Console.Write("Nhập khoa: ");
            sv.Khoa = Console.ReadLine();
            
            Console.Write("Nhập điểm trung bình: ");
            if (double.TryParse(Console.ReadLine(), out double diem))
            {
                sv.DiemTB = diem;
                danhSach.Add(sv);
                Console.WriteLine("Thêm sinh viên thành công!");
            }
            else
            {
                Console.WriteLine("Điểm không hợp lệ!");
            }
        }

        static void XuatDanhSach()
        {
            if (danhSach.Count == 0)
            {
                Console.WriteLine("Danh sách trống!");
                return;
            }
            
            Console.WriteLine("\n=== DANH SÁCH SINH VIÊN ===");
            Console.WriteLine("{0,-10} {1,-20} {2,-15} {3,-10}", "Mã số", "Họ tên", "Khoa", "Điểm TB");
            Console.WriteLine(new string('-', 60));
            
            foreach (var sv in danhSach)
            {
                Console.WriteLine("{0,-10} {1,-20} {2,-15} {3,-10:F2}", sv.MaSo, sv.HoTen, sv.Khoa, sv.DiemTB);
            }
        }
    }
}
