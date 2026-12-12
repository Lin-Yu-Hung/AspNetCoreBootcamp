
using Stage1_Lesson.Middlewares;   // ← 檔案最上方加這行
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

// 1.4 DI 生命週期示範
builder.Services.AddSingleton<SingletonTracker>();
builder.Services.AddScoped<ScopedTracker>();
builder.Services.AddTransient<TransientTracker>();
builder.Services.AddScoped<LifetimeReporter>();
builder.Services.AddSingleton<InMemoryTicketStock>();   // ⚠️ 反面教材：庫存放在 Singleton

builder.Services.AddSingleton<IReservationService, ReservationService>();

// 示範 4（選做實驗）：Captive Dependency，取消註解後在 Development 啟動會直接報錯
// builder.Services.AddSingleton<CaptiveReportService>();

var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();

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
