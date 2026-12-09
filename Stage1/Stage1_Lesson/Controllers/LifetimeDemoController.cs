using Microsoft.AspNetCore.Mvc;
using Stage1_Lesson.Models;
using Stage1_Lesson.Services;

namespace Stage1_Lesson.Controllers;

[ApiController]
[Route("[controller]")]
public class LifetimeDemoController : ControllerBase
{
    private const int TotalStock = 100;
    private const int Buyers = 200;

    private readonly SingletonTracker _singleton1;
    private readonly SingletonTracker _singleton2;
    private readonly ScopedTracker _scoped1;
    private readonly ScopedTracker _scoped2;
    private readonly TransientTracker _transient1;
    private readonly TransientTracker _transient2;
    private readonly LifetimeReporter _reporter;
    private readonly InMemoryTicketStock _stock;

    // 同一種 Tracker 故意注入兩次，比對兩次拿到的是不是同一個物件
    public LifetimeDemoController(
        SingletonTracker singleton1, SingletonTracker singleton2,
        ScopedTracker scoped1, ScopedTracker scoped2,
        TransientTracker transient1, TransientTracker transient2,
        LifetimeReporter reporter,
        InMemoryTicketStock stock)
    {
        _singleton1 = singleton1;
        _singleton2 = singleton2;
        _scoped1 = scoped1;
        _scoped2 = scoped2;
        _transient1 = transient1;
        _transient2 = transient2;
        _reporter = reporter;
        _stock = stock;
    }

    // 示範 1：三種生命週期的物件 ID 比對（連打兩次比較）
    [HttpGet("ids")]
    public List<LifetimeSnapshotDto> GetIds()
    {
        return new List<LifetimeSnapshotDto>
        {
            new("Controller 第 1 次注入", _singleton1.Id, _scoped1.Id, _transient1.Id),
            new("Controller 第 2 次注入", _singleton2.Id, _scoped2.Id, _transient2.Id),
            _reporter.Snapshot()
        };
    }

    // 示範 2：200 人同時搶 100 張票（不安全版）
    [HttpGet("race/unsafe")]
    public async Task<RaceResultDto> RaceUnsafe()
    {
        _stock.Reset(TotalStock);

        // Task.Run(...)：把工作丟到背景執行緒去跑，迴圈不用等它做完
        // 200 個 Task 同時在跑 ≈ 200 個 Request 同時打進同一個 Singleton
        List<Task<bool>> tasks = new();
        for (int i = 0; i < Buyers; i++)
        {
            tasks.Add(Task.Run(() => _stock.TryBuyUnsafe()));
        }

        bool[] results = await Task.WhenAll(tasks);   // 等 200 個都跑完（≈ Promise.all）
        int successCount = results.Count(result => result);

        return new RaceResultDto("unsafe", TotalStock, Buyers, successCount, _stock.Remaining);
    }

    // 示範 3：同樣情境，改用 lock 版
    [HttpGet("race/safe")]
    public async Task<RaceResultDto> RaceSafe()
    {
        _stock.Reset(TotalStock);

        List<Task<bool>> tasks = new();
        for (int i = 0; i < Buyers; i++)
        {
            tasks.Add(Task.Run(() => _stock.TryBuySafe()));
        }

        bool[] results = await Task.WhenAll(tasks);
        int successCount = results.Count(result => result);

        return new RaceResultDto("safe", TotalStock, Buyers, successCount, _stock.Remaining);
    }
}
