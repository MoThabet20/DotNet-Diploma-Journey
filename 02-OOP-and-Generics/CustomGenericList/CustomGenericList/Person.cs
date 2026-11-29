using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomGenericList
{
    public class Person :IComparable<Person>
    {
        #region Properties
        public int Id { get; set; }
        public string Name { get; set; }

        public int CompareTo(Person? other)
        {
            if (other == null) return 1;
            return this.Id.CompareTo(other.Id);
        }
        #endregion

        #region Methods

        #endregion

        #region Constructor Options
        #endregion
    }
}
