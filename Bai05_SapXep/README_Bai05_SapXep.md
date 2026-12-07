# Buổi 05 – Sắp xếp

Họ tên: Huỳnh Thị Thu Hoài · MSV: 10125139

## Bài đã làm

Chương trình gồm 4 bài tập về thuật toán sắp xếp, được viết bằng C# Console. Các bài được tổ chức trong một project và lựa chọn chạy thông qua menu chính.

| Bài | Nội dung | Thuật toán / cách sắp xếp |
|:---:|---|---|
| 1 | Sắp xếp danh sách sinh viên theo điểm trung bình từ cao xuống thấp | Selection Sort |
| 2 | Sắp xếp danh sách sinh viên theo họ tên từ A đến Z | Selection Sort |
| 3 | Sắp xếp dãy số nguyên theo thứ tự tăng dần | Insertion Sort |
| 4 | Quản lý sinh viên và sắp xếp theo tên, mã sinh viên, điểm trung bình | Đổi chỗ trực tiếp (so sánh từng cặp phần tử) |

### Thông tin chương trình

- **Bài 1 và Bài 2:** Sử dụng cấu trúc `SinhVien3Mon`, gồm mã sinh viên, họ tên và điểm của 3 môn. Điểm trung bình được tính bằng trung bình cộng của 3 môn.
- **Bài 3:** Nhập một mảng số nguyên và sắp xếp tăng dần bằng Insertion Sort.
- **Bài 4:** Quản lý thông tin sinh viên gồm mã sinh viên, tên, ngày sinh, quê quán, lớp và điểm trung bình. Chương trình lần lượt sắp xếp theo tên tăng dần, mã sinh viên tăng dần và điểm trung bình giảm dần.

## Cách chạy

Chạy lệnh từ thư mục gốc của repository (cần cài đặt .NET SDK 10.0):

```bash
dotnet run --project Bai05_SapXep/Bai05_SapXep
```

Hoặc mở solution bằng Visual Studio:

```text
Bai05_SapXep/Bai05_SapXep.slnx
```

Biên dịch project:

```bash
dotnet build Bai05_SapXep/Bai05_SapXep.slnx
```

## Cách sử dụng

Sau khi chạy chương trình, menu hiển thị 4 bài tập:

```text
================ BÀI TẬP CHƯƠNG SẮP XẾP ================
1. Bài 1: Sắp xếp điểm trung bình (Cao -> Thấp)
2. Bài 2: Sắp xếp theo họ tên sinh viên (A -> Z)
3. Bài 3: Sắp xếp dãy số nguyên tăng dần
4. Bài 4: Quản lý & Sắp xếp sinh viên
0. Thoát chương trình
========================================================
```

Nhập lựa chọn từ `0` đến `4` để chạy bài tương ứng. Sau khi hoàn thành một bài, nhấn phím bất kỳ để quay lại menu.

## Kết quả chạy minh họa

Các kết quả dưới đây minh họa thứ tự sắp xếp của từng bài; dữ liệu đầu vào do người dùng tự nhập.

**Bài 1 – Sắp xếp điểm trung bình giảm dần**

```text
--- DANH SÁCH SAU KHI SẮP XẾP ĐIỂM TB TỪ CAO XUỐNG THẤP ---
Sinh viên có điểm trung bình cao hơn được đưa lên trước.
```

**Bài 2 – Sắp xếp theo họ tên tăng dần**

```text
--- DANH SÁCH SAU KHI SẮP XẾP THEO HỌ TÊN ---
Danh sách sinh viên được sắp xếp theo thứ tự CompareTo của họ tên.
```

**Bài 3 – Sắp xếp dãy số nguyên tăng dần**

```text
Mảng trước khi sắp xếp: (các phần tử người dùng nhập)
Mảng sau khi sắp xếp tăng dần: (các phần tử theo thứ tự từ nhỏ đến lớn)
```

**Bài 4 – Quản lý và sắp xếp sinh viên**

```text
--- SẮP XẾP THEO TÊN (ALPHABET) ---
--- SẮP XẾP THEO MÃ SV (TĂNG DẦN) ---
--- SẮP XẾP THEO ĐIỂM TB (GIẢM DẦN) ---
```

## Kiến thức áp dụng

- Sắp xếp dữ liệu trong mảng.
- Selection Sort: tìm phần tử phù hợp nhất trong phần chưa sắp xếp rồi đổi chỗ.
- Insertion Sort: lấy từng phần tử và chèn vào đúng vị trí trong phần đã sắp xếp.
- So sánh chuỗi bằng `CompareTo()`.
- Hoán đổi hai phần tử bằng biến tạm và tham số `ref`.
- Sử dụng `struct`, mảng và phương thức trong C#.
