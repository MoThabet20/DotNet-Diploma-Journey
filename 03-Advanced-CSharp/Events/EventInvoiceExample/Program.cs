namespace EventInvoiceExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Invoice oInvoice = new Invoice();
            Cashier cashier = new Cashier();
            Inventory inventory = new Inventory();

            oInvoice.InvoicePaid += cashier.ReleaseInvoice;
            oInvoice.InvoicePaid += inventory.Withdrow;

            oInvoice.Pay(1465);

            oInvoice.InvoiceCreated+= cashier.InvoiceCreated;
            oInvoice.InvoiceCreated+= inventory.CreateInventory;

            oInvoice.Create();

            InvoiceUpdatedArgs updatedArgs = new InvoiceUpdatedArgs();
            updatedArgs.Id = 1;
            updatedArgs.Name= "test";
            updatedArgs.Quantity = 5;
            updatedArgs.Description = "this is the best product";

            oInvoice.InvoiceUpdated += UpdateProduct;
            oInvoice.Update(updatedArgs);

        }
        static void UpdateProduct(object sender, InvoiceUpdatedArgs args)
        {
            Console.WriteLine($"Id :{args.Id}\n" +
                $"Name : {args.Name}\n" +
                $"Description : {args.Description}\n" +
                $"Quantity : {args.Quantity}\n");
        }
    }
}
