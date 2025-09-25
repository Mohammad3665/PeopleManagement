using Entities;
using Microsoft.EntityFrameworkCore;
using PeopleManagement.Filters.ActionFilters;
using ServiceContracts;
using Services;

namespace PeopleManagement.StartupExtensions
{
    public static class ConfigureServicesExtension
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPersonsUpdaterService, PersonsUpdaterService>();
            services.AddScoped<IPersonsAdderService, PersonsAdderService>();
            services.AddScoped<IPersonsDeleterService, PersonsDeleterService>();
            services.AddScoped<IPersonsSorterService, PersonsSorterService>();
            services.AddScoped<IPersonsGetterService, PersonsGetterService>();

            services.AddDbContext<PersonsDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddControllersWithViews(options =>
            {
                //generic global Filter
                //options.Filters.Add<ResponseHeaderActionFilter>(5);
                var logger = services.BuildServiceProvider().GetRequiredService<ILogger<ResponseHeaderActionFilter>>();
                //global Filter with argument
                options.Filters.Add(new ResponseHeaderActionFilter("My-Key-From_Global", "My-Value-From-Global", 2));
            });

            services.AddHttpLogging(options =>
            {
                options.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestProperties
                | Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.ResponsePropertiesAndHeaders;
            });
            return services;
        }
    }
}
