
using Stage1_Lesson.Options;
using Stage1_Lesson.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<INotificationSender, SmsNotificationSender>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.Configure<BookingOptions>(
builder.Configuration.GetSection(BookingOptions.SectionName));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection(); // 把 http 請求導向 https

app.UseAuthorization(); // 權限檢查，階段三會用到
app.MapControllers(); // 把請求交給對應的 Controller

app.Run();
