using Autofac;
using Autofac.Extensions.DependencyInjection;
using BDK.Backend.Business.DependencyResolvers;
using BDK.Backend.Core.CrossCuttingConcerns;
using BDK.Backend.Core.DependencyResolvers;
using BDK.Backend.Core.Extensions;
using BDK.Backend.Core.Middleware.Error;
using BDK.Backend.Core.Middleware.Jwt;
using BDK.Backend.Core.Middleware.Request;
using BDK.Backend.Core.Middleware.Security;
using BDK.Backend.Core.Utilities.IoC;
using BDK.Backend.Core.Utilities.Security.Encryption;
using BDK.Backend.Core.Utilities.Security.Jwt;
using BDK.Backend.DataAccess.Concrete.Contexts;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.OData.NewtonsoftJson;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Formatting.Json;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);


var appConfig = builder.Configuration.GetSection("Application");

var applicationName = appConfig.GetValue<string>("Name");

Log.Logger = new LoggerConfiguration()
   .ReadFrom.Configuration(builder.Configuration)
   .Enrich.FromLogContext()
   .Enrich.WithThreadId()
   .Enrich.WithThreadName()
   .Enrich.WithExceptionDetails()
   .Enrich.WithProperty("Application", applicationName)
   .MinimumLevel.Override("Quartz", LogEventLevel.Error)
   .Destructure.ByTransforming<EntityEntry>(e => new { e.Entity.GetType().Name, State = e.State })
   .Filter.ByExcluding(c => c.Properties.Any(p => p.Value.ToString().Contains("EntityEntry")))
   .WriteTo.File(
       formatter: new JsonFormatter(),
       path: Directory.GetCurrentDirectory() + "/DataLogs/paratic-logs-.json",
       rollingInterval: RollingInterval.Day,
       fileSizeLimitBytes: 500000000,
       rollOnFileSizeLimit: true)
       .WriteTo.Conditional(e =>
       {
           return false;
       }, cfg => cfg.File("logs/warnings.txt")
//,(configuration) => configuration.Email(new EmailSinkOptions()
//{
//   From = "info@polynomtech.com",
//   Port = 587,
//   Credentials = new NetworkCredential("info@polynomtech.com", "besiktas2019.!"),
//   To = ["huseyin@finekra.com",],
//})
).CreateLogger();

builder.Host.UseSerilog();

var conteinerBuilder = new ContainerBuilder();
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(conteinerBuilder =>
    {
        conteinerBuilder.RegisterModule(new AutofacBusinessModule());
    });

var connectionString = builder.Configuration.GetConnectionString("ConnectionString");
builder.Services.AddDbContext<BDKContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddCors(options =>
{
    var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();
    options.AddDefaultPolicy(builder => builder.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials().SetIsOriginAllowedToAllowWildcardSubdomains());
});

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BDK Api", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description =
            "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header
                        },
                        new List<string>()
                    }
                });

    c.TagActionsBy(api =>
    {
        //if (api.GroupName != null)
        //{
        //    return new[] { api.GroupName };
        //}

        if (api.ActionDescriptor is ControllerActionDescriptor controllerActionDescriptor)
        {
            return new[] { controllerActionDescriptor.ControllerName };
        }

        throw new InvalidOperationException("Unable to determine tag for endpoint.");
    });

    //odata meta verilerini ve get methodlarýn duplicationýný engeller. Endpointlerin görünmesi için GroupName de dolu olmalý.
    c.DocInclusionPredicate((docName, apiDesc) =>
    {
        if (apiDesc.RelativePath.Contains('$')) return false;
        if (!apiDesc.TryGetMethodInfo(out MethodInfo methodInfo)) return false;
        //if (string.IsNullOrEmpty(apiDesc.GroupName)) return false;
        if (string.IsNullOrEmpty(apiDesc.HttpMethod)) return false;

        return true;
    });

    //odata post putdan gelen duplicationý temizler.
    c.ResolveConflictingActions(x => x.FirstOrDefault());

    //var paraticPlatinumXmlPath = Directory.GetCurrentDirectory() + "/ParaticPlatinum.xml";
    //c.IncludeXmlComments(paraticPlatinumXmlPath);
    //var entitiesXmlPath = Directory.GetCurrentDirectory() + "/Entities.xml";
    //c.IncludeXmlComments(entitiesXmlPath);
    c.EnableAnnotations();
});
builder.Services.AddSwaggerGenNewtonsoftSupport();

builder.Services.AddEndpointsApiExplorer();

var contractResolver = new DefaultContractResolver
{
    NamingStrategy = new CamelCaseNamingStrategy()
};
builder.Services.AddControllers()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    options.SerializerSettings.ContractResolver = contractResolver;
                    options.UseCamelCasing(true);
                }).AddOData(
                options => options.Select().Filter().OrderBy().Expand().Count().SetMaxTop(null).AddRouteComponents(
                routePrefix: "api",
                model: GetEdmModel()))
                .AddODataNewtonsoftJson();

builder.Services.AddControllers();


var tokenOptions = builder.Configuration.GetSection("TokenOptions").Get<TokenOptions>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidIssuer = tokenOptions.Issuer,
                        ValidAudience = tokenOptions.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(tokenOptions.SecurityKey),
                        ClockSkew = TimeSpan.FromMinutes(2)
                    };
                });

var assemblies = AppDomain.CurrentDomain.GetAssemblies().ToList();
var assembly = Assembly.Load("BDK.Backend.Business");
assemblies.Add(assembly);
var assemblyArray = assemblies.ToArray();

builder.Services.AddAutoMapper(assemblyArray);

builder.Services.AddDependencyResolvers(
[
                new CoreModule()
]);


builder.Services.AddHttpClient();

var app = builder.Build();


#region Configure

ServiceTool.Create(app.Services);

var cultureInfo = new CultureInfo("en-US");
cultureInfo.NumberFormat.CurrencyDecimalSeparator = ".";
cultureInfo.NumberFormat.NumberDecimalSeparator = ".";

// Configure the Localization middleware
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultureInfo),
    SupportedCultures = new List<CultureInfo>
                {
                    cultureInfo,
                },
    SupportedUICultures = new List<CultureInfo>
                {
                    cultureInfo,
                }
});

app.UseMiddleware<ExceptionMiddleware>();

//app.UseAllElasticApm(Configuration)

app.UseHttpsRedirection();
app.UseODataQueryRequest();
app.UseRouting();
app.UseCors();

app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1 API"));

app.UseMiddleware<SecurityMiddleware>();

app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("LogType", (int)LogType.Request);

        var isUserExist = httpContext.User.FindFirstValue(CustomClaimTypes.TenantId) != null;
        diagnosticContext.Set("User", isUserExist ? new TokenUserInfo
        {
            UserId = Guid.Parse(httpContext.User.FindFirstValue(CustomClaimTypes.UserId)),
            UserName = httpContext.User.FindFirstValue(CustomClaimTypes.UserName),
            Email = httpContext.User.FindFirstValue(CustomClaimTypes.UserEmail),
            TenantId = Guid.Parse(httpContext.User.FindFirstValue(CustomClaimTypes.TenantId)),
            TenantName = httpContext.User.FindFirstValue(CustomClaimTypes.TenantName)
        } : null, isUserExist);
        if (httpContext.Request.QueryString.HasValue)
        {
            diagnosticContext.Set("QueryString", httpContext.Request.QueryString.Value);
        }
    };
});


app.UseMiddleware<RequestMiddleware>();
app.UseMiddleware<JwtMiddleware>();

//app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

#endregion Configure

static IEdmModel GetEdmModel()
{
    var odataBuilder = new ODataConventionModelBuilder();
    odataBuilder.EnableLowerCamelCase();
    odataBuilder.EntitySet<UserVm>("User");
    odataBuilder.EntitySet<ProgressPaymentVm>("ProgressPayment");
    odataBuilder.EntitySet<DefinitionVm>("Definition");
    odataBuilder.EntitySet<ExpenseVm>("Expense");
    odataBuilder.EntitySet<SteelConcreteVm>("SteelConcrete");
    odataBuilder.EntitySet<InventoryTrackingVm>("InventoryTracking");
    odataBuilder.EntitySet<InventoryReportVm>("InventoryReport");
    odataBuilder.EntitySet<TaskManagementVm>("TaskManagement");
    odataBuilder.EntitySet<EmployeeDefinitionVm>("EmployeeDefinition");
    odataBuilder.EntitySet<TimeSheetVm>("TimeSheet");
    odataBuilder.EntitySet<FileManagementVm>("FileManagement");
    odataBuilder.EntitySet<PeriodicInspectionVm>("PeriodicInspection");
    odataBuilder.EntitySet<DocumentVm>("Document");
    
    return odataBuilder.GetEdmModel(); 
}