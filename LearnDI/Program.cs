using LearnDI.ActionFilter;
using LearnDI.Controllers;
using LearnDI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Register LogActionFilter for DI
builder.Services.AddScoped<LogActionFilter>();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<LogActionFilter>();
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddTransient<ICartCalculator, CartCalculator>();
builder.Services.AddScoped<ICartSession, CartSession>();
builder.Services.AddSingleton<ICartStatistics, CartStatistics>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseRequestTiming();

app.MapControllers();

app.Run();
