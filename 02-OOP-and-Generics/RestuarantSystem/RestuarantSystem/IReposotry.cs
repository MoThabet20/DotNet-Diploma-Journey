using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestuarantSystem
{
    internal interface IReposotry<t> where t : class
    {
        #region Methods
        public t Add(t entity);
        public t Update(t entity);
        public t Delete(int id);
        public List<t> GetAll();
        public t GetById(int id);
        #endregion
    }
}
