using Domain;
using Infastructure;
using Npgsql;
using Dapper;

var prs = new ProductService();
var ods = new OrderService();
while (true)
{
    System.Console.WriteLine("---------- CRUD System MiniShop ----------");
    System.Console.WriteLine("1 - Create table Product");
    System.Console.WriteLine("2 - Create table Orders");
    System.Console.WriteLine("3 - Add Product");
    System.Console.WriteLine("4 - Add Order");
    System.Console.WriteLine("5 - Update Product");
    System.Console.WriteLine("6 - Update Order");
    System.Console.WriteLine("7 - Delete Product");
    System.Console.WriteLine("8 - Delete Order");
    System.Console.WriteLine("9 - Show Products");
    System.Console.WriteLine("10 - Show Orders");
    System.Console.WriteLine("11 - Show all orders product by product id");
    System.Console.WriteLine("12 - Show all orders by total_price on");
    System.Console.WriteLine("13 - Show sum of all total_price");
    System.Console.Write("Choose option: ");
    string option = Console.ReadLine();
    switch (option)
    {
        case "1":
            System.Console.WriteLine("Table Creat mode on!");
            prs.CreateTable();
            System.Console.WriteLine("Table Succefully Creat!");
            break;
        case "2":
            System.Console.WriteLine("Table Creat mode on!");
            ods.CreateTable();
            System.Console.WriteLine("Table succefully Creat!");
            break;
        case "3":
            System.Console.WriteLine("Addating mode is on");
            System.Console.Write("Past name of product: ");
            string a = Console.ReadLine();
            System.Console.Write($"Past price for product {a}: ");
            decimal b = decimal.Parse(Console.ReadLine());
            Product product = new Product() { name = a, price = b };
            prs.AddProduct(product);
            System.Console.WriteLine("Product Added Succefully!");
            break;
        case "4":
            System.Console.WriteLine("Addating mode is on");
            System.Console.Write("Past Product id: ");
            int c = int.Parse(Console.ReadLine());
            System.Console.Write($"Past quantity for this order: ");
            int d = int.Parse(Console.ReadLine());
            Order order = new Order() { product_id = c, quantity = d };
            ods.AddOrder(order);
            System.Console.WriteLine("Order Added Succefully!");
            break;
        case "5":
            System.Console.WriteLine("Updating mode is on");
            System.Console.Write("Past id of Product: ");
            int id = int.Parse(Console.ReadLine());
            System.Console.Write("Past new price for product: ");
            decimal price = decimal.Parse(Console.ReadLine());
            prs.UpdateProduct(id, price);
            System.Console.WriteLine("Product Update succefully!");
            break;
        case "6":
            System.Console.WriteLine("Updating mode is on");
            System.Console.Write("Past id of Order: ");
            int Id = int.Parse(Console.ReadLine());
            System.Console.Write("Past new quantity for order: ");
            int quan = int.Parse(Console.ReadLine());
            ods.UpdateOrder(Id, quan);
            System.Console.WriteLine("Update succefully!");
            break;
        case "7":
            System.Console.WriteLine("Deleting mode is on!");
            System.Console.WriteLine("Past id of product for deleting");
            int k = int.Parse(Console.ReadLine());
            prs.DeleteProduct(k);
            System.Console.WriteLine($"Deleting product by id {k} is succefully!");
            break;
        case "8":
            System.Console.WriteLine("Deleting mode is on!");
            System.Console.WriteLine("Past id of order for deleting");
            int l = int.Parse(Console.ReadLine());
            ods.DeleteOrder(l);
            System.Console.WriteLine($"Deleting order by id {l} is succefully!");
            break;
        case "9":
            System.Console.WriteLine("Show mode is on!");
            System.Console.WriteLine("This is you result: ");
            var result = prs.ShowProducts();
            foreach (var item in result)
            {
                System.Console.WriteLine($"ID: {item.id}, Name: {item.name}, Price: {item.price}");
            }
            break;
        case "10":
            System.Console.WriteLine("Show mode is on!");
            System.Console.WriteLine("This is you result: ");
            var rest = ods.ShowOrders();
            foreach (var item in rest)
            {
                System.Console.WriteLine($"ID: {item.id}, Product id: {item.product_id}, Quantity: {item.quantity}, Total price: {item.total_price}");
            }
            break;
        case "11":
            System.Console.WriteLine("Show by product id on!");
            System.Console.WriteLine("Past product id: ");
            int g = int.Parse(Console.ReadLine());
            prs.SHowAllOrderForProductId(g);
            System.Console.WriteLine("Succefully!");
            break;
        case "12":
            System.Console.WriteLine("Show Orders Where Total More is on");
            System.Console.WriteLine("Past price: ");
            decimal pricec = decimal.Parse(Console.ReadLine());
            prs.ShowOrdersWhereTotalMore(pricec);
            System.Console.WriteLine("Succefully!");
            break;
        case "13":
            System.Console.WriteLine("Show Total Sum Of All Orders is on!");
            System.Console.WriteLine("Your result: ");
            prs.ShowTotalSumOfAllOrders();
            break;
    }
}