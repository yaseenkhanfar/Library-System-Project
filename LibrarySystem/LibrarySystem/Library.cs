using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace LibrarySystem
{
    internal class Library : IFineCalculator
    {
        public Book[] Books {  get; set; }
        public Member[] Members { get; set; }
        public Transaction[]  Transactions { get; set; }
        public static int TotalBorrowedBooks {  get; set; }
        public int BookCount;
        public int MemberCount;
        public int TransactionCount;

        public Library(int BooksCapacity,int MemebersCapacity,int TransactionsCapacity)
        {
            Books = new Book[BooksCapacity];
            Members = new Member[MemebersCapacity];
            Transactions = new Transaction[TransactionsCapacity];
        }     
        public bool AddBook(Book book)
        {
            if (Books.Length == BookCount+1) {
                Console.WriteLine("Cannot Add new Books ,Library is Full !");
                return false;
            }
            Books[BookCount] = book;
            BookCount++;
            return true;
        }
        public bool AddMember(Member member)
        {
            if (Members.Length == MemberCount + 1)
            {
                Console.WriteLine("Cannot Add new Members ,Library Members are Full !");
                return false;
            }
            Members[MemberCount] = member;
            MemberCount++;
            return true;
        }
        public bool BorrowBook(int memberId, int bookId)
        {
            
            int i = 0, j = 0;
            for (; i < Members.Length; i++) {//find the member , book and find if its borrowed or not in this library
                if (Members[i].Id == memberId)
                {
                    for (; j < Books.Length; j++) {
                        if (Books[j].Id == bookId)
                        {
                            if (Books[j].IsBorrowed)
                            {
                                Console.WriteLine("Sorry , The book is already Borrwed");
                                return false;
                            }
                            if (Members[i].GetMaxBorrowLimit() == Members[i].BorrowIndex)
                            {
                                Console.WriteLine($"The Member Reaches The Maximum Borrow Limit !");
                                return false;
                            }
                            Members[i].BorrowBook(Books[j]);
                            goto End;//the break & the return will not work here
                        }     
                    }
                }         
            }
        End:
            Books[j].IsBorrowed = true;
            Transactions[TransactionCount] = new Transaction()
            {
                Id = TransactionCount + 1,
                BookTitle = Books[j].Title,
                MemberName = Members[i].Name,
                Date = DateTime.Now,
                type = Type.Borrow
            };
            if (Transactions.Length == TransactionCount + 1)
            {
                Console.WriteLine("Cannot Add new Transactions ,Library is Full of Transactions !");
                return false;
            }
            TransactionCount++;
            Book[] newBooks = new Book[Books.Length];
            int k = 0;
            while (Books[k] != null)//to delete the element that has been borrowed
            {
                if (k != j)
                {
                    newBooks[k] = new Book(Books[k]);
                }
                k++;
            }
            k = 0;
            while (newBooks[k] != null)
            {
                Books[k] = new Book(newBooks[k]);    
                k++;
            }

            TotalBorrowedBooks++;
            
            return true;
        }

        public bool ReturnBook(int memberId, int bookId,int days)//undone
        {

            int i = 0, j = 0;
            for (; i < Members.Length; i++)
            {
                if (Members[i].Id == memberId)
                {
                    for (; j < Books.Length; j++)
                    {
                        if (Books[j].Id == bookId)
                        {

                            Members[i].ReturnBook(Books[j]);
                            goto End;

                        }

                    }
                }
            }
        End:
            Books[j].IsBorrowed = false;
            Transactions[TransactionCount] = new Transaction()
            {
                Id = TransactionCount + 1,
                BookTitle = Books[j].Title,
                MemberName = Members[i].Name,
                Date = DateTime.Now,
                type = Type.Return
            };
            if (Transactions.Length == TransactionCount + 1)
            {
                Console.WriteLine("Cannot Add new Transactions ,Library is Full of Transactions !");
                return false;
            }
            TransactionCount++;
            IFineCalculator.CalculateFine(days);
            int x = 0;
            while (Books[x] != null)//to return the element in the library
            {
                x++; 
            }
            Books[x] = Books[j];

            return true;
        }
        public void PrintTransactions()
        {
            for (int i = 0; i < TransactionCount; i++) {
                Console.WriteLine($"Id : {Transactions[i].Id} | bookTitle : {Transactions[i].BookTitle} | MemberName : {Transactions[i].MemberName} |");
                Console.WriteLine($"Date : {Transactions[i].Date} | Type : {Transactions[i].type}");
            }
        }
    }
}
