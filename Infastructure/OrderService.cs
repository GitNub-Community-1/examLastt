using System;
using Npgsql;
using Dapper;
using Domain;
namespace Infastructure;

public class OrderService
{
     DbContext connection;
    public OrderService()
    {
        connection = new DbContext();
    }
    public void CreateTable()
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "create table if not exists orders(id serial primary key, product_id int references products(id), quantity int,total_price decimal);";
        conn.Execute(query);
    }
    public void AddOrder(Order order)
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string qur = $"select price from products where id = {order.product_id}";
        decimal price = conn.QueryFirstOrDefault<decimal>(qur);
        decimal total = price * order.quantity;
        string query = "insert into orders(product_id, quantity, total_price) values(@pid, @quan, @total);";
        conn.Execute(query,new { pid = order.product_id, quan = order.quantity, total });
  }
    public void UpdateOrder(int Id,int quantity)
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "update orders set quantity = @quan where id = @id;";
        conn.Execute(query, new { quan = quantity, id = Id });
    }
    public void DeleteOrder(int Id)
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "delete from orders where id = @id;";
        conn.Execute(query, new { id = Id });
    }
    public List<Order> ShowOrders()
    {
        using var conn = connection.GetConnect();
        conn.Open();
        string query = "select * from orders";
        var result = conn.Query<Order>(query).ToList();
        return result;
    }
}
