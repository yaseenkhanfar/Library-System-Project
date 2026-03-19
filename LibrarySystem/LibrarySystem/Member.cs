using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem
{
    internal abstract class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone {  get; set; }
        public Book[] BorrowedBooks {  get; set; }
        public int BorrowIndex {  get; set; }

        public Member()
        {
            BorrowedBooks = new Book[this.GetMaxBorrowLimit()+1];
            BorrowIndex = 0;
        }
        public void BorrowBook(Book book)
        {
            BorrowedBooks[BorrowIndex] = new Book(book);
            BorrowIndex++;
        }
        public void ReturnBook(Book book)//undone
        {
            int j=0 ;//borrow index to be removed
            for (; j < BorrowedBooks.Length; j++)
            {
                if (BorrowedBooks[j].Id == book.Id)
                    break;
            }
            Book[] newBooks = new Book[BorrowedBooks.Length];//this is the only way i found to delete elements in the array
            int k = 0;
            while (BorrowedBooks[k] != null)
            {
                if (k != j) // j : the index of returned book
                {
                    newBooks[k] = new Book(BorrowedBooks[k]);
                }
                k++;
            }
            k = 0;
            while (newBooks[k] != null)
            {
                BorrowedBooks[k] = new Book(newBooks[k]);
                k++;
            }
            BorrowIndex--;
        }
        public abstract int GetMaxBorrowLimit();

        public static bool operator >(Member member1, Member member2)
        {
            if (member1.BorrowIndex > member2.BorrowIndex) return true;
            return false;
        }
        public static bool operator <(Member member1, Member member2)
        {
            if (member2.BorrowIndex > member1.BorrowIndex) return true;
            return false;
        }
        public static int operator +(Member member1, Member member2)
        {
           return member1.BorrowIndex + member2.BorrowIndex;
        }

    }
}
