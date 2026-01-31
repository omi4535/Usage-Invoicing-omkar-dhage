using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace UsageInvoicing.Models
{

    public class UsageEntry
    {
        public string CustomerId { get; set; }
        public int API_Calls { get; set; }
        public double Storage_GB { get; set; }
        public int Compute_Minutes { get; set; }
    }


}
