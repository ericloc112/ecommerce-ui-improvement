# JavaScript Labs Portfolio (Lab 08 – Lab 09 – Lab 10)

> **Học phần:** Phát triển ứng dụng Thương mại điện tử – Chương 4: JavaScript  
> **Trường:** Đại học Kinh tế TP.HCM (UEH)

---

## 1. Thông tin sinh viên

- **Họ và tên:** Lê Trí Lộc
- **Mã số sinh viên (MSSV):** `[Điền MSSV của bạn]`
- **Lớp học phần:** `[Điền Mã lớp học phần]`
- **GitHub cá nhân:** [https://github.com/ericloc112](https://github.com/ericloc112)
- **Repository:** [https://github.com/ericloc112/JavaScript-Labs](https://github.com/ericloc112/JavaScript-Labs) *(cập nhật đúng tên repository hiện có của bạn)*

---

## 2. Mục tiêu thực hiện 03 bài Lab

Chuỗi bài thực hành gồm **Lab 08, Lab 09 và Lab 10** được thực hiện nhằm:
- Nắm vững nền tảng ngôn ngữ lập trình JavaScript phía trình duyệt (client-side), từ cú pháp cơ bản, hàm, mảng đến đối tượng.
- Thành thạo việc truy xuất, biến đổi cây DOM và xử lý các sự kiện tương tác của người dùng trên trang web.
- Biết cách kiểm tra dữ liệu đầu vào trên biểu mẫu (Form Validation) và sử dụng DevTools để gỡ lỗi sự kiện.
- Ứng dụng thư viện **jQuery** để rút gọn thao tác DOM, xây dựng hiệu ứng chuyển động mượt mà và gửi yêu cầu HTTP GET bất đồng bộ (`jqXHR`).
- Tổ chức mã nguồn khoa học trên GitHub và triển khai sản phẩm thực tế qua **GitHub Pages**.

---

## 3. Cấu trúc thư mục

```text
JavaScript-Labs/
├── index.html                  # Trang chủ giới thiệu thông tin sinh viên & điều hướng 03 bài Lab
├── README.md                   # Tài liệu mô tả dự án và hướng dẫn truy cập
├── css/
│   └── style.css               # File định dạng giao diện cho trang chủ
├── js/
│   └── main.js                 # File xử lý tương tác (Dark mode, bộ lọc kiến thức)
├── images/
│   └── avatar.jpg              # Ảnh đại diện sinh viên
├── ch08-lab-start-master/      # Lab 08 - JavaScript 1: Language Foundations
│   ├── index.html              # Danh mục bài tập Lab 08
│   └── Exercise01/ ... Exercise08/
├── ch09-lab-start-master/      # Lab 09 - JavaScript 2: DOM and Events
│   ├── index.html              # Danh mục bài tập Lab 09
│   └── Exercise03/ ... Exercise08/
└── ch10-lab-start-master/      # Lab 10 - JavaScript 3: jQuery
    ├── index.html              # Danh mục bài tập Lab 10
    └── Exercise01/ ... Exercise10/
```

---

## 4. Mô tả ngắn gọn nội dung từng Lab

### 🔹 Lab 08 – JavaScript 1: Language Foundations (`ch08-lab-start-master/`)
- Nhúng mã JavaScript vào tài liệu HTML và làm quen với **Browser Console** để kiểm tra kết quả, theo dõi lỗi.
- Khai báo biến, phân biệt kiểu dữ liệu, xây dựng hàm tái sử dụng và áp dụng cấu trúc điều kiện, vòng lặp.
- Thao tác với các đối tượng dựng sẵn như `String`, `Date`, `Array` và tự định nghĩa `Object` để hiển thị dữ liệu động.

### 🔹 Lab 09 – JavaScript 2: DOM and Events (`ch09-lab-start-master/`)
- Truy xuất phần tử HTML thông qua cây DOM (`getElementById`, `querySelector`, `querySelectorAll`...) và điều hướng giữa các node.
- Thay đổi nội dung văn bản, thuộc tính HTML, định dạng CSS cũng như tạo mới hoặc xóa phần tử động.
- Lắng nghe và xử lý sự kiện (`load`, `click`, `mouseover`, `mouseout`, `submit`), gỡ lỗi listener bằng Chrome DevTools và kiểm tra tính hợp lệ của dữ liệu Form.

### 🔹 Lab 10 – JavaScript 3: jQuery (`ch10-lab-start-master/`)
- Tích hợp thư viện jQuery vào trang web và sử dụng các bộ chọn (Basic & Advanced Selectors) để truy xuất nhanh phần tử.
- Xử lý sự kiện ngắn gọn và thêm/sửa các phần tử DOM bằng phương thức của jQuery.
- Xây dựng các hiệu ứng hiển thị, hoạt ảnh (Animation) và thực hiện yêu cầu `GET` qua `jqXHR` để xử lý dữ liệu trả về.

---

## 5. Đường dẫn GitHub Pages

*(Thay `<ten-repository>` bằng tên repository thực tế của bạn trên GitHub)*

- **Trang chủ Portfolio:**  
  `https://ericloc112.github.io/<ten-repository>/JavaScript-Labs/`
- **Danh mục Lab 08:**  
  `https://ericloc112.github.io/<ten-repository>/JavaScript-Labs/ch08-lab-start-master/`
- **Danh mục Lab 09:**  
  `https://ericloc112.github.io/<ten-repository>/JavaScript-Labs/ch09-lab-start-master/`
- **Danh mục Lab 10:**  
  `https://ericloc112.github.io/<ten-repository>/JavaScript-Labs/ch10-lab-start-master/`

---

## 6. Hướng dẫn truy cập các bài thực hành

### Cách 1: Truy cập trực tuyến qua GitHub Pages (Khuyến nghị)
1. Mở đường dẫn **Trang chủ Portfolio** ở Mục 5 trên trình duyệt web.
2. Tại phần **Danh sách các bài thực hành Lab**, nhấn vào nút **Mở danh mục Lab 08**, **Lab 09** hoặc **Lab 10**.
3. Trong trang danh mục của từng Lab, chọn thẻ **Exercise** tương ứng để xem trực tiếp kết quả chạy bài thực hành.

### Cách 2: Chạy trực tiếp trên máy cá nhân (Local)
1. Clone hoặc tải repository về máy tính:
   ```bash
   git clone https://github.com/ericloc112/<ten-repository>.git
   ```
2. Mở thư mục `JavaScript-Labs` bằng **Visual Studio Code**.
3. Khởi chạy bằng tiện ích **Live Server** tại file `JavaScript-Labs/index.html` (đặc biệt cần dùng Live Server đối với các bài AJAX / GET Request ở Lab 10 để tránh chặn chính sách CORS của trình duyệt).