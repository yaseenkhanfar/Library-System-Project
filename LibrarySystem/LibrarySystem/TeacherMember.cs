using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem
{
    internal class TeacherMember : Member
    {

        public TeacherMember(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
        }
        public override int GetMaxBorrowLimit()
        {
            return 5;
        }


    }
}
