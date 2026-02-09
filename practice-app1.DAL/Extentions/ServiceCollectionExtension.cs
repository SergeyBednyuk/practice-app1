using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using practice_app1.Domain.Data;

namespace practice_app1.Domain.Extentions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        var sqlConnectionStringBuilder = new SqlConnectionStringBuilder
        {
            
        };

        services.AddDbContext<LibraryDbContext>(opt =>
        {
            opt.UseSqlServer(sqlConnectionStringBuilder.ConnectionString);
        });

        return services;
    }
}