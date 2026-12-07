using AppDevTest.Api.Data;
using AppDevTest.Api.Middlewares;
using AppDevTest.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// connect to SQL Server (connection string from appsettings: ConnectionStrings:Default)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// services (Scoped = one instance per request, same lifetime as AppDbContext)
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOccupationService, OccupationService>();

// one place that turns exceptions into error responses (see Middlewares/GlobalExceptionHandler.cs)
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// allow the Vue dev server to call this API
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// must be first so it catches exceptions from everything after it
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// CORS before anything that can answer early (e.g. a redirect), so those answers carry CORS headers too
app.UseCors();

// in development the Vue app calls http://localhost:5055 directly; a redirect to https would break that call
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
