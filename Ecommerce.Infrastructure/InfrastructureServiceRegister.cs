using Ecommerce.Domin.Contracts;
using Ecommerce.Infrastructure.Data;
using Ecommerce.Infrastructure.Data.Data.DataSeeding;
using Ecommerce.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Infrastructure
{
    public static class InfrastructureServiceRegister
    {
        public static IServiceCollection AddInfrastructureServices( this IServiceCollection service , IConfiguration configuration)
        {
            service.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            service.AddKeyedScoped<IDataSeeder, CatalogDataSeed>("Catalog"); 

            service.AddScoped<IUnitOfWork, UnitOfWork>();
            return service;
        }
    }
}
