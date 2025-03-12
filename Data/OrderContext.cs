using Microsoft.EntityFrameworkCore;
using simple_order_management_backend.Models;


namespace simple_order_management_backend.Data
{
    public class OrderContext : DbContext
    {
        public OrderContext(DbContextOptions<OrderContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }
    }
}
