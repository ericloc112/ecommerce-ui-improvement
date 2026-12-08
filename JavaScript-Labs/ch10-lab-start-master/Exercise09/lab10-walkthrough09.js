$(function () {
  $("#consume").on("click", function () {
    $("#results").html("Loading...");

    $.get("data/sample.json", function (data) {
      $("#results").html(
        "<pre>" + JSON.stringify(data, null, 2) + "</pre>"
      );
    }).fail(function (xhr, status, error) {
      $("#results").html(
        "Request GET thất bại (" + status + "): kiểm tra đường dẫn dữ liệu hoặc xem tab Network (F12)."
      );
    });
  });
});