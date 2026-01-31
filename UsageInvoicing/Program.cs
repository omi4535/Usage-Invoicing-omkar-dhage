using System.Text.Json;
using UsageInvoicing.Models;
using UsageInvoicing.services;

namespace UsageInvoicing
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            InputLoader inputloader = new InputLoader();
            InvoiceCalculator invoiceCalculator = new InvoiceCalculator();
            InvoicePrinter invoicePrinter = new InvoicePrinter();
            
            string filePath = args.Length > 0
            ? args[0]
            : "usage-data.json";

            List<UsageEntry>  Usage = inputloader.Load(filePath);

            Console.WriteLine(new string('-', 30));
            foreach (UsageEntry usage in Usage)
            {
                Invoice  invoice = invoiceCalculator.Calculate(usage);
                InvoicePrinter.Print(usage ,invoice);
            }


        }


     
    }
}
