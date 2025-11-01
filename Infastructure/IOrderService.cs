using System;
using Domain;

namespace Infastructure;

public interface IOrderService
{
    public void CreateTable();
    public void AddOrder(Order order);
    public void UpdateOrder(int Id,int quantity);
    public void DeleteOrder(int id);
    public List<Order> ShowOrders(); 
}
