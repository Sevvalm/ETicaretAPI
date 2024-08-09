using Serilog;
using System.Text;
using System.Data;
using Serilog.Core;
using Serilog.Context;
using ETicaretAPI.SignalR;
using System.Security.Claims;
using ETicaretAPI.Persistence;
using ETicaretAPI.Application;
using Serilog.Sinks.MSSqlServer;
using ETicaretAPI.Infrastructure;
using ETicaretAPI.API.Extensions;
using FluentValidation.AspNetCore;
using System.Collections.ObjectModel;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.HttpLogging;
using ETicaretAPI.Infrastructure.Filters;
using ETicaretAPI.Application.Validators.Products;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ETicaretAPI.Infrastructure.Services.Storage.Azure;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
policy.WithOrigins("http://localhost:4200", "https://localhost:4200").AllowAnyHeader().AllowAnyMethod().AllowCredentials().AllowCredentials()
));


var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

var columnOptions = new ColumnOptions
{
    AdditionalColumns = new Collection<SqlColumn>
            {
                new SqlColumn { ColumnName = "user_name", DataType = SqlDbType.NVarChar, DataLength = 128 }
            }
};
Logger log = new LoggerConfiguration()
    .WriteTo.Seq(builder.Configuration["Seq:serverURL"])
    .WriteTo.Console() // Konsola loglama yap
    .WriteTo.File("logs/log.txt") // logs/log.txt dosyasına loglama yap
    .WriteTo.MSSqlServer(
        connectionString: configuration.GetConnectionString("DefaultConnection"),
        sinkOptions: new MSSqlServerSinkOptions { TableName = "logs", AutoCreateSqlTable = true }, // "logs" adında tablo oluştur
        columnOptions: columnOptions)
    .Enrich.FromLogContext()
    .MinimumLevel.Information() // Minimum log seviyesi
    .CreateLogger();


builder.Host.UseSerilog(log);
builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = HttpLoggingFields.All;
    logging.RequestHeaders.Add("sec-ch-ua");
    logging.MediaTypeOptions.AddText("application/javascript");
    logging.RequestBodyLogLimit = 4096;
    logging.ResponseBodyLogLimit = 4096;
});
builder.Services.AddHttpContextAccessor(); //Client'tan gelen request neticesinde olusturulan HttpContext nesnesine
                                           //katmanlardaki class'lar üzerinden(busineess logic) erisebilmemizi saglayan bir servistir
builder.Services.AddPersistanceService();
builder.Services.AddInfrastructureServices();
builder.Services.AddApplicationServices();
builder.Services.AddSignalRServices();

//builder.Services.AddStorage<LocalStorage>();
builder.Services.AddStorage<AzureStorage>();

builder.Services.AddControllers(options => options.Filters.Add<ValidationFilter>())
    .AddFluentValidation(configuration => configuration.RegisterValidatorsFromAssemblyContaining<CreateProductValidator>())
    .ConfigureApiBehaviorOptions(options => options.SuppressModelStateInvalidFilter = true);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer("Admin", options =>
{
    options.TokenValidationParameters = new()
    {
        ValidateAudience = true,
        ValidateIssuer = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidAudience = builder.Configuration["Token:Audience"],
        ValidIssuer = builder.Configuration["Token:Issure"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:SecurityKey"])),
        LifetimeValidator = (notBefore, expires, securityToken, validationParameters) => expires != null ? expires > DateTime.UtcNow : false,
        NameClaimType = ClaimTypes.Name //JWT üzerinde Name claimne karsılık gelen degeri User.Identity.Name propertysinden elde edebiliriz.
    };

});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.ConfigureExceptionHandler<Program>(app.Services.GetRequiredService<ILogger<Program>>());
app.UseStaticFiles(); //wwwroot'u kullanabilmek için bu çağırılmalı
app.UseSerilogRequestLogging();

app.UseHttpLogging();

app.UseCors();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    var username = context.User?.Identity?.IsAuthenticated != null || true ? context.User.Identity.Name : null;
    LogContext.PushProperty("user_name", username);
    await next();
});

app.MapControllers();
app.MapHubs(); //HubRegistration

app.Run();
