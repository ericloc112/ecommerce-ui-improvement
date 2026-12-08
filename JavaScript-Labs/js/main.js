// Chuyển đổi giao diện Sáng / Tối
const themeToggle = document.getElementById("themeToggle");
if (themeToggle) {
  themeToggle.addEventListener("click", function () {
    document.body.classList.toggle("drak");
    const isDark = document.body.classList.contains("dark");
    themeToggle.textContent = isDark ? "Giao diện sáng" : "Giao diện tối";
  });
}

// Bộ lọc hiển thị kiến thức theo từng Lab
const filterButtons = document.querySelectorAll(".filter-btn");
const skillBoxes = document.querySelectorAll(".skill-box");

filterButtons.forEach(function (btn) {
  btn.addEventListener("click", function () {
    filterButtons.forEach(function (b) {
      b.classList.remove("active");
    });
    btn.classList.add("active");

    const target = btn.getAttribute("data-filter");
    skillBoxes.forEach(function (box) {
      if (target === "all" || box.getAttribute("data-lab") === target) {
        box.classList.remove("hidden");
      } else {
        box.classList.add("hidden");
      }
    });
  });
});

// Đếm số từ đoạn tự đánh giá (mục 3.5 yêu cầu khoảng 100-150 từ)
const evalEl = document.getElementById("evalContent");
const countDisplay = document.getElementById("wordCountDisplay");
if (evalEl && countDisplay) {
  const evalText = evalEl.textContent.trim();
  const words = evalText.split(/\s+/).filter(Boolean);
  countDisplay.textContent =}
