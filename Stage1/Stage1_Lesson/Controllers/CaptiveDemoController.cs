using Microsoft.AspNetCore.Mvc;
using Stage1_Lesson.Services;

namespace Stage1_Lesson.Controllers;

// 示範 4（選做實驗）：Captive Dependency
// 必須先把 Program.cs 裡 AddSingleton<CaptiveReportService>() 那行取消註解，否則打這支會出現「找不到服務」的錯誤
[ApiController]
[Route("[controller]")]
public class CaptiveDemoController : ControllerBase
{
    private readonly CaptiveReportService _captive;
    private readonly ScopedTracker _scoped;

    public CaptiveDemoController(CaptiveReportService captive, ScopedTracker scoped)
    {
        _captive = captive;
        _scoped = scoped;
    }

    [HttpGet]
    public string Get()
    {
        return $"這次 Request 的 Scoped ID：{_scoped.Id}，Singleton 抓著的 Scoped ID：{_captive.ScopedIdSeenBySingleton}";
    }
}
