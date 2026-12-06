using System;
using System.Text;

namespace Buoi04_Cay
{
    class Node
    {
        public int info;
        public Node left;
        public Node right;

        public Node(int x)
        {
            info = x;
            left = null;
            right = null;
        }
    }

    class Program
    {
        static Node Insert(Node T, int x)
        {
            if (T == null)
                return new Node(x);

            if (x < T.info)
                T.left = Insert(T.left, x);
            else if (x > T.info)
                T.right = Insert(T.right, x);

            return T;
        }


        // BÀI TẬP 1: Đếm số nút trên cây nhị phân 
        // Cây rỗng trả về 0, ngược lại = 1 (nút hiện tại) + đếm trái + đếm phải

        public static int Count(Node T)
        {
            if (T == null)
                return 0;
            return Count(T.left) + Count(T.right) + 1;
        }


        // BÀI TẬP 2: Tính tổng giá trị các nút trên cây 
        //Cây rỗng trả về 0, ngược lại = giá trị gốc + tổng trái + tổng phải

        public static long Sum(Node T)
        {
            if (T == null)
                return 0;
            return T.info + Sum(T.left) + Sum(T.right);
        }


        // BÀI 3 BÀI 8: Hiển thị giá trị các nút & Duyệt cây 3 thứ tự
        // Thay đổi vị trí lệnh in T.info sẽ ra 3 kiểu duyệt (NLR, LNR, LRN)

        // 1. Duyệt Trước
        public static void Preorder(Node T)
        {
            if (T != null)
            {
                Console.Write(T.info + " ");
                Preorder(T.left);
                Preorder(T.right);
            }
        }

        // 2. Duyệt Giữa

        public static void Inorder(Node T)
        {
            if (T != null)
            {
                Inorder(T.left);
                Console.Write(T.info + " ");
                Inorder(T.right);
            }
        }

        // 3. Duyệt Sau
        public static void Postorder(Node T)
        {
            if (T != null)
            {
                Postorder(T.left);
                Postorder(T.right);
                Console.Write(T.info + " ");
            }
        }


        // BÀI TẬP 4: Hiển thị giá trị các nút chẵn trên cây 
        // Thăm nút -> kiểm tra chia hết cho 2 thì in -> đệ quy trái, phải

        public static void PrintEven(Node T)
        {
            if (T != null)
            {
                if (T.info % 2 == 0)
                {
                    Console.Write(T.info + " ");
                }
                PrintEven(T.left);
                PrintEven(T.right);
            }
        }


        // BÀI TẬP 5: Đếm số nút có giá trị chẵn trên cây 
        // Nếu nút hiện tại chẵn thì tính là 1 (lẻ tính là 0) + đếm trái + đếm phải

        public static int CountEven(Node T)
        {
            if (T == null)
                return 0;
            return ((T.info % 2 == 0) ? 1 : 0) + CountEven(T.left) + CountEven(T.right);
        }


        // BÀI 6: Đếm số con của một nút trên cây nhị phân 
        //1 nút nhị phân chỉ có tối đa 2 con trực tiếp là left và right. Kiểm tra khác null thì cộng 1.

        public static int CountChildren(Node p)
        {
            if (p == null)
                return 0;

            int dem = 0;
            if (p.left != null) dem++;
            if (p.right != null) dem++;
            return dem;
        }

        // Hàm phụ tìm nút có giá trị x trên cây để truyền vào hàm CountChildren 
        public static Node FindNode(Node T, int x)
        {
            if (T == null)
                return null;
            if (T.info == x)
                return T;
            if (x < T.info)
                return FindNode(T.left, x);
            return FindNode(T.right, x);
        }


        // BÀI TẬP 7: Hiển thị giá trị các nút trên cây con trái 
        //  Kiểm tra gốc T hoặc T.left rỗng thì dừng, ngược lại gọi hàm duyệt
        // truyền vào gốc mới là T.left

        public static void PrintLeftSubtree(Node T)
        {
            if (T == null || T.left == null)
            {
                Console.Write("Cây rỗng hoặc không có cây con trái.");
                return;
            }
            Inorder(T.left); // Gọi duyệt LNR 
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Node root = null;

            // Nhập dữ liệu từ bàn phím để dựng cây
            Console.Write("Nhập số lượng nút muốn thêm vào cây: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhập giá trị nút thứ {i + 1}: ");
                int x = int.Parse(Console.ReadLine());
                root = Insert(root, x);
            }

            Console.WriteLine("\n================ KẾT QUẢ ================");

            // Bài 1 & Bài 2
            Console.WriteLine("Bài 1 - Tổng số nút trên cây: " + Count(root));
            Console.WriteLine("Bài 2 - Tổng giá trị các nút: " + Sum(root));

            // Bài 3 & Bài 8
            Console.Write("Bài 3 và 8 - Duyệt Trước (NLR): ");
            Preorder(root);
            Console.WriteLine();

            Console.Write("Bài 3 và 8 - Duyệt Giữa  (LNR): ");
            Inorder(root);
            Console.WriteLine();

            Console.Write("Bài 3 và 8 - Duyệt Sau   (LRN): ");
            Postorder(root);
            Console.WriteLine();

            // Bài 4 & Bài 5
            Console.Write("Bài 4 - Các nút có giá trị chẵn: ");
            PrintEven(root);
            Console.WriteLine();

            Console.WriteLine("Bài 5 - Số lượng nút chẵn: " + CountEven(root));

            // Bài 6: Nhập giá trị nút bất kỳ 
            Console.Write("\nBài 6 - Nhập giá trị nút cần đếm số con: ");
            int val = int.Parse(Console.ReadLine());
            Node p = FindNode(root, val);
            if (p == null)
            {
                Console.WriteLine($"=> Không tìm thấy nút {val} trên cây.");
            }
            else
            {
                Console.WriteLine($"=> Số con của nút {val} là: {CountChildren(p)}");
            }

            // Bài 7
            Console.Write("\nBài 7 - Các nút thuộc cây con trái (duyệt LNR): ");
            PrintLeftSubtree(root);
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}
