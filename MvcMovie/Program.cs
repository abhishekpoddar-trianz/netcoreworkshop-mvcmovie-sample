
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Data.Entity.SqlServer;

namespace MvcMovie
{
    public class DefaultConnectionString
    {
        public string Value { get; }

        public DefaultConnectionString(string value)
        {
            Value = value;
        }
    }

    public class MovieDbConnectionString
    {
        public string Value { get; }

        public MovieDbConnectionString(string value)
        {
            Value = value;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection strings from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
// Register DbContext manually since we're using EF6 with .NET Core
            builder.Services.AddScoped<System.Data.Entity.DbContext>(provider => {
                // Connection strings will be configured via DI
                return null; // This should be replaced with actual DbContext instantiation
            });

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews();

            // Configure Entity Framework 6
            // EntityFramework 6 doesn't have an AddEntityFramework extension method in .NET Core
            // We'll configure it through the DbConfiguration class

            // Configure client validation
            builder.Services.AddMvc().AddViewOptions(options => {
                options.HtmlHelperOptions.ClientValidationEnabled = true;
            });

            // Register all services from the assembly
            var assembly = typeof(Program).Assembly;
            foreach (var type in assembly.GetTypes())
            {
                var interfaces = type.GetInterfaces();
                foreach (var iface in interfaces)
                {
                    if (!iface.IsGenericType && !type.IsAbstract && !type.IsInterface)
                    {
                        builder.Services.AddScoped(iface, type);
                    }
                }
            }

            // Register MVC controllers and filters
            builder.Services.AddMvc();

            // Add connection strings from Web.config
            var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=(LocalDb)\\MSSQLLocalDB;Initial Catalog=aspnet-MvcMovie-fefdc1f0-bd81-4ce9-b712-93a062e01031;Integrated Security=SSPI";
            var movieDbConnection = builder.Configuration.GetConnectionString("MovieDBContext")
                ?? "Data Source=(LocalDb)\\MSSQLLocalDB;Initial Catalog=aspnet-MvcMovie;Integrated Security=SSPI";

            builder.Services.AddSingleton(new DefaultConnectionString(defaultConnection));
            builder.Services.AddSingleton(new MovieDbConnectionString(movieDbConnection));

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Register areas if needed
            app.UseRouting();

            // Configure globalization settings from Web.config
            var supportedCultures = new[] { new CultureInfo("en-US") };
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en-US"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures
            });

            app.UseAuthorization();

            // Configure routes
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Register area routes if needed
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }
}