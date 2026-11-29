using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtensionMethods.EXMethods
{
    public static class IntExMethods
    {
        public static bool IsEven(this int value)
        {
            return value % 2 == 0;
        }
    }
}
