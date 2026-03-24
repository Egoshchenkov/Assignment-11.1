using System;
using System.Collections.Generic;
using System.Text;
using Assignment_11._1.Models;
using Assignment_11._1.Data;

namespace Assignment_11._1.Services
{
    public class CRUD : ICRUD
    {
        private BookContext _BookContext;
        public CRUD(BookContext productContext)
        {
            _BookContext = productContext;
        }
        public void AddProduct(Book product)
        {
            _BookContext.Books.Add(product);
            _BookContext.SaveChanges();
        }

        public void DeleteProduct(Book product)
        {
            _BookContext.Books.Remove(product);
            _BookContext.SaveChanges();
        }

        public Book GetProductById(int id)
        {
            return _BookContext.Books.Find(id);
        }

        public List<Book> GetProducts()
        {
            return _BookContext.Books.ToList();
        }

        public void UpdateProduct(Book product)
        {
            _BookContext.Books.Update(product);
            _BookContext.SaveChanges();
        }
    }
}
