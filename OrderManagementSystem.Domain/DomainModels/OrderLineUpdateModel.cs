using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Domain.DomainModels
{
    public class OrderLineUpdateModel
    {
        [Required]
        public int OrderLineId { get; set; }

        [Required]
        public int OrderId { get; set; }
        [Required]

        public string ProductName { get; set; } = string.Empty;

        [Required]
        public int Quantity { get; set; }
        [Required]

        public decimal UnitPrice { get; set; }

    }
}
