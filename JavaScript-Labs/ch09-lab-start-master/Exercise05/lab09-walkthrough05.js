// this variable has global scope
var boxClass = 'movingDiv';

function outputBox(num) {
   var box = "<div class='" + boxClass + "' id='div" + num + "'>";
   box += "This is div " + num;
   box += "</div>";
   return box;
}

/* =========================================================
   EXERCISE 9.5 - RESPONDING TO LOAD EVENTS
   ========================================================= */

// Thử truy cập #div1 trực tiếp (chưa đợi load)
// Bỏ comment 2 dòng dưới nếu bạn muốn quan sát lỗi khi truy cập sớm trước khi trang load xong:
// var divToGet = document.getElementById("div1");
// alert(divToGet.innerHTML);

// Đưa code vào bên trong sự kiện "load" của window
// Chỉ chạy sau khi toàn bộ trang và tài nguyên đã tải xong
window.addEventListener("load", function () {
  var divToGet = document.getElementById("div1");
  alert(divToGet.innerHTML);
});