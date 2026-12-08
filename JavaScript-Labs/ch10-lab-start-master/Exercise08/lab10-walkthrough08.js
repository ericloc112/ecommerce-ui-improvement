$(function () {
  $("#commandLine button").on("click", function () {
    $("#box")
      .animate({
        left: "+=150px",
        width: "200px",
        height: "200px",
        opacity: 0.6
      }, 800)
      .animate({
        top: "+=80px",
        width: "120px",
        height: "120px",
        opacity: 1
      }, 800);
  });
});