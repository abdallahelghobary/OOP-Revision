using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_C_Object_Initializers___Extension_Methods
{
    public static class StringExtension
    {
        public static string ToFirstUpper(this string str)
        {
            char[] charArray = str.ToCharArray();

            charArray[0] = char.ToUpper(charArray[0]);

            return new string(charArray);
        }
    }
}
