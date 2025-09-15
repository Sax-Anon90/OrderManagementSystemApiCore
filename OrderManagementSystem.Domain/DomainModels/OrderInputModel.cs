using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Domain.DomainModels
{
    public class OrderInputModel
    {
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
    }
}
