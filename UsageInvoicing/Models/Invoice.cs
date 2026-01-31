using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsageInvoicing.Models
{
    internal class Invoice
    {
        public string CustomerId { get; set; }
        public decimal ApiCost { get; set; }
        public decimal StorageCost { get; set; }
        public decimal ComputeCost { get; set; }

        public decimal Total => ApiCost + StorageCost + ComputeCost;




       

    }
}
