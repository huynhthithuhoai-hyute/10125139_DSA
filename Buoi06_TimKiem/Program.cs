using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi06_TimKiem
{
    
    // BÀI 1  QUẢN LÝ DANH BẠ ĐIỆN THOẠI
    
    class Bai_8_9_2_Bai1
    {
        struct NguoiDung
        {
            public string Ten;
            public string SoDienThoai;
        }

        static void HienThiDanhBa(List<NguoiDung> ds)
        {
            if (ds.Count == 0)
            {
                Console.WriteLine("Danh bạ đang trống!");
                return;
            }
            Console.WriteLine("\n{0,-5} | {1,-25} | {2,-15}", "STT", "Tên người dùng", "Số điện thoại");
            Console.WriteLine(new string('-', 52));
            for (int i = 0; i < ds.Count; i++)
            {
                Console.WriteLine("{0,-5} | {1,-25} | {2,-15}", i + 1, ds[i].Ten, ds[i].SoDienThoai);
            }
        }

        // Tìm kiếm tuần tự theo Tên hoặc Số điện thoại
        static void TimKiemTuanTu(List<NguoiDung> ds, string tuKhoa)
        {
            bool timThay = false;
            for (int i = 0; i < ds.Count; i++)
            {
                if (ds[i].Ten.Equals(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    ds[i].SoDienThoai == tuKhoa)
                {
                    Console.WriteLine($"=> Tìm thấy tại vị trí {i + 1}: {ds[i].Ten} - {ds[i].SoDienThoai}");
                    timThay = true;
                }
            }
            if (!timThay)
                Console.WriteLine($"=> Không tìm thấy '{tuKhoa}' trong danh bạ.");
        }

        // Sắp xếp danh bạ theo Tên tăng dần 
        static void SapXepTheoTen(List<NguoiDung> ds)
        {
            for (int i = 0; i < ds.Count - 1; i++)
            {
                for (int j = i + 1; j < ds.Count; j++)
                {
                    if (ds[i].Ten.CompareTo(ds[j].Ten) > 0)
                    {
                        NguoiDung tam = ds[i];
                        ds[i] = ds[j];
                        ds[j] = tam;
                    }
                }
            }
        }

        // Tìm kiếm nhị phân theo Tên
        static int TimKiemNhiPhanTheoTen(List<NguoiDung> ds, string tenCanTim)
        {
            int left = 0;
            int right = ds.Count - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                int soSanh = ds[mid].Ten.CompareTo(tenCanTim);

                if (soSanh == 0)
                    return mid;
                else if (soSanh < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }

        public static void ChayBaiTap()
        {
            Console.Clear();
            Console.WriteLine(" BÀI 1: QUẢN LÝ DANH BẠ ");
            List<NguoiDung> danhBa = new List<NguoiDung>();

            // 1. Nhập danh sách người dùng ban đầu
            Console.Write("Nhập số lượng người dùng ban đầu: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                NguoiDung nd;
                Console.WriteLine($"--- Người dùng thứ {i + 1} ---");
                Console.Write("Tên: ");
                nd.Ten = Console.ReadLine();
                Console.Write("Số điện thoại: ");
                nd.SoDienThoai = Console.ReadLine();
                danhBa.Add(nd);
            }

            HienThiDanhBa(danhBa);

            // 2. Thêm người dùng mới
            Console.WriteLine("\n--- THÊM NGƯỜI DÙNG MỚI ---");
            NguoiDung moi;
            Console.Write("Nhập tên người dùng muốn thêm: ");
            moi.Ten = Console.ReadLine();
            Console.Write("Nhập SĐT: ");
            moi.SoDienThoai = Console.ReadLine();
            danhBa.Add(moi);
            Console.WriteLine("Đã thêm thành công!");
            HienThiDanhBa(danhBa);

            // 3. Xóa người dùng theo tên
            Console.Write("\nNhập tên người dùng muốn xóa: ");
            string tenXoa = Console.ReadLine();
            int viTriXoa = -1;
            for (int i = 0; i < danhBa.Count; i++)
            {
                if (danhBa[i].Ten.Equals(tenXoa, StringComparison.OrdinalIgnoreCase))
                {
                    viTriXoa = i;
                    break;
                }
            }
            if (viTriXoa != -1)
            {
                danhBa.RemoveAt(viTriXoa);
                Console.WriteLine($"Đã xóa '{tenXoa}' khỏi danh bạ!");
            }
            else
            {
                Console.WriteLine($"Không tìm thấy '{tenXoa}' để xóa.");
            }
            HienThiDanhBa(danhBa);

            // 4. Tìm kiếm tuần tự (theo Tên hoặc SĐT)
            Console.Write("\n[Tìm kiếm tuần tự] Nhập Tên hoặc SĐT cần tìm: ");
            string tuKhoa = Console.ReadLine();
            TimKiemTuanTu(danhBa, tuKhoa);

            // 5. Sắp xếp theo Tên & Tìm kiếm nhị phân
            SapXepTheoTen(danhBa);
            Console.WriteLine("\n--- DANH BẠ SAU KHI SẮP XẾP THEO TÊN (A -> Z) ---");
            HienThiDanhBa(danhBa);

            Console.Write("\n[Tìm kiếm nhị phân] Nhập chính xác Tên cần tìm: ");
            string tenNhiPhan = Console.ReadLine();
            int kq = TimKiemNhiPhanTheoTen(danhBa, tenNhiPhan);
            if (kq != -1)
                Console.WriteLine($"=> Tìm thấy: {danhBa[kq].Ten} - SĐT: {danhBa[kq].SoDienThoai} (tại vị trí {kq + 1})");
            else
                Console.WriteLine($"=> Không tìm thấy '{tenNhiPhan}'.");
        }
    }

    
    // BÀI 2: QUẢN LÝ SINH VIÊN BẰNG CÂY NHỊ PHÂN TÌM KIẾM (BST)
    
    class Bai_8_9_2_Bai2
    {
        struct SinhVien
        {
            public string MaSV;
            public string TenSV;
            public float DiemTB;
        }

        class Node
        {
            public SinhVien Info;
            public Node Left;
            public Node Right;

            public Node(SinhVien sv)
            {
                Info = sv;
                Left = null;
                Right = null;
            }
        }

        // Thêm sinh viên vào cây BST (lấy MaSV làm khóa)
        static Node ChenSinhVien(Node T, SinhVien sv)
        {
            if (T == null)
                return new Node(sv);

            int soSanh = sv.MaSV.CompareTo(T.Info.MaSV);
            if (soSanh < 0)
                T.Left = ChenSinhVien(T.Left, sv);
            else if (soSanh > 0)
                T.Right = ChenSinhVien(T.Right, sv);
            else
                Console.WriteLine($"Mã SV '{sv.MaSV}' đã tồn tại, bỏ qua!");

            return T;
        }

        // Tìm kiếm sinh viên dựa vào MaSV
        static Node TimKiemSinhVien(Node T, string maSV)
        {
            if (T == null)
                return null;

            int soSanh = maSV.CompareTo(T.Info.MaSV);
            if (soSanh == 0)
                return T;
            else if (soSanh < 0)
                return TimKiemSinhVien(T.Left, maSV);
            else
                return TimKiemSinhVien(T.Right, maSV);
        }

        // Hàm phụ tìm nút có khóa nhỏ nhất bên nhánh phải 
        static Node TimNutNhoNhat(Node T)
        {
            while (T.Left != null)
                T = T.Left;
            return T;
        }

        // Xóa sinh viên khỏi cây BST dựa trên MaSV
        static Node XoaSinhVien(Node T, string maSV)
        {
            if (T == null)
                return null;

            int soSanh = maSV.CompareTo(T.Info.MaSV);
            if (soSanh < 0)
            {
                T.Left = XoaSinhVien(T.Left, maSV);
            }
            else if (soSanh > 0)
            {
                T.Right = XoaSinhVien(T.Right, maSV);
            }
            else
            {
                // Đã tìm thấy nút cần xóa
                // TH1 & TH2: Nút lá hoặc nút chỉ có 1 con
                if (T.Left == null)
                    return T.Right;
                else if (T.Right == null)
                    return T.Left;

                // TH3: Nút có đủ 2 con -> lấy nút nhỏ nhất bên phải thế chỗ
                Node nutTheMang = TimNutNhoNhat(T.Right);
                T.Info = nutTheMang.Info;
                T.Right = XoaSinhVien(T.Right, nutTheMang.Info.MaSV);
            }
            return T;
        }

        // Duyệt giữa (LNR) để in danh sách sinh viên theo thứ tự MaSV tăng dần
        static void DuyetLNR(Node T)
        {
            if (T != null)
            {
                DuyetLNR(T.Left);
                Console.WriteLine("{0,-12} | {1,-25} | {2,-8:0.00}",
                    T.Info.MaSV, T.Info.TenSV, T.Info.DiemTB);
                DuyetLNR(T.Right);
            }
        }

        static void HienThiCay(Node root)
        {
            if (root == null)
            {
                Console.WriteLine("Cây sinh viên đang rỗng!");
                return;
            }
            Console.WriteLine("\n{0,-12} | {1,-25} | {2,-8}", "Mã SV", "Tên sinh viên", "Điểm TB");
            Console.WriteLine(new string('-', 52));
            DuyetLNR(root);
        }

        public static void ChayBaiTap()
        {
            Console.Clear();
            Console.WriteLine("BÀI 2: QUẢN LÝ SINH VIÊN BẰNG CÂY BST ");
            Node root = null;

            Console.Write("Nhập số lượng sinh viên muốn thêm vào cây: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                SinhVien sv;
                Console.WriteLine($"--- Sinh viên thứ {i + 1} ---");
                Console.Write("Mã SV: ");
                sv.MaSV = Console.ReadLine();
                Console.Write("Tên SV: ");
                sv.TenSV = Console.ReadLine();
                Console.Write("Điểm TB: ");
                sv.DiemTB = float.Parse(Console.ReadLine());

                root = ChenSinhVien(root, sv);
            }

            Console.WriteLine("\n--- DANH SÁCH SINH VIÊN TRÊN CÂY (MÃ SV TĂNG DẦN) ---");
            HienThiCay(root);

            // Tìm kiếm sinh viên theo Mã SV
            Console.Write("\nNhập Mã SV cần tìm kiếm: ");
            string maTim = Console.ReadLine();
            Node timThay = TimKiemSinhVien(root, maTim);
            if (timThay != null)
                Console.WriteLine($"=> Tìm thấy: {timThay.Info.MaSV} - {timThay.Info.TenSV} - ĐTB: {timThay.Info.DiemTB}");
            else
                Console.WriteLine($"=> Không tìm thấy sinh viên có mã '{maTim}'.");

            // Xóa sinh viên theo Mã SV
            Console.Write("\nNhập Mã SV cần xóa khỏi cây: ");
            string maXoa = Console.ReadLine();
            if (TimKiemSinhVien(root, maXoa) == null)
            {
                Console.WriteLine($"=> Không tồn tại sinh viên mã '{maXoa}' để xóa.");
            }
            else
            {
                root = XoaSinhVien(root, maXoa);
                Console.WriteLine($"=> Đã xóa sinh viên mã '{maXoa}'. Cây sau khi xóa:");
                HienThiCay(root);
            }
        }
    }

    
    // BÀI 5: TÌM KIẾM TRONG DÃY SỐ 
   
    class Bai_5_TimKiemDaySo
    {
        static int LinearSearch(int[] a, int x)
        {
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == x)
                    return i;
            }
            return -1;
        }

        static int BinarySearch(int[] a, int x)
        {
            int left = 0, right = a.Length - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (a[mid] == x)
                    return mid;
                else if (a[mid] < x)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }

        static void SapXepTangDan(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                for (int j = i + 1; j < a.Length; j++)
                {
                    if (a[i] > a[j])
                    {
                        int tam = a[i];
                        a[i] = a[j];
                        a[j] = tam;
                    }
                }
            }
        }

        public static void ChayBaiTap()
        {
            Console.Clear();
            Console.WriteLine("=== BÀI 5: TÌM KIẾM TRONG DÃY SỐ ===");
            Console.Write("Nhập số lượng phần tử của dãy: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhập arr[{i}]: ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("\nNhập giá trị X cần tìm: ");
            int x = int.Parse(Console.ReadLine());

            // 1. Tìm kiếm tuyến tính (Linear Search) trên mảng ban đầu
            int vtLinear = LinearSearch(arr, x);
            if (vtLinear != -1)
                Console.WriteLine($"1. [Linear Search] Tìm thấy {x} tại chỉ số {vtLinear} trong mảng gốc.");
            else
                Console.WriteLine($"1. [Linear Search] Không tồn tại {x} trong dãy số.");

            // 2. Sắp xếp mảng rồi tìm kiếm nhị phân (Binary Search)
            SapXepTangDan(arr);
            Console.Write("\nMảng sau khi sắp xếp tăng dần: ");
            for (int i = 0; i < n; i++) Console.Write(arr[i] + " ");
            Console.WriteLine();

            int vtBinary = BinarySearch(arr, x);
            if (vtBinary != -1)
                Console.WriteLine($"2. [Binary Search] Tìm thấy {x} tại chỉ số {vtBinary} trong mảng đã sắp xếp.");
            else
                Console.WriteLine($"2. [Binary Search] Không tồn tại {x} trong dãy số.");
        }
    }

   
    // BÀI 6: QUẢN LÝ SINH VIÊN (LỌC ĐIỂM TB > 7 & CÂY NHỊ PHÂN TÌM KIẾM BST)

    class Bai_6_QuanLySinhVien_BST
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

        class Node
        {
            public SinhVien Info;
            public Node Left;
            public Node Right;

            public Node(SinhVien sv)
            {
                Info = sv;
                Left = null;
                Right = null;
            }
        }

        static void InTieuDe()
        {
            Console.WriteLine("\n{0,-10} | {1,-18} | {2,-12} | {3,-15} | {4,-10} | {5,-8}",
                "Mã SV", "Tên", "Ngày sinh", "Quê quán", "Lớp", "Điểm TB");
            Console.WriteLine(new string('-', 85));
        }

        static void InMotSV(SinhVien sv)
        {
            Console.WriteLine("{0,-10} | {1,-18} | {2,-12} | {3,-15} | {4,-10} | {5,-8}",
                sv.MaSV, sv.Ten, sv.NgaySinh, sv.QueQuan, sv.Lop, sv.DiemTB);
        }

        static Node ChenVaoCay(Node T, SinhVien sv)
        {
            if (T == null)
                return new Node(sv);

            int soSanh = sv.MaSV.CompareTo(T.Info.MaSV);
            if (soSanh < 0)
                T.Left = ChenVaoCay(T.Left, sv);
            else if (soSanh > 0)
                T.Right = ChenVaoCay(T.Right, sv);

            return T;
        }

        static void DuyetCay_LNR(Node T)
        {
            if (T != null)
            {
                DuyetCay_LNR(T.Left);
                InMotSV(T.Info);
                DuyetCay_LNR(T.Right);
            }
        }

        static Node TimKiemTrenCay(Node T, string maSV)
        {
            if (T == null)
                return null;

            int soSanh = maSV.CompareTo(T.Info.MaSV);
            if (soSanh == 0)
                return T;
            else if (soSanh < 0)
                return TimKiemTrenCay(T.Left, maSV);
            else
                return TimKiemTrenCay(T.Right, maSV);
        }

        public static void ChayBaiTap()
        {
            Console.Clear();
            Console.WriteLine("=== BÀI 6: QUẢN LÝ SINH VIÊN (TÌM KIẾM + CÂY NHỊ PHÂN) ===");
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine());
            SinhVien[] ds = new SinhVien[n];

            for (int i = 0; i < n; i++)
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

            // 1. Hiển thị danh sách vừa nhập
            Console.WriteLine("\n--- DANH SÁCH SINH VIÊN VỪA NHẬP ---");
            InTieuDe();
            for (int i = 0; i < n; i++) InMotSV(ds[i]);

            // 2. In danh sách sinh viên có Điểm TB > 7
            Console.WriteLine("\n--- DANH SÁCH SINH VIÊN CÓ ĐIỂM TB > 7 ---");
            bool coSV = false;
            for (int i = 0; i < n; i++)
            {
                if (ds[i].DiemTB > 7.0f)
                {
                    if (!coSV) InTieuDe();
                    InMotSV(ds[i]);
                    coSV = true;
                }
            }
            if (!coSV) Console.WriteLine("Không có sinh viên nào có Điểm TB > 7.");

            // 3. Xây dựng cây BST từ danh sách theo MaSV
            Node root = null;
            for (int i = 0; i < n; i++)
            {
                root = ChenVaoCay(root, ds[i]);
            }

            Console.WriteLine("\n--- DUYỆT CÂY BST (THEO MÃ SV TĂNG DẦN) ---");
            InTieuDe();
            DuyetCay_LNR(root);

            // 4. Tìm kiếm nhanh sinh viên theo MaSV trong cây
            Console.Write("\nNhập Mã SV cần tìm nhanh trong cây: ");
            string maTim = Console.ReadLine();
            Node kq = TimKiemTrenCay(root, maTim);
            if (kq != null)
            {
                Console.WriteLine("=> Tìm thấy sinh viên:");
                InTieuDe();
                InMotSV(kq.Info);
            }
            else
            {
                Console.WriteLine($"=> Không tìm thấy sinh viên có mã '{maTim}'.");
            }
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
                Console.WriteLine("================ BÀI TẬP CHƯƠNG TÌM KIẾM ================");
                Console.WriteLine("1. Bài 1: Quản lý danh bạ điện thoại");
                Console.WriteLine("2. Bài 2: Quản lý sinh viên bằng cây BST");
                Console.WriteLine("3. Bài 5: Tìm kiếm trong dãy số nguyên");
                Console.WriteLine("4. Bài 6: Quản lý sinh viên (Lọc ĐTB > 7 & BST)");
                Console.WriteLine("0. Thoát chương trình");
                Console.WriteLine("=========================================================");
                Console.Write("Nhập lựa chọn của bạn (0-4): ");

                chon = int.Parse(Console.ReadLine());

                switch (chon)
                {
                    case 1:
                        Bai_8_9_2_Bai1.ChayBaiTap();
                        break;
                    case 2:
                        Bai_8_9_2_Bai2.ChayBaiTap();
                        break;
                    case 3:
                        Bai_5_TimKiemDaySo.ChayBaiTap();
                        break;
                    case 4:
                        Bai_6_QuanLySinhVien_BST.ChayBaiTap();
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
