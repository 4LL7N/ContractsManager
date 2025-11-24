using ContactsManager.Core.Domain.IdentityEntities;
using CRUDExample.Filters.ActionFilters;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repositories;
using RepositoryContracts;
using ServiceContracts;
using Services;

namespace CRUDExample
{
    public static class ConfigureServicesExtension
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {

            using var provider = services.BuildServiceProvider();
            var env = provider.GetRequiredService<IWebHostEnvironment>();

            services.AddTransient<ResponseHeaderActionFilter>();

            //it adds controllers and views as services
            services.AddControllersWithViews(options =>
            {
                

                
                var logger = services.BuildServiceProvider().GetRequiredService<ILogger<ResponseHeaderActionFilter>>();
                options.Filters.Add(new ResponseHeaderActionFilter(logger)
                {
                    Key = "My-Key-Global",
                    Value = "My-Value-Global",
                    Order = 2
                });

                //bring this here from AccountController to have it globally
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

            });

            services.AddHttpLogging(options =>
            {
                // Minimal config
                options.LoggingFields = HttpLoggingFields.RequestPropertiesAndHeaders |
                                        HttpLoggingFields.ResponsePropertiesAndHeaders;
            });


            services.AddScoped<ICountriesRepository, CountriesRepository>();

            services.AddScoped<IPersonsRepository, PersonsRepository>();


            services.AddScoped<ICountriesGetterService, CountriesGetterService>();
            services.AddScoped<ICountriesAdderService, CountriesAdderService>();

            // this is OCP principle with Interaface Segregation
            //we wanted changes in PersonsGetterService to have few excel fields and as solid principles suggest we should not change the existing class
            //so we made copy of original class and made changes what we fanted and than added in services instead of original class
            //services.AddScoped<IPersonsGetterService, PersonsGetterService>();
            services.AddScoped<IPersonsGetterService, PersonsGetterServiceWithFewExcelFields>();

            //this is for PersonsGetterServiceWithFewExcelFields
            services.AddScoped<PersonsGetterService, PersonsGetterService>();

            // this is OCP principle with inheritance
            //services.AddScoped<IPersonsGetterService, PersonsGetterServiceChild>();


            
            services.AddScoped<IPersonsAdderService, PersonsAdderService>();
            services.AddScoped<IPersonsDeleterService, PersonsDeleterService>();
            services.AddScoped<IPersonsUpdaterService, PersonsUpdaterService>();
            services.AddScoped<IPersonsSorterService, PersonsSorterService>();

            services.AddTransient<PersonsListActionFilter>();

            if (!env.IsEnvironment("Test"))
            {

               services.AddDbContext<ApplicationDbContext>(options => { options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")); });
            }

            //emable identity in this project
            services.AddIdentity<ApplicationUser, ApplicationRole>((options) =>
            {
                options.Password.RequiredLength = 5;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireDigit = false;
                options.Password.RequiredUniqueChars = 3;
            })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders()
                .AddUserStore<UserStore<ApplicationUser, ApplicationRole,ApplicationDbContext,Guid>>()
                .AddRoleStore<RoleStore<ApplicationRole, ApplicationDbContext,Guid>>();

            services.AddAuthorization(options =>
            {
                //enforces authorization policy (user must be authenticated) for all controllers and actions by default
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();

                // adding authorization check on logged in user ,logged in user should no have acces on login or register page
               options.AddPolicy("NotAuthenticated", policy =>
               {
                   policy.RequireAssertion(context => !context.User.Identity!.IsAuthenticated);
               });
            });
            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
            });
            return services;
        }
    }
}
