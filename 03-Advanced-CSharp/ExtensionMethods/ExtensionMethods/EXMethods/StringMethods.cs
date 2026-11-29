using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtensionMethods.EXMethods
{
    public static class StringMethods
    {
       public static  string[] SplitLines(this string data)
        {
            //intialize a new char[] to sve the new verse
            List<string> words = new List<string>();
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] != '\n')
                    builder.Append(data[i]);
                else
                {
                    if (builder.Length > 0)
                    {

                        words.Add(builder.ToString());
                        builder.Clear();
                    }
                }
            }
            if (builder.Length > 0)
                words.Add(builder.ToString());

            return words.ToArray();

        }

    }
}
