window.addEventListener("load", function () {
  var form = document.forms["sampleForm"];
  if (!form) return;

  form.addEventListener("submit", function (event) {
    var hasError = false;
    var fields = form.querySelectorAll("input, textarea, select");

    for (var i = 0; i < fields.length; i++) {
      var val = fields[i].value.trim();
      if (val === "") {
        hasError = true;
        fields[i].style.borderColor = "red";
      } else {
        fields[i].style.borderColor = "";
      }
    }

    if (hasError) {
      event.preventDefault();
      alert("Vui lòng nhập đầy đủ thông tin bắt buộc trước khi gửi form.");
    }
  });
});