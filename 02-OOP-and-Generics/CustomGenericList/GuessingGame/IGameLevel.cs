using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessingGame
{
    public interface IGameLevel
    {
        List<string> Questions { get; }
        List<int> Answers { get; }
    }
}
