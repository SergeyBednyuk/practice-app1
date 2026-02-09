using DAL.Data;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DAL.Extensions;

public static class ServicesCollectionExtension
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        var builder = new SqlConnectionStringBuilder();
        
        builder.DataSource = configuration["DB_HOST"] ?? @"DESKTOP-OK7F2S4\SQLEXPRESS";
        builder.InitialCatalog = configuration["DB_NAME"] ?? "LibraryPracticeDB";
        builder.IntegratedSecurity = true; // Because it is just for local run
        builder.TrustServerCertificate = true;

        services.AddDbContext<LibraryDbContext>(options => { options.UseSqlServer(builder.ConnectionString); });

        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IAuthorRepository, AuthorRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        return services;
    }
}