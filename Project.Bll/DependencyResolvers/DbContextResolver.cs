using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Project.Dal.ContextClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Bll.DependencyResolvers
{
    public static class DbContextResolver
    {
        public static void AddDbContextService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<MyContext>(opt =>
                opt.UseSqlServer(
                        configuration.GetConnectionString("MyConnection"),
                        b => b.MigrationsAssembly("Project.Dal")
                    )
                   .UseLazyLoadingProxies()
            );
        }
    }
}
