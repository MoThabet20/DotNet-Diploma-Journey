using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Struct
{
    struct Item : IReposotiry
    {
        #region Properties
        public int _id;
        public int Id
        {
            set { _id = value; }
            get { return _id; }
        }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        #endregion

        #region Methods
        //private methods
        void PrintItem()
        {

        }
        //override
        public override string ToString()
        {
            return $"Item id : {_id},   Item name: {Name}";
        }

        public void Add()
        {
            
        }
        #endregion

        #region Constructor Options
        public Item()
        {
          Id = 0 ;
          Name = "Item";
        }
        public Item(decimal price)
        {
            Price = price;
        }
        #endregion
    }
}
