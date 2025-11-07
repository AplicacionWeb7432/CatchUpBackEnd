using catchupplatform.News.Application.CommandServices;
using catchupplatform.News.Application.QueryServices;
using catchupplatform.News.Domain.Repositories;
using catchupplatform.News.Domain.Servicies;
using catchupplatform.News.Infrastructure.Repositories;
using catchupplatform.Shared.Domain.Repositories;
using catchupplatform.Shared.Infrastructure.EFC.Configuration;
using catchupplatform.Shared.Infrastructure.EFC.Repositories;
using catchupplatform.Shared.Infrastructure.Interfaces.ASP.Configuration;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddLocalization();
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.EnableAnnotations());

if (builder.Environment.IsDevelopment())
    builder.Services.AddDbContext<AppDbContext>(
        options =>
        {
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            if (connectionString is null)
                throw new Exception("La cadena de conexón a la base de datos no está configurada.");

            options.UseMySQL(connectionString)
                .LogTo(Console.WriteLine, LogLevel.Information)
                .EnableSensitiveDataLogging()
                .EnableDetailedErrors();
        }
    );
else if (builder.Environment.IsProduction())
            builder.Services.AddDbContext<AppDbContext>(
                options =>
                {
                    var configuration = new ConfigurationBuilder()
                        .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                        .AddEnvironmentVariables()
                        .Build();
                    var connectionStringTemplate = configuration.GetConnectionString("DefaultConnection");
                    if (string.IsNullOrEmpty(connectionStringTemplate) )
                        throw new Exception("La cadena de conexón a la base de datos no está configurada.");

                    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);
                    if (string.IsNullOrEmpty(connectionString))
                        throw new Exception("la cadena no esta configurada");
                    options.UseMySQL(connectionString)
                        .LogTo(Console.WriteLine, LogLevel.Information)
                        .EnableSensitiveDataLogging()
                        .EnableDetailedErrors();
                }
            );
            
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IFavoriteSourceRepository, FavoriteSourceRepository>();
            builder.Services.AddScoped<IFavoriteSourceQueryService, FavoriteSourceQueryService>();
            builder.Services.AddScoped<IFavoriteSourceCommandService, FavoriteSourceCommandService>();
            
            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<AppDbContext>();
                context.Database.EnsureCreated();
            }
            
            app.UseSwagger();
            app.UseSwaggerUI();
            


// Localization Configuration
            var supportedCultures = new[] { "en", "en-US", "es", "es-PE" };
            var localizationOptions = new RequestLocalizationOptions()
                .SetDefaultCulture(supportedCultures[3])
                .AddSupportedCultures(supportedCultures)
                .AddSupportedUICultures(supportedCultures);
            localizationOptions.ApplyCurrentCultureToResponseHeaders = true;
            app.UseRequestLocalization(localizationOptions);

            app.UseHttpsRedirection();
            
            app.UseAuthorization(); 
            
            app.MapControllers();
            app.Run();