using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsageInvoicing.Models;

namespace UsageInvoicing.services
{
    internal class InvoicePrinter
    {
        public static void Print(UsageEntry usage, Invoice invoice)
        {
            Console.WriteLine($"Invoice for Customer: {usage.CustomerId}");
            Console.WriteLine(new string('-', 30));
            Console.WriteLine($"API Calls: {usage.API_Calls} calls -> ${invoice.ApiCost:F2}");
            Console.WriteLine($"Storage: {usage.Storage_GB} GB -> ${invoice.StorageCost:F2}");
            Console.WriteLine($"Compute Time: {usage.Compute_Minutes} minutes -> ${invoice.ComputeCost:F2}");
            Console.WriteLine(new string('-', 30));
            Console.WriteLine($"Total Due: ${invoice.Total:F2}");
            Console.WriteLine();
        }
    }
}
