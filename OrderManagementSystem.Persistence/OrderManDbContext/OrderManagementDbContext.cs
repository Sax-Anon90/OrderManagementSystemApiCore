using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Domain.DomainEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Persistence.OrderManDbContext
{
    public class OrderManagementDbContext : DbContext
    {
        public OrderManagementDbContext()
        {
            
        }

        public OrderManagementDbContext(DbContextOptions<OrderManagementDbContext> options) : base(options)
        {
            
        }

        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderLine> OrderLines { get; set; }
    }
}
