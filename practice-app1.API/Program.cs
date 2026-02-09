using DAL.Extensions;
using practice_app1.API.Middlewares;
using practice_app1.BLL.Extensions;

namespace practice_app1.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        //Add practice_app1.DAL and BLL extensions classes registration
        builder.Services.AddDataAccessLayer(builder.Configuration);
        builder.Services.AddBusinessLogicLayer(builder.Configuration);

        builder.Services.AddControllers();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        
        // builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();
        
        //Custom global exception middleware 
        app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
        
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(options => 
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Library API v1");
                options.RoutePrefix = string.Empty; // Makes Swagger load at the root URL (localhost:port/)
            });
        }
        
        // app.UseHttpsRedirection();

        app.UseAuthorization();
        
        app.MapControllers();

        app.Run();
    }
}