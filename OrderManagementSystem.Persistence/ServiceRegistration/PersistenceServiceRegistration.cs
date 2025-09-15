using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderManagementSystem.Application.RepositoryContracts;
using OrderManagementSystem.Persistence.OrderManDbContext;
using OrderManagementSystem.Persistence.RepositoryImplementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Persistence.ServiceRegistration
{
    public static class PersistenceServiceRegistration
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "appdata", "OrderManagementSystem.db");

            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

            services.AddDbContext<OrderManagementDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            var serviceProvider = services.BuildServiceProvider();

            var dbContext = serviceProvider.GetRequiredService<OrderManagementDbContext>();

            dbContext.Database.Migrate();

            services.AddScoped<IOrderLineRepositoryAsync, OrderLineRepositoryAsync>();
            services.AddScoped<IOrderRepositoryAsync, OrderRepositoryAsync>();

            return services;

        }
    }
}
