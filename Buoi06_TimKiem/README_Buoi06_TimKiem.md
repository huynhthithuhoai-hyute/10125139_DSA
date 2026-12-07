# Buổi 06 – Tìm kiếm

Họ tên: Huỳnh Thị Thu Hoài · MSV: 10125139

## Bài đã làm

Các bài tập được viết bằng **C# Console**, sử dụng tìm kiếm tuần tự, tìm kiếm nhị phân và cây nhị phân tìm kiếm (BST). Chương trình có menu để lựa chọn từng bài.

| Mục trong menu | Bài | Nội dung | Kỹ thuật |
|:---:|:---:|---|---|
| 1 | Bài 1 | Quản lý danh bạ điện thoại: thêm, xóa, tìm theo tên hoặc số điện thoại; sắp xếp theo tên và tìm kiếm nhị phân | Linear Search, Binary Search |
| 2 | Bài 2 | Quản lý sinh viên bằng cây BST, khóa là mã sinh viên; thêm, tìm, xóa và duyệt cây | Binary Search Tree (BST) |
| 3 | Bài 5 | Tìm một giá trị trong dãy số nguyên bằng tìm kiếm tuần tự và tìm kiếm nhị phân | Linear Search, Binary Search |
| 4 | Bài 6 | Quản lý sinh viên, lọc sinh viên có điểm trung bình > 7 và tìm kiếm theo mã sinh viên trên cây BST | BST, duyệt cây LNR |

## Cách chạy

Chạy lệnh từ thư mục gốc của repository (cần cài đặt .NET SDK 10.0):

```bash
dotnet run --project Buoi06_TimKiem/Buoi06_TimKiem
```

Biên dịch project:

```bash
dotnet build Buoi06_TimKiem/Buoi06_TimKiem.slnx
```

Có thể mở solution `Buoi06_TimKiem.slnx` bằng Visual Studio.

## Cách sử dụng

Sau khi chạy chương trình, menu chính hiển thị:

```text
================ BÀI TẬP CHƯƠNG TÌM KIẾM ================
1. Bài 1: Quản lý danh bạ điện thoại
2. Bài 2: Quản lý sinh viên bằng cây BST
3. Bài 5: Tìm kiếm trong dãy số nguyên
4. Bài 6: Quản lý sinh viên (Lọc ĐTB > 7 & BST)
0. Thoát chương trình
=========================================================
```

Nhập lựa chọn từ `0` đến `4` để chạy bài tương ứng. Sau khi hoàn thành một bài, nhấn phím bất kỳ để quay lại menu.

## Nội dung từng bài

### Bài 1 – Quản lý danh bạ điện thoại

- Nhập danh sách người dùng gồm tên và số điện thoại.
- Thêm người dùng mới và xóa người dùng theo tên.
- Tìm kiếm tuần tự theo tên hoặc số điện thoại.
- Sắp xếp danh bạ theo tên tăng dần.
- Tìm kiếm nhị phân theo tên trong danh bạ đã sắp xếp.

### Bài 2 – Quản lý sinh viên bằng cây BST

- Nhập sinh viên gồm mã sinh viên, tên và điểm trung bình.
- Chèn sinh viên vào cây BST, sử dụng mã sinh viên làm khóa.
- Từ chối mã sinh viên đã tồn tại.
- Tìm kiếm và xóa sinh viên theo mã.
- Duyệt giữa (LNR) để hiển thị sinh viên theo mã tăng dần.

### Bài 5 – Tìm kiếm trong dãy số nguyên

- Nhập dãy số nguyên và giá trị cần tìm.
- Tìm kiếm tuần tự trên mảng ban đầu.
- Sắp xếp mảng tăng dần.
- Tìm kiếm nhị phân trên mảng đã sắp xếp.

### Bài 6 – Quản lý sinh viên (lọc điểm và BST)

- Nhập thông tin sinh viên: mã sinh viên, tên, ngày sinh, quê quán, lớp và điểm trung bình.
- Hiển thị danh sách sinh viên vừa nhập.
- Lọc và hiển thị sinh viên có điểm trung bình lớn hơn 7.
- Xây dựng cây BST theo mã sinh viên.
- Duyệt LNR để hiển thị mã sinh viên theo thứ tự tăng dần.
- Tìm kiếm sinh viên theo mã trên cây BST.

## Kiến thức áp dụng

- **Tìm kiếm tuần tự (Linear Search):** kiểm tra lần lượt từng phần tử cho đến khi tìm thấy hoặc duyệt hết danh sách.
- **Tìm kiếm nhị phân (Binary Search):** thu hẹp phạm vi tìm kiếm bằng cách so sánh với phần tử ở giữa; dữ liệu phải được sắp xếp theo cùng thứ tự so sánh.
- **Cây nhị phân tìm kiếm (BST):** tổ chức dữ liệu theo khóa; với chương trình này, khóa là mã sinh viên.
- **Duyệt LNR (Left – Node – Right):** duyệt trái, nút gốc, rồi phải; với BST sẽ cho kết quả theo khóa tăng dần.
- **Các thao tác trên danh sách:** thêm, xóa, sắp xếp và hiển thị dữ liệu.
