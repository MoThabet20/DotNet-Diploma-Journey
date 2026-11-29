using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsExample
{
    internal class OrcalDataAccess<T>:IDataAccess<T>
    {
        #region Properties
        public T Status { get; set; }
        List<T> list;
        T[] arr;
        #endregion

        #region Constructors
        public OrcalDataAccess()
        {
            list = new List<T>();
            arr = new T[10];
        }
        public OrcalDataAccess(T item)
        {

        }


        #endregion

        #region Methods
        public bool Add(T entity)
        {
            return true;
        }

        public bool Update(T entity)
        {
            return true;
        }

        public bool Delete(T entity)
        {
            return true;
        }
        #endregion
    }
}
