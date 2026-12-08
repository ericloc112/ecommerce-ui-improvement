//  Duyệt tất cả childNodes của #stories và in thông tin nodeType ra Console
var stories = document.getElementById("stories");
for (var i = 0; i < stories.childNodes.length; i++) {
  console.log(
    "child " +
      i +
      " =" +
      stories.childNodes[i] +
      " nodeType=" +
      stories.childNodes[i].nodeType
  );
}
//  Đổi màu nền xanh lá cho các node con không phải text node (nodeType !== 3)
var stories = document.getElementById("stories");
for (var i = 0; i < stories.childNodes.length; i++) {
  console.log(
    "child " +
      i +
      " =" +
      stories.childNodes[i] +
      " nodeType=" +
      stories.childNodes[i].nodeType
  );
  if (stories.childNodes[i].nodeType !== 3) {
    stories.childNodes[i].style.backgroundColor = "green";
  }
}