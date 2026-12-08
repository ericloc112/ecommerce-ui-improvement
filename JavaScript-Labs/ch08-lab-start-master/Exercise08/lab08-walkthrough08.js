var boxClass = 'movingDiv';

function outputBox(num) {
  var box = "<div class='" + boxClass + "' id='div" + num + "'>";
  box += "This is div " + num;
  box += "</div>";
  return box;
}

for (var i = 1; i <= 5; i++) {
  document.write(outputBox(i));
}
