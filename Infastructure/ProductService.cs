using System;
using Dapper;
using Domain;

namespace Infastructure;

public class ProductService : IProductService
{
    DbContext connection;
    public ProductService()
    {
        connection = new DbContext();
    }
    public void CreateTable()
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "create table if not exists products(id serial primary key, name varchar, price decimal);";
        conn.Execute(query);
    }
    public void AddProduct(Product product)
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "insert into products(name,price) values(@name,@price);";
        conn.Execute(query, new { name = product.name, price = product.price });
    }
    public void UpdateProduct(int Id,decimal price)
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "update products set price = @pric where id = @id;";
        conn.Execute(query, new { pric = price, id = Id });
    }
    public void DeleteProduct(int Id)
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "delete from products where id = @id";
        conn.Execute(query, new { id = Id });
    }
    public List<Product> ShowProducts()
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "select * from products";
        var result = conn.Query<Product>(query).ToList();
        return result;
    }
    public void SHowAllOrderForProductId(int idd)
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = @"select o.id as order_id, o.product_id, o.quantity as quan, o.total_price as tprice, p.name as prname from orders o join products p on o.product_id = p.id where p.id = @id;";
        var result = conn.Query(query, new { id = idd }).ToList();
        foreach (var item in result)
        {
            Console.WriteLine($"Order ID: {item.order_id}, Product: {item.prname}, Quantity: {item.quan}, Total: {item.tprice}");
        }
    }
    public void ShowOrdersWhereTotalMore(decimal u)
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "select * from orders where total_price > @min;";
        var result = conn.Query<Order>(query, new { min = u }).ToList();
        Console.WriteLine($"--- Orders where total_price > {u} ---");
        foreach (var item in result)
        {
            Console.WriteLine($"ID: {item.id}, Product id: {item.product_id}, Quantity: {item.quantity}, Total price: {item.total_price}");
        }
    }
    public void ShowTotalSumOfAllOrders()
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "select sum(total_price) from orders;";
        decimal total = conn.ExecuteScalar<decimal>(query);
        Console.WriteLine($"--- Total sum of all orders: {total} ---");
    }

}
