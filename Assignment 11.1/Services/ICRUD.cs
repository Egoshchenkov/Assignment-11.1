using System;
using System.Collections.Generic;
using System.Text;
using Assignment_11._1.Data;
using Assignment_11._1.Models;


namespace Assignment_11._1.Services
{
    public interface ICRUD
    {
        void AddProduct(Book product);
        List<Book> GetProducts();
        Book GetProductById(int id);
        void UpdateProduct(Book product);
        void DeleteProduct(Book product);
    }
}
