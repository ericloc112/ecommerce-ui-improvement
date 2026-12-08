$(function () {
  var preview = $('<div id="preview"></div>').css({
    position: "absolute",
    display: "none",
    "z-index": 9999,
    background: "#fff",
    border: "1px solid #ccc",
    padding: "6px",
    "box-shadow": "0 2px 8px rgba(0,0,0,0.2)"
  });
  $("body").append(preview);

  $("img").not("#preview img")
    .on("mouseenter", function (e) {
      var title = $(this).attr("alt") || $(this).attr("title") || "";
      var src = $(this).attr("src");

      $(this).stop(true, true).fadeTo(400, 0.4);

      preview
        .html('<img src="' + src + '" style="max-width:250px;display:block;"><span style="display:block;margin-top:4px;font-size:12px;">' + title + '</span>')
        .css({
          top: e.pageY + 15 + "px",
          left: e.pageX + 15 + "px"
        })
        .stop(true, true)
        .fadeIn(400);
    })
    .on("mousemove", function (e) {
      preview.css({
        top: e.pageY + 15 + "px",
        left: e.pageX + 15 + "px"
      });
    })
    .on("mouseleave", function () {
      $(this).stop(true, true).fadeTo(400, 1.0);
      preview.stop(true, true).fadeOut(300);
    });
});