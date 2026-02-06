namespace task2;

public class OrderSystem
{
    public string ShopName{get;set;} = string.Empty;
    List<Order> orders = new List<Order>();

    public OrderSystem(){}
    public OrderSystem(string shopName)
    {
        ShopName = shopName;
    }
    public void AddOrder(Order order)
    {
        orders.Add(order);
    }
    public void CanselOrder(Order order)
    {
        var existing = orders.Find(o=>o.CustomerName == order.CustomerName);
        if(existing != null)
        {
            orders.Remove(existing);
        }
        else
        {
            Console.WriteLine("We do not have like this order.");
        }
    }

    public void AllTheOrdders()
    {
        Console.WriteLine($"The {this.ShopName} orders");
        foreach (var item in orders)
        {
            Console.WriteLine($"-- ID: {item.OrderId}, Customer: {item.CustomerName}, Amount: {item.TotalAmount}, Date: {item.DateTime} ");
        }
    }
}
