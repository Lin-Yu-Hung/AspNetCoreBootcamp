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
var app = builder.Build();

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
