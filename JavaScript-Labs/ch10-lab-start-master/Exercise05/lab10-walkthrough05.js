$(function () {
  // Tạo phần tử DOM mới
  var img = $('<img src="../images/art/thumbs/13030.jpg">');
  var panel = $('.panel');

  // Thử lần lượt các cách chèn dưới đây (bỏ comment từng dòng để test và giữ dòng cuối):
  // panel.after(img);
  // panel.before(img);
  // panel.append(img);
  // panel.prepend(img);
  // img.appendTo(panel);
  // img.prependTo(panel);
  img.insertBefore(panel);
});