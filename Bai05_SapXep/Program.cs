using System;
using System.Text;

namespace Bai05_SapXep
{
    //  dùng chung cho Bài 1 và Bài 2 
    struct SinhVien3Mon
    {
        public string MaSV;
        public string HoTen;
        public float Diem1, Diem2, Diem3;

        public float TinhDiemTB()
        {
            return (Diem1 + Diem2 + Diem3) / 3.0f;
        }
    }

    // Class dùng chung cho Bài 1 và Bài 2
    class HoTro_7_7_2
    {
        public static void NhapDS(SinhVien3Mon[] ds)
        {
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine($"\n--- Nhập thông tin sinh viên thứ {i + 1} ---");
                Console.Write("Mã sinh viên: ");
                ds[i].MaSV = Console.ReadLine();

                Console.Write("Họ tên sinh viên: ");
                ds[i].HoTen = Console.ReadLine();

                Console.Write("Điểm môn 1: ");
                ds[i].Diem1 = float.Parse(Console.ReadLine());

                Console.Write("Điểm môn 2: ");
                ds[i].Diem2 = float.Parse(Console.ReadLine());

                Console.Write("Điểm môn 3: ");
                ds[i].Diem3 = float.Parse(Console.ReadLine());
            }
        }

        public static void HienThiDS(SinhVien3Mon[] ds)
        {
            Console.WriteLine("\n{0,-10} | {1,-22} | {2,-7} | {3,-7} | {4,-7} | {5,-8}",
                "Mã SV", "Họ tên", "Môn 1", "Môn 2", "Môn 3", "ĐTB");
            Console.WriteLine(new string('-', 75));

            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine("{0,-10} | {1,-22} | {2,-7} | {3,-7} | {4,-7} | {5,-8:0.00}",
                    ds[i].MaSV, ds[i].HoTen, ds[i].Diem1, ds[i].Diem2, ds[i].Diem3, ds[i].TinhDiemTB());
            }
        }

        public static void HoanDoi(ref SinhVien3Mon a, ref SinhVien3Mon b)
        {
            SinhVien3Mon tam = a;
            a = b;
            b = tam;
        }
    }

    
    // BÀI TẬP 1: SẮP XẾP ĐIỂM TRUNG BÌNH TỪ CAO XUỐNG THẤP
   
    class Bai_7_7_2_Bai1
    {
        static void SapXepDiemTB_GiamDan(SinhVien3Mon[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                int maxIdx = i;
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[j].TinhDiemTB() > ds[maxIdx].TinhDiemTB())
                        maxIdx = j;
                }
                if (maxIdx != i)
                    HoTro_7_7_2.HoanDoi(ref ds[i], ref ds[maxIdx]);
            }
        }

        public static void ChayBaiTap()
        {
            Console.Clear();
            Console.WriteLine(" BÀI 1: SẮP XẾP ĐIỂM TRUNG BÌNH");
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine());
            SinhVien3Mon[] danhSach = new SinhVien3Mon[n];

            HoTro_7_7_2.NhapDS(danhSach);

            Console.WriteLine("\n--- DANH SÁCH VỪA NHẬP ---");
            HoTro_7_7_2.HienThiDS(danhSach);

            SapXepDiemTB_GiamDan(danhSach);
            Console.WriteLine("\n--- DANH SÁCH SAU KHI SẮP XẾP ĐIỂM TB TỪ CAO XUỐNG THẤP ---");
            HoTro_7_7_2.HienThiDS(danhSach);
        }
    }

  
    // BÀI TẬP 2 : SẮP XẾP THEO HỌ TÊN CỦA SINH VIÊN 
   
    class Bai_7_7_2_Bai2
    {
        static void SapXepTheoHoTen(SinhVien3Mon[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[minIdx].HoTen.CompareTo(ds[j].HoTen) > 0)
                        minIdx = j;
                }
                if (minIdx != i)
                    HoTro_7_7_2.HoanDoi(ref ds[i], ref ds[minIdx]);
            }
        }

        public static void ChayBaiTap()
        {
            Console.Clear();
            Console.WriteLine(" BÀI 2: SẮP XẾP THEO HỌ TÊN SINH VIÊN ");
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine());
            SinhVien3Mon[] danhSach = new SinhVien3Mon[n];

            HoTro_7_7_2.NhapDS(danhSach);

            Console.WriteLine("\n--- DANH SÁCH VỪA NHẬP ---");
            HoTro_7_7_2.HienThiDS(danhSach);

            SapXepTheoHoTen(danhSach);
            Console.WriteLine("\n--- DANH SÁCH SAU KHI SẮP XẾP THEO HỌ TÊN ---");
            HoTro_7_7_2.HienThiDS(danhSach);
        }
    }

    
    // BÀI TẬP 3 : SẮP XẾP DÃY SỐ NGUYÊN
    
    class Bai_5_3_Bai3
    {
        static void NhapMang(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"Nhập phần tử arr[{i}]: ");
                arr[i] = int.Parse(Console.ReadLine());
            }
        }

        static void XuatMang(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }

        static void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        public static void ChayBaiTap()
        {
            Console.Clear();
            Console.WriteLine(" BÀI 3: SẮP XẾP DÃY SỐ NGUYÊN");
            Console.Write("Nhập số lượng phần tử của mảng: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            NhapMang(arr);

            Console.Write("\nMảng trước khi sắp xếp: ");
            XuatMang(arr);

            InsertionSort(arr);

            Console.Write("Mảng sau khi sắp xếp tăng dần: ");
            XuatMang(arr);
        }
    }

    
    // BÀI TẬP 4 : QUẢN LÝ SINH VIÊN 
   
    class Bai_5_3_Bai4
    {
        struct SinhVien
        {
            public string MaSV;
            public string Ten;
            public string NgaySinh;
            public string QueQuan;
            public string Lop;
            public float DiemTB;
        }

        static void NhapDS(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine($"\n--- Nhập sinh viên thứ {i + 1} ---");
                Console.Write("Mã sinh viên: ");
                ds[i].MaSV = Console.ReadLine();

                Console.Write("Tên sinh viên: ");
                ds[i].Ten = Console.ReadLine();

                Console.Write("Ngày sinh: ");
                ds[i].NgaySinh = Console.ReadLine();

                Console.Write("Quê quán: ");
                ds[i].QueQuan = Console.ReadLine();

                Console.Write("Lớp: ");
                ds[i].Lop = Console.ReadLine();

                Console.Write("Điểm trung bình: ");
                ds[i].DiemTB = float.Parse(Console.ReadLine());
            }
        }

        static void HienThiDS(SinhVien[] ds)
        {
            Console.WriteLine("\n{0,-10} | {1,-18} | {2,-12} | {3,-15} | {4,-10} | {5,-8}",
                "Mã SV", "Tên", "Ngày sinh", "Quê quán", "Lớp", "Điểm TB");
            Console.WriteLine(new string('-', 85));

            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine("{0,-10} | {1,-18} | {2,-12} | {3,-15} | {4,-10} | {5,-8}",
                    ds[i].MaSV, ds[i].Ten, ds[i].NgaySinh, ds[i].QueQuan, ds[i].Lop, ds[i].DiemTB);
            }
        }

        static void HoanDoi(ref SinhVien sv1, ref SinhVien sv2)
        {
            SinhVien tam = sv1;
            sv1 = sv2;
            sv2 = tam;
        }

        static void SapXepTheoTen(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].Ten.CompareTo(ds[j].Ten) > 0)
                        HoanDoi(ref ds[i], ref ds[j]);
                }
            }
        }

        static void SapXepTheoMaSV(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].MaSV.CompareTo(ds[j].MaSV) > 0)
                        HoanDoi(ref ds[i], ref ds[j]);
                }
            }
        }

        static void SapXepTheoDiemTB(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].DiemTB < ds[j].DiemTB)
                        HoanDoi(ref ds[i], ref ds[j]);
                }
            }
        }

        public static void ChayBaiTap()
        {
            Console.Clear();
            Console.WriteLine(" BÀI 4: QUẢN LÝ VÀ SẮP XẾP SINH VIÊN ");
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine());
            SinhVien[] danhSach = new SinhVien[n];

            NhapDS(danhSach);

            Console.WriteLine("\n--- DANH SÁCH BAN ĐẦU ---");
            HienThiDS(danhSach);

            SapXepTheoTen(danhSach);
            Console.WriteLine("\n--- SẮP XẾP THEO TÊN (ALPHABET) ---");
            HienThiDS(danhSach);

            SapXepTheoMaSV(danhSach);
            Console.WriteLine("\n--- SẮP XẾP THEO MÃ SV (TĂNG DẦN) ---");
            HienThiDS(danhSach);

            SapXepTheoDiemTB(danhSach);
            Console.WriteLine("\n--- SẮP XẾP THEO ĐIỂM TB (GIẢM DẦN) ---");
            HienThiDS(danhSach);
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int chon;
            do
            {
                Console.Clear();
                Console.WriteLine("================ BÀI TẬP CHƯƠNG SẮP XẾP ================");
                Console.WriteLine("1. Bài 1: Sắp xếp điểm trung bình (Cao -> Thấp)");
                Console.WriteLine("2. Bài 2: Sắp xếp theo họ tên sinh viên (A -> Z)");
                Console.WriteLine("3. Bài 3: Sắp xếp dãy số nguyên tăng dần");
                Console.WriteLine("4. Bài 4: Quản lý & Sắp xếp sinh viên");
                Console.WriteLine("0. Thoát chương trình");
                Console.WriteLine("========================================================");
                Console.Write("Nhập lựa chọn của bạn (0-4): ");

                chon = int.Parse(Console.ReadLine());

                switch (chon)
                {
                    case 1:
                        Bai_7_7_2_Bai1.ChayBaiTap();
                        break;
                    case 2:
                        Bai_7_7_2_Bai2.ChayBaiTap();
                        break;
                    case 3:
                        Bai_5_3_Bai3.ChayBaiTap();
                        break;
                    case 4:
                        Bai_5_3_Bai4.ChayBaiTap();
                        break;
                    case 0:
                        Console.WriteLine("Đã thoát chương trình!");
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng nhập lại!");
                        break;
                }

                if (chon != 0)
                {
                    Console.WriteLine("\nNhấn phím bất kỳ để quay lại Menu...");
                    Console.ReadKey();
                }

            } while (chon != 0);
        }
    }
}
