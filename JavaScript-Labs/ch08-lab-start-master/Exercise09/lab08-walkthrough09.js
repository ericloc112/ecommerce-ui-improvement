var isCanadian = true;

function calculateTax(amount, tax) {
  return amount * tax();
}

function calculateTotal(price, quantity) {
  var amount = price * quantity;
  return calculateTax(amount, function () {
    if (isCanadian) {
      return 0.05;
    } else {
      return 0.0;
    }
  });
}
var total = calculateTotal(15, 2);
document.write("$" + total.toFixed(2));