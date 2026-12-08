$(function () {
  var loader = $(".animLoading").hide();

  $("#consume").on("click", function () {
    $("#results ul").empty();
    loader.show();

    var url = "https://jsonplaceholder.typicode.com/users";

    $.ajax({
      url: url,
      method: "GET",
      dataType: "json"
    })
      .done(function (data, textStatus, jqXHR) {
        $.each(data, function (index, item) {
          $("#results ul").append(
            "<li>" + (item.name || item.title || JSON.stringify(item)) + "</li>"
          );
        });
        console.log("Done:", jqXHR.status, textStatus);
      })
      .fail(function (jqXHR, textStatus, errorThrown) {
        $("#results ul").append(
          "<li>Lỗi (" + jqXHR.status + "): " + textStatus + (errorThrown ? " - " + errorThrown : "") + "</li>"
        );
      })
      .always(function () {
        loader.hide();
        console.log("jqXHR request finished.");
      });
  });
});