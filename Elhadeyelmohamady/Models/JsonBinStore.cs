
using System.Collections.Generic;

namespace BasetWeb.Models
{
    public class JsonBinStore
    {
        public List<CustomerOrder> Orders { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
    }
}
