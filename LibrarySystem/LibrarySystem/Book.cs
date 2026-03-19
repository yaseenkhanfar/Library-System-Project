using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace LibrarySystem
{
    internal class Book
    {
        public int Id {  get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }
        public bool IsBorrowed { get; set; }
        public Book(int id,string title,string author,double price) { 
        
            Id = id;
            Title = title;
            Author = author;
            Price = price;
        }

        public void display()
        {
            Console.WriteLine($"Id : {Id} |  Title : {Title} |  Author : {Author}");
            Console.WriteLine($"Price : {Price}$ |  IsBorrowed : {IsBorrowed}");
        }
       public Book(Book book) //copy constructor
        {
            Id = book.Id;
            Title = book.Title;
            Author = book.Author;
            Price = book.Price;
            IsBorrowed = book.IsBorrowed;
        }
    }
}
