# Bài Tập Thực Hành CSS Cơ Bản — Lab 04

Repository lưu trữ các bài thực hành CSS cơ bản (Exercise 4.1 – 4.13) và trang tổng hợp bài tập cá nhân.

---

## 1. Thông tin sinh viên

* **Họ và tên:** Lê Trí Lộc
* **Mã số sinh viên:** 87232020170
* **Lớp học phần:** 26C3INF50902701
* **GitHub cá nhân:** [github.com/ericloc112](https://github.com/ericloc112)

---

## 2. Mục tiêu thực hiện Lab 04

* Làm quen và vận dụng các cách gắn CSS vào trang HTML (inline, embedded và external stylesheet).
* Nắm vững hệ thống bộ chọn (selectors) từ cơ bản đến nâng cao: thẻ, class, id, thuộc tính, pseudo-class và bộ chọn ngữ cảnh.
* Hiểu cách hoạt động của **Cascade** và **Specificity** (thứ tự ưu tiên quy tắc CSS) khi nhiều style cùng tác động lên một phần tử.
* Thực hành căn chỉnh bố cục, khoảng cách và khung hiển thị bằng **CSS Box Model** (`margin`, `border`, `padding`) kết hợp CSS Reset.
* Áp dụng định dạng màu nền, ảnh nền, CSS sprites, đơn vị kích thước chữ (`px`, `em`, `rem`), font chữ và định dạng đoạn văn vào giao diện web thực tế.

---

## 3. Cấu trúc thư mục

```text
CSS-CoBan/
├── index.html                  # Trang chủ giới thiệu và điều hướng toàn bộ bài tập
├── README.md                   # Tài liệu mô tả dự án
├── css/                        # Thư mục chứa các file định dạng CSS
│   ├── index.css               # CSS cho trang chủ index.html
│   ├── lab04-exercise03.css    # CSS cho Exercise 4.3
│   ├── lab04-exercise04.css    # CSS cho Exercise 4.4
│   ├── lab04-exercise05.css    # CSS cho Exercise 4.5
│   ├── lab04-exercise06.css    # CSS cho Exercise 4.6
│   ├── lab04-exercise07.css    # CSS cho Exercise 4.7
│   ├── lab04-exercise08.css    # CSS cho Exercise 4.8
│   ├── lab04-exercise09.css    # CSS cho Exercise 4.9
│   ├── lab04-exercise10.css    # CSS cho Exercise 4.10
│   ├── lab04-exercise11.css    # CSS cho Exercise 4.11
│   ├── lab04-exercise12.css    # CSS cho Exercise 4.12
│   └── lab04-exercise13.css    # CSS cho Exercise 4.13
├── images/                     # Thư mục chứa hình ảnh, icon, cờ và sprite
│   ├── flags/                  # Ảnh quốc kỳ
│   ├── social/                 # Ảnh/sprite biểu tượng mạng xã hội
│   ├── square/                 # Bộ ảnh vuông minh họa địa điểm
│   ├── avatar.jpg              # Ảnh đại diện sinh viên
│   ├── central-park.jpg        # Ảnh Central Park cỡ vừa
│   ├── glyphicons-halflings.png # Ảnh sprite icon
│   ├── gray-gradient.gif       # Ảnh nền gradient
│   └── large-central-park.jpg  # Ảnh Central Park cỡ lớn
└── lap04/                      # Thư mục chứa các trang HTML bài thực hành
    ├── lab04-exercise01.html
    ├── lab04-exercise02.html
    ├── lab04-exercise03.html
    ├── lab04-exercise04.html
    ├── lab04-exercise05.html
    ├── lab04-exercise06.html
    ├── lab04-exercise07.html
    ├── lab04-exercise08.html
    ├── lab04-exercise09.html
    ├── lab04-exercise10.html
    ├── lab04-exercise11.html
    ├── lab04-exercise12.html
    └── lab04-exercise13.html