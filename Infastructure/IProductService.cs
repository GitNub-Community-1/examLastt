using System;
using Domain;

namespace Infastructure;

public interface IProductService
{
    public void CreateTable();
    public void AddProduct(Product product);
    public void UpdateProduct(int Id,decimal price);
    public void DeleteProduct(int id);
    public List<Product> ShowProducts(); 
}
