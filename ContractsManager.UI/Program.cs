using Entities;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepositoryContracts;
using ServiceContracts;
using Services;
using Serilog;
using CRUDExample.Filters.ActionFilters;
using Microsoft.AspNetCore.Mvc.Filters;
using CRUDExample;
using CRUDExample.Middleware;

var builder = WebApplication.CreateBuilder(args);




//Logging
//builder.Host.ConfigureLogging(loggingProvider =>
//{
//    loggingProvider.ClearProviders();
//    loggingProvider.AddConsole();
//});

//Serilog librery configuration
builder.Host.UseSerilog((HostBuilderContext context,IServiceProvider services, LoggerConfiguration loggerConfiguration) =>
{
    loggerConfiguration
    // read configuartion settings from built-in Iconfiguartion
    .ReadFrom.Configuration(context.Configuration)
    //read out current app`s services and make them available to serilog
    .ReadFrom.Services(services);
});


builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddEventLog();

builder.Services.ConfigureServices(builder.Configuration);
//take all this code in ConfigureServiceExtension and call all of them with configureService
//builder.Services.AddTransient<ResponseHeaderActionFilter>();

////it adds controllers and views as services
//builder.Services.AddControllersWithViews(options =>
//{
//    //options.Filters.Add<ResponseHeaderActionFilter>(5)

//    //not needed after making it attribute/ needed it again if we use IFilterFactor
//    var logger = builder.Services.BuildServiceProvider().GetRequiredService<ILogger<ResponseHeaderActionFilter>>();

//    //options.Filters.Add<ResponseHeaderActionFilter>();

//    //options.Filters.Add(new ResponseHeaderActionFilter(logger, "key-from-global", "value-from-global",2));

//    //change this to normal add after changing it to iFilterFactory
//    //options.Filters.Add(new ResponseHeaderActionFilter("key-from-global", "value-from-global",2));
//    options.Filters.Add(new ResponseHeaderActionFilter(logger)
//    {
//        Key = "My-Key-Global",
//        Value = "My-Value-Global",
//        Order = 2
//    });



//});

//builder.Services.AddHttpLogging(options =>
//{
//    // Minimal config
//    options.LoggingFields = HttpLoggingFields.RequestPropertiesAndHeaders |
//                            HttpLoggingFields.ResponsePropertiesAndHeaders;
//});


//builder.Services.AddScoped<ICountriesRepository, CountriesRepository>();
//builder.Services.AddScoped<IPersonsRepository, PersonsRepository>();
//builder.Services.AddScoped<ICountriesService, CountriesService>();
//builder.Services.AddScoped<IPersonsService, PersonsService>();

//builder.Services.AddDbContext<PersonsDbContext>(options => { options.UseSqlServer(builder.Configuration["ConnectionString:DefaultConnection"]); });
//if (builder.Environment.IsEnvironment("Test") == false)
//{

//    builder.Services.AddDbContext<ApplicationDbContext>(options => { options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")); });
//}

//builder.Services.AddTransient<PersonsListActionFilter>();
//Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=PersonsDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False

var app = builder.Build();

app.UseSerilogRequestLogging();

//app.Logger.LogDebug("debug-message");
//app.Logger.LogInformation("Inforamtion-message");
//app.Logger.LogWarning("warning-message");
//app.Logger.LogError("Error-message");
//app.Logger.LogCritical("Critical-message");


app.UseHttpLogging();


if(builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    //built in exception handling middleware
    app.UseExceptionHandler("/Error");
    //custom exception handling middleware
    app.UseExceptionHandlingMiddleware();
}

if (!app.Environment.IsDevelopment())
{
    //turns http request to https request
    app.UseHsts();//add HSTS header
    app.UseHttpsRedirection();
}

if (builder.Environment.IsEnvironment("Test") == false)
{

Rotativa.AspNetCore.RotativaConfiguration.Setup("wwwroot", wkhtmltopdfRelativePath:"Rotativa");
}
app.UseRouting();//Identify the endpoint
app.UseAuthentication();//Reading Identity cookie
app.UseAuthorization();//validates access permissions of the user
app.UseStaticFiles();
app.MapControllers();//Execute the endpoint and filter pipline

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Home}/{action=Index}"
        );
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller}/{action}"
        );
});

app.Run();
public partial class Program { } // make the auto-generated Program accessible programatically