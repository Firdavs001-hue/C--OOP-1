using task2;

Order order1 = new Order(1, "Apple", 1, "16.01.26");
Order order2 = new Order(2, "Cake", 3.2, "16.01.26");
Order order3 = new Order(3, "Coffee", 1.3, "16.01.26");

OrderSystem orderSystem = new OrderSystem("Monetka");
orderSystem.AddOrder(order1);
orderSystem.AddOrder(order2);
orderSystem.AddOrder(order3);

orderSystem.AllTheOrdders();

orderSystem.CanselOrder(order2);

orderSystem.AllTheOrdders();