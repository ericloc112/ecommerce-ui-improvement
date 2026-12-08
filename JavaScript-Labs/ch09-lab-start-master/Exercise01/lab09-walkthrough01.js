/* =========================================================
   EXERCISE 9.1 - BASIC DOM SELECTION
   Ghi chú: Vì nhiều bước cùng ghi hoặc nối nội dung vào #msgArea,
   bạn có thể tạm comment (//) từng khối để quan sát riêng từng bước.
   ========================================================= */

//Đổi trực tiếp nội dung HTML của #pageTitle không cần biến trung gian
var msg = document.getElementById("msgArea");
msg.value = "here is some text";
var title = document.getElementById("pageTitle");
title.innerHTML = "New Title";
document.getElementById("pageTitle").innerHTML = "Nội dung dược đổi trực tiếp";
msg.value = document.getElementById("first").innerHTML;
msg.value = document.getElementById("first").innerText;
msg.value = "My class is " + msg.getAttribute("class");
var elem = document.getElementsByTagName("textarea");
elem[0].value = "selected by tag name";
var spans = document.getElementsByTagName("span");
for (var i = 0; i < spans.length; i++) {
  document.getElementById("msgArea").value += "\n" + spans[i].innerText;
}
document.getElementById("msgArea").value = "";
var counts = document.getElementsByClassName("count-number");
for (var i = 0; i < counts.length; i++) {
  document.getElementById("msgArea").value += "\n" + counts[i].innerText;
}
var psFirst = document.querySelector("#first p");
document.getElementById("msgArea").value = psFirst.innerHTML;
var psAll = document.querySelectorAll("#first p");
for (var i = 0; i < psAll.length; i++) {
  document.getElementById("msgArea").value += psAll[i].innerHTML + "\n";
}

document.getElementById("msgArea").setAttribute("class", "hidden");

document.getElementById("features").style.backgroundColor = "green";
