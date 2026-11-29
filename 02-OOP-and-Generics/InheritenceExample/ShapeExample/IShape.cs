using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeExample
{
    public interface IShape
    {
        #region Properties
        string Name { get; }
        #endregion

        #region Methods
        public void Area();
        public void Permeiter();
        #endregion
    }
}
