function order(product, price, quantity) {
  this.product = product;
  this.price = price;
  this.quantity = quantity;
  this.output = function () {
    document.write("<p>Product=" + this.product);
    document.write("<br>Price=" + this.price);
    document.write("<br>Quantity=" + this.quantity);
    document.write("<br>Total=" + this.calculateTotal());
  };
  this.calculateTotal = function () {
    return this.price * this.quantity;
  };
}

var orders = [
  new order("Self Portrait in a Straw Hat", 15, 2),
  new order("Untitled #23", 10, 4),
  new order("Girl with a Pearl Earring", 20, 1),
  new order("The Starry Night", 30, 2)
];

for (var i = 0; i < orders.length; i++) {
  orders[i].output();
}