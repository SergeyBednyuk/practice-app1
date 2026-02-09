using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using practice_app1.BLL.Mappers;
using practice_app1.BLL.Services;
using practice_app1.BLL.ServicesInterfases;
using practice_app1.BLL.Validators;

namespace practice_app1.BLL.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAutoMapper(cfg => { }, typeof(AuthorMappingProfile), typeof(BookMappingProfile));
        
        services.AddValidatorsFromAssemblyContaining<CreateAuthorDtoValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateAuthorDtoValidator>();
        
        services.AddScoped<IAuthorService, AuthorService>();
        
        return services;
    }
}