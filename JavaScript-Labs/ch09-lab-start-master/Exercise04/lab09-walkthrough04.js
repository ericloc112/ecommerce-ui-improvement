/* =========================================================
   EXERCISE 9.4 - SIMPLE EVENT HANDLING
   ========================================================= */

 // Xử lý sự kiện click trên nút #testButton để ẩn/hiện #content
// (Phiên bản: đổi class + chờ setTimeout trước khi đổi display)
function simpleHandler(event) {
  var content = document.getElementById("content");
  if (btn.innerHTML == "Hide") {
    btn.innerHTML = "Show";
    content.className = "makeItDisappear";
    // Đổi display sang none sau 1000ms (1 giây) để kịp hiệu ứng CSS transition
    setTimeout(function () {
      content.style.display = "none";
    }, 1000);
  } else {
    btn.innerHTML = "Hide";
    content.style.display = "block";
    // Đổi lại class sau 500ms (0.5 giây)
    setTimeout(function () {
      content.className = "makeItNormal";
    }, 500);
  }
}

var btn = document.getElementById("testButton");
btn.addEventListener("click", simpleHandler);

//  Đổi class ảnh #mainImage khi đưa chuột vào (mouseover)
var img = document.getElementById("mainImage");
img.addEventListener("mouseover", function (event) {
  img.className = "makeItGray";
});

// Khôi phục class ảnh #mainImage khi rê chuột ra ngoài (mouseout)
img.addEventListener("mouseout", function (event) {
  img.className = "makeItNormal";
});