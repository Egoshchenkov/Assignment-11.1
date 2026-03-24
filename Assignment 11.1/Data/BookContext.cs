using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Assignment_11._1.Models;

namespace Assignment_11._1.Data
{
    public class BookContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public BookContext(DbContextOptions<BookContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(GetProducts());
        }
        private Book[] GetProducts()
        {
            return new Book[]
            {
                new Book
                {
                    ISBN=1,
                    Name="Harry Potter",
                    AuthorName="Rowling",
                    Description="Wizards"
                },
            };

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }
}
