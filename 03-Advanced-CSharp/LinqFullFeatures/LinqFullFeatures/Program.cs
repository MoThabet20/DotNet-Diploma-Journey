using System.Text.Json;

namespace LinqFullFeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region LINQ Features

            var orders = LoadData();

            ////first element
            //var first = orders.First();//with exception if not found element
            //var firstOrNull = orders.FirstOrDefault();//return null if not found

            ////last element
            //var last = orders.Last();
            //var lastOrDefault = orders.LastOrDefault();

            ////Singal
            ////var singal = orders.Single(x=>x.OrderID==1);
            //var singalOrDefault = orders.SingleOrDefault(x => x.ItemID == 1);

            ////filter
            //var electromicsElements = orders.Where(x => x.ItemCategoryy == "Electronics").FirstOrDefault();

            //var stringStartFilter = orders.Where(a => a.IttemName.StartsWith("Organic")).OrderBy(a => a.ItemCategoryy).ThenBy(a => a.Price).ToList();

            //var queryitems = from o in orders
            //                 where o.IttemName.StartsWith("Organic")
            //                 orderby o.ItemCategoryy
            //                 select o;


            //var stringEndWith = orders.Where(a => a.IttemName.EndsWith("Salad")).ToList();

            //var stringContains = orders.Where(a => a.IttemName.Contains("Salad")).ToList();
            //var gmailAccounts = orders.Where(a => a.CustomerEmail.Contains("gmail")).ToList();
            //var egyptionOrders = orders.Where(a => a.Country == "Egypt" && a.Price > 300).ToList();

            //var projection = orders.Where(a => a.Price < 60).Select(x => new
            //{
            //    x.IttemName,
            //    x.ItemCategoryy,
            //}).ToList();

            ////Distinct
            //var categories = orders.Select(a => a.ItemCategoryy).Distinct().ToList();

            //var Customer = orders.Select(a => a.CustomerName).Distinct().ToList();

            //var items = orders.Select(a => new Item
            //{
            //    ItemId = a.ItemID,
            //    Itemcategory = a.ItemCategoryy,
            //    ItemName = a.IttemName
            //}).Distinct().ToList();

            //var countries = orders.Select(a => a.Country).OrderBy(a => a).Distinct().ToList();

            ////all and any
            ////all item must to be true --->return true
            //bool allHasPrice = orders.All(a => a.Price > 0);
            ////if it found at least one item true---> return true
            //bool anyHasCointry = orders.Any(a => a.Country != null);

            ////aggregation
            ////Sum,Count,Min,Max,Average

            //var sumPrice = orders.Where(x => x.ItemCategoryy == "Electronics").Sum(a => a.Price);
            //var countOrders = orders.Where(x => x.Country == "China").Count();
            //var averagePrices = orders.Average(a => a.Price);
            //var mimimum = orders.Min(a => a.Price);
            //var maxmium = orders.Max(a => a.Price);

            ////Grouping
            //var chiniesOrderPrice = orders.GroupBy(x => x.Country)
            //    .Select(x => new
            //    {
            //        Country = x.Key,
            //        totalPrice = x.Sum(a => a.Price),
            //    }).OrderBy(a => a.Country).ToList();

            #endregion


            #region Tasks for me 
            //Task1
            var EgyptionOrders = orders.Where(x => x.Country == "Egypt").
                Select(a => new
                {
                    ID = a.OrderID,
                    CustomerName = a.CustomerName,
                    Price = a.Price,
                }).OrderByDescending(p=>p.Price).ToList();
                
            //Task2
            var expensiveElectronics= orders.Where(a=>a.ItemCategoryy=="Electronics"
            &&a.Price>500).Select(a=>new
            {
                ItemName = a.IttemName,
                Price=a.Price,
                CustomerName =a.CustomerName,
            }).OrderByDescending(p => p.Price).ToList();

            //Task3
            var customersWithLargeOrders =orders.Where(a=>a.Quantity>20).Select(a=> new
            {
                CustomerName = a.CustomerName,
                ItemName = a.IttemName,
                Quantity = a.Quantity,
            }).OrderByDescending(p => p.Quantity).ToList();

            //Task4
            var discountItemsSummary = orders.Where(a=>a.Discount>0.5m)
                .Select(a=>new
                {
                    CustomerName = a.CustomerName,
                    ItemName = a.IttemName,
                    FinalPrice = (a.Price*a.Quantity)-a.Discount
                }).OrderBy(a=>a.FinalPrice).ToList();

            //Task7
            var totalRevenue = orders.GroupBy(a => a.ItemCategoryy).Select(a=> new
            {
                Category = a.Key,
                TotalRevenue = a.Sum(w=>w.Quantity*w.Price-w.Discount)
                
            }).OrderByDescending(p => p.TotalRevenue).ToList();

            //Task8
            var averageDiscountPreCountry = orders.OrderByDescending(p => p.Discount).
                GroupBy(a => a.Country)
                .Select(a => new
            {
                Country = a.Key,
                AverageDicount = a.Average(w =>w.Discount)

            }).ToList();

            //Task9
            var customerPurchase = orders.GroupBy(a => a.CustomerEmail).Select(a => new
            {
                CustomerEmail = a.Key,
                TotalSpent = a.Sum(z => z.Quantity * z.Price - z.Discount),
                TotalOrders = a.Count(),
                CustomerName = a.First().CustomerName

            }).ToList();

            //Task10
            var categoryperformance = orders.GroupBy(a => a.ItemCategoryy).Select(a => new
            {
                CustomerEmail = a.Key,
                TotalSpent = a.Sum(z => z.Quantity * z.Price - z.Discount),
                TotalOrders = a.Count(),
                CustomerName = a.First().CustomerName

            }).ToList();

            #endregion
        }

        static List<OrderRecord> LoadData()
        {
            var json = File.ReadAllText("C:\\Users\\Thabet\\source\\repos\\LinqFullFeatures\\LinqFullFeatures\\data.json");
            var orders = JsonSerializer.Deserialize<List<OrderRecord>>(json);

            return orders;
        }
    }
}
