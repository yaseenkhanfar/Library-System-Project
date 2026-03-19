using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem
{
    internal class Transaction
    {
        public int Id {  get; set; }
        public string BookTitle { get; set; }
        public string MemberName {  get; set; }
        public DateTime Date { get; set; } 
        public Type type { get; set; }
        

    }
}
