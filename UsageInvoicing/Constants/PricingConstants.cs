using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsageInvoicing.Constants
{
    internal class PricingConstants
    {
        public const int ApiThreshold = 10000;
        public const decimal ApiRateBelow = 0.01m;
        public const decimal ApiRateAbove = 0.008m;

        public const decimal StorageRate = 0.25m;
        public const decimal ComputeRate = 0.05m;
    }
}
