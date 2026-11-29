using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventInvoiceExample
{
    public class Invoice
    {
        public EventHandler<int> InvoicePaid;
        public EventHandler InvoiceCreated;
        public EventHandler<InvoiceUpdatedArgs> InvoiceUpdated;

        //Pay method
        public void Pay(int InvoiceId)
        {
            OnPayCompleted(InvoiceId);
        }

        public void Create()
        {
            OnCreated();
        }

        public void Update(InvoiceUpdatedArgs invoice)
        {
            OnUpdated(invoice);
        }
        //OnPay method
        void OnPayCompleted(int InvoiceId)
        {
            InvoicePaid?.Invoke(this,InvoiceId);
        }
         void OnCreated()
        {
            InvoiceCreated?.Invoke(this,EventArgs.Empty);
        }

        void OnUpdated(InvoiceUpdatedArgs invoice)
        {
             
            InvoiceUpdated?.Invoke(this, invoice);
        }
    }
}
