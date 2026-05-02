using eCommerce.Infrastructure;
using eCommerce.Core;
using eCommerce.API.Middleware;
using System.Text.Json.Serialization;
using eCommerce.Core.Mappers;
using eCommerce.Infrastructure.DbContext;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure();
builder.Services.AddCore();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<ApplicationUserMappingProfile>();
});
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<RegisterRequestMappingProfile>();
});
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddTransient<DapperDbContext>();
var app = builder.Build();

//adding custom ,middle are filter
app.UseExceptionHandlerMiddleware();

//Routing
app.UseRouting();

//AUth
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => "Hello World!");

app.Run();
