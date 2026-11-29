namespace CashingService
{
    internal class DataCash<t>:ICashing<t>
    {
        Dictionary<string, t> Data;
        
        #region Constructors
        public DataCash()
        {
            Data = new Dictionary<string, t>();
        }
        #endregion

        #region Methods
        public void Add(string key, t value)
        {
            if (string.IsNullOrEmpty(key))
                Data[key] = value;
        }

        public t GetData(string key)
        {
            if (string.IsNullOrEmpty(key) || !Data.ContainsKey(key))
                new ArgumentException();

            return Data[key];
        }
        #endregion
    }
}
