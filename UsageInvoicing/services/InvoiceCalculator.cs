using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsageInvoicing.Constants;
using UsageInvoicing.Models;

namespace UsageInvoicing.services
{
    internal class InvoiceCalculator
    {
        public  Invoice Calculate(UsageEntry usage)
        {
            decimal apiCost;

            if (usage.API_Calls <= PricingConstants.ApiThreshold)
            {
                apiCost = usage.API_Calls * PricingConstants.ApiRateBelow;
            }
            else
            {
                decimal baseCost =
                    PricingConstants.ApiThreshold * PricingConstants.ApiRateBelow;

                int extraCalls =
                    usage.API_Calls - PricingConstants.ApiThreshold;

                apiCost = baseCost +
                          (extraCalls * PricingConstants.ApiRateAbove);
            }

            decimal storageCost =
                (decimal)usage.Storage_GB * PricingConstants.StorageRate;

            decimal computeCost =
                usage.Compute_Minutes * PricingConstants.ComputeRate;

            return new Invoice
            {
                CustomerId = usage.CustomerId,
                ApiCost = apiCost,
                StorageCost = storageCost,
                ComputeCost = computeCost
            };
        }
    }
}
