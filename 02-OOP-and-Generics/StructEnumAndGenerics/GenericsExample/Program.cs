namespace GenericsExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDataAccess<Customer> _DataAccess;
            //execute sql implementation
            _DataAccess= new SqlDataAccess<Customer>();
            _DataAccess.Add(new Customer());
            
            //execute orcale implementation
            _DataAccess = new OrcalDataAccess<Customer>();
            _DataAccess.Add(new Customer());

        }
    }
}
