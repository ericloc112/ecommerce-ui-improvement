/* =========================================================
   EXERCISE 9.3 - MODIFYING THE DOM
   ========================================================= */

//  Tạo một thẻ <p> chứa đoạn chữ mới và thêm vào cuối khối #first
var first = document.getElementById("first");
var text = document.createTextNode("this is programmatically created");
var p = document.createElement("p");
p.appendChild(text);
first.appendChild(p);

// Xóa phần tử có id="deleteThisOne" khỏi danh sách cha có id="iconList"
var icons = document.getElementById("iconList");
icons.removeChild(document.getElementById("deleteThisOne"));
