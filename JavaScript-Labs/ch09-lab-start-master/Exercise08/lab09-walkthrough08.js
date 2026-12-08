/* =========================================================
   EXERCISE 9.8 - FORM VALIDATION
   ========================================================= */

window.addEventListener("load", function () {
  var form = document.querySelector("form");
  if (!form) return;

  function setFieldState(field, isValid) {
    if (!field) return;
    field.style.borderColor = isValid ? "" : "red";
  }

  form.addEventListener("submit", function (event) {
    var errors = [];

    var nameInput = form.querySelector("[name='name']");
    var phoneInput = form.querySelector("[name='phone']");
    var emailInput = form.querySelector("[name='email']");
    var passInput = form.querySelector("[name='pass']");

    // 1. Kiểm tra Name không được để trống
    if (nameInput) {
      var nameOk = nameInput.value.trim().length > 0;
      setFieldState(nameInput, nameOk);
      if (!nameOk) errors.push("Vui lòng nhập Name.");
    }

    // 2. Kiểm tra Phone không để trống
    if (phoneInput) {
      var phoneVal = phoneInput.value.trim();
      var phoneOk = phoneVal.length >= 7;
      setFieldState(phoneInput, phoneOk);
      if (!phoneOk) errors.push("Vui lòng nhập Phone hợp lệ.");
    }

    // 3. Kiểm tra Email cơ bản
    if (emailInput) {
      var emailVal = emailInput.value.trim();
      var emailOk = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(emailVal);
      setFieldState(emailInput, emailOk);
      if (!emailOk) errors.push("Vui lòng nhập Email hợp lệ.");
    }

    // 4. Kiểm tra Password tối thiểu ký tự
    if (passInput) {
      var passOk = passInput.value.length >= 6;
      setFieldState(passInput, passOk);
      if (!passOk) errors.push("Password phải có ít nhất 6 ký tự.");
    }

    if (errors.length > 0) {
      event.preventDefault();
      alert(errors.join("\n"));
    }
  });
});