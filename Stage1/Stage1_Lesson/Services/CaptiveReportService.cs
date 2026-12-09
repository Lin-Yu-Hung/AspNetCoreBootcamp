namespace Stage1_Lesson.Services;

// ⚠️ 反面教材：Captive Dependency（長命抓住短命）
// 本身要用 AddSingleton 註冊，卻在建構式注入 Scoped 的 ScopedTracker
// Program.cs 裡的註冊預設是註解掉的，做實驗時才打開
public class CaptiveReportService
{
    private readonly ScopedTracker _scoped;

    public CaptiveReportService(ScopedTracker scoped)
    {
        _scoped = scoped;
    }

    public string ScopedIdSeenBySingleton => _scoped.Id;
}
