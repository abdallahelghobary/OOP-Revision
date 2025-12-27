using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_C_Object_Initializers___Extension_Methods
{
    public static class RectangleExtension
    {
       public static int CalculatePermtier(this Rectangle rec1)
        {
            return 2* (rec1.Width * rec1.Hieght);
        }

    }
}
