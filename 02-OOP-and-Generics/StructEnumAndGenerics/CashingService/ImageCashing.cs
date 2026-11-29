using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CashingService
{
    internal class ImageCashing<t> : ICashing<t>
    {
        Dictionary<string, t> _Cash;
        public void Add(string dkey, t value)
        {
            if (string.IsNullOrEmpty(key))
                _Cash[key] = value;
        }

        public t GetData(string key)
        {
            if (string.IsNullOrEmpty(key) || !_Cash.ContainsKey(key))
                new ArgumentException();

            return _Cash[key];
        }
    }
}
