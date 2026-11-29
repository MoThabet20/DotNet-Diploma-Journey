using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsExample
{
    internal interface IDataAccess<T>
    {
        #region Methods
        public bool Add(T entity);
        public bool Update(T entity);
        public bool Delete(T entity);
        #endregion
    }
}
