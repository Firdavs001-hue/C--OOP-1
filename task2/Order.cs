namespace task2;

public class Order
{
    public int OrderId{get;set;}
    public string CustomerName{get;set;} = string.Empty;
    public double TotalAmount{get;set;}
    public string DateTime{get;set;} = string.Empty;

    public Order(){}
    public Order(int id, string name, double amount, string time)
    {
        OrderId = id;
        CustomerName = name;
        TotalAmount = amount;
        DateTime = time;
    }
}
