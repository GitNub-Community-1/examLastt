namespace Domain;

public class Order
{
    public int id { get; set; }
    public int product_id { get; set; }
    public int quantity { get; set; }
    public decimal total_price { get; set; }
}
