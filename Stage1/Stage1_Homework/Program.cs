using Stage1_Homework.Middlewares;
using Stage1_Homework.Options;
using Stage1_Homework.Services;
using Stage1_Homework.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IRentalNotifier, EmailRentalNotifier>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<ITicketOrderService, TicketOrderService>();
builder.Services.Configure<TicketingOptions>(
    builder.Configuration.GetSection(TicketingOptions.SectionName));
builder.Services.AddSingleton<IZoneStockService, ZoneStockService>(); // 目前要測試 unsafe 與 safe 的情境，先註冊成 singleton，正式版應該要用 scoped 因為要注入 dbContext，
builder.Services.AddSingleton<IOrderService, OrderService>();
// 並改用 db 紀錄 remaining
var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
