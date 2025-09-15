using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Domain.DomainEntities
{
    public class OrderLine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderLineId { get; set; } 

        public int OrderId { get; set; } 

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; } 

        public decimal UnitPrice { get; set; } 

        public decimal LineTotal { get; set; } 

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = null!;
    }
}
