var daysOfWeek = new Array("Mon", "Tue", "Wed", "Thr", "Fri");

daysOfWeek.push("Sat");
daysOfWeek.unshift("Sun");

document.write("<table border='1'>");
document.write("<tr>");
for (var i = 0; i < daysOfWeek.length; i++) {
  if (daysOfWeek[i].length >= 4) {
    document.write("<th><em>" + daysOfWeek[i] + "</em></th>");
  } else {
    document.write("<th>" + daysOfWeek[i] + "</th>");
  }
}
document.write("</tr>");

var day = 1;
while (day <= 30) {
  document.write("<tr>");
  for (var col = 0; col < 7; col++) {
    if (day <= 30) {
      document.write("<td>" + day + "</td>");
      day++;
    } else {
      document.write("<td>&nbsp;</td>");
    }
  }
  document.write("</tr>");
}
document.write("</table>");

