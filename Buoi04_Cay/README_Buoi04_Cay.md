# Buổi 04 – Cây

Họ tên: Huỳnh Thị Thu Hoài · MSV: 10125139

## Bài đã làm

Chương trình được viết bằng **C# Console**, sử dụng **cây nhị phân tìm kiếm (Binary Search Tree – BST)** và đệ quy để thực hiện các thao tác trên cây.

| Bài | Nội dung |
|:---:|---|
| 1 | Đếm tổng số nút trên cây nhị phân |
| 2 | Tính tổng giá trị các nút trên cây |
| 3 | Hiển thị giá trị các nút và thực hiện ba cách duyệt cây: trước (NLR), giữa (LNR), sau (LRN) |
| 4 | Hiển thị các nút có giá trị chẵn trên cây |
| 5 | Đếm số nút có giá trị chẵn trên cây |
| 6 | Đếm số con trực tiếp của một nút được nhập từ bàn phím |
| 7 | Hiển thị các giá trị thuộc cây con trái |
| 8 | Thực hiện duyệt cây theo ba thứ tự: NLR, LNR và LRN (được cài đặt cùng phần duyệt cây ở Bài 3) |

Các giá trị được nhập từ bàn phím. Hàm `Insert` đưa dữ liệu vào cây tìm kiếm: giá trị nhỏ hơn nút hiện tại được đưa sang trái, giá trị lớn hơn được đưa sang phải. Giá trị trùng không được thêm vào cây.

## Cách chạy

Chạy lệnh từ thư mục gốc của repository (cần cài .NET SDK 10.0):

```bash
dotnet run --project Buoi04_Cay/Buoi04_Cay
```

Biên dịch project:

```bash
dotnet build Buoi04_Cay/Buoi04_Cay.slnx
```

## Kết quả chạy

Ví dụ nhập 7 nút theo thứ tự: `50, 30, 70, 20, 45, 60, 85`.

Cây được tạo:

```text
        50
       /  \
     30    70
    / \   / \
   20 45 60 85
```

Kết quả các phép xử lý:

```text
Bài 1 - Tổng số nút trên cây: 7
Bài 2 - Tổng giá trị các nút: 360
Bài 3 và 8 - Duyệt Trước (NLR): 50 30 20 45 70 60 85
Bài 3 và 8 - Duyệt Giữa  (LNR): 20 30 45 50 60 70 85
Bài 3 và 8 - Duyệt Sau   (LRN): 20 45 30 60 85 70 50
Bài 4 - Các nút có giá trị chẵn: 50 30 20 70 60
Bài 5 - Số lượng nút chẵn: 5
```

Nếu ở Bài 6 nhập giá trị nút `30`, kết quả là:

```text
=> Số con của nút 30 là: 2
```

Cây con trái của nút gốc được duyệt theo thứ tự LNR:

```text
20 30 45
```

## Kiến thức sử dụng

- **Cây nhị phân tìm kiếm (BST):** mỗi nút có tối đa hai con; các giá trị nhỏ hơn nút hiện tại nằm ở cây con trái, các giá trị lớn hơn nằm ở cây con phải.
- **Đệ quy:** sử dụng để chèn nút, tìm kiếm nút, đếm nút, tính tổng và duyệt cây.
- **Ba cách duyệt cây:** NLR (Node – Left – Right), LNR (Left – Node – Right), LRN (Left – Right – Node).
