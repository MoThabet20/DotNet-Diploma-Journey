using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessingGame
{
    internal class EasyLevel : IGameLevel
    {
       public  List<string> Questions { get;  } = new List<string>() 
        { "10 - 5",
          "1 + 6",
            "2 - 3",
            "4 + 5",
            "8 - 6"
        };

        public  List<int> Answers { get;} = new List<int>() 
        { 5, 7, -1, 9, 2 };
    }
}
