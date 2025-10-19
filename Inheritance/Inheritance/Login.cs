using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Login
    {
        public string mail = "emil@code.edu.az";
        public string password = "12345";
        
      

        public Login(string inputm, string inputp)
        {

            if (String.Equals(mail , inputm) && String.Equals(password , inputp))
            {
                Console.WriteLine("Girish olundu");
            }
            else
            {
                Console.WriteLine("Mail ve ya shifre sehvdir!");
            }
        }
    }
}
