using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessingGame
{
    internal class NextLevel:IGameLevel
    {
        public List<string> Questions { get; } = new List<string>()
        { "4 - 3",
          "10 + 2",
            "8 * 6",
            "7 - 4",
            "5 * 6"
        };

        public List<int> Answers { get; } = new List<int>()
        { 1, 12, 48, 3, 30 };
        
    }
}
