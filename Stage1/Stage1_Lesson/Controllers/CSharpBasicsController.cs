using Microsoft.AspNetCore.Mvc;
using Stage1_Lesson.Models;

namespace Stage1_Lesson.Controllers;

[ApiController]
[Route("[controller]")]
public class CSharpBasicsController : ControllerBase
{
    // 假資料（2.2 之後會改成從資料庫讀）
    private static readonly List<RoomDto> Rooms = new List<RoomDto>
    {
        new RoomDto(1, "大會議室", 20, "有投影機"),
        new RoomDto(2, "小會議室", 6, null),
        new RoomDto(3, "訓練教室", 40, "可容納整個部門"),
        new RoomDto(4, "電話亭", 1, null),
    };

    // ① record：值相等 + with
    [HttpGet("record")]
    public string RecordDemo()
    {
        var a = new RoomDto(1, "大會議室", 20, "有投影機");
        var b = new RoomDto(1, "大會議室", 20, "有投影機");
        var c = a with { Capacity = 30 };
        return $"a == b：{a == b}｜a：{a}｜c：{c}";
    }

    // ② Nullable：?.  ??
    [HttpGet("nullable/{id}")]
    public string NullableDemo(int id)
    {
        RoomDto? room = Rooms.FirstOrDefault(r => r.Id == id);
        string name = room?.Name ?? "查無此場地";
        string desc = room?.Description ?? "（沒有描述）";
        return $"{name}：{desc}";
    }

    // ③ LINQ：篩選 → 排序 → 轉換 → 執行
    [HttpGet("linq")]
    public List<string> LinqDemo(int minCapacity)
    {
        return Rooms
            .Where(r => r.Capacity >= minCapacity)
            .OrderByDescending(r => r.Capacity)
            .Select(r => $"{r.Name}（{r.Capacity} 人）")
            .ToList();
    }

    // ③-2 LINQ 統計
    [HttpGet("linq-stats")]
    public string LinqStatsDemo()
    {
        int total = Rooms.Count;
        int bigRooms = Rooms.Count(r => r.Capacity >= 10);
        int totalSeats = Rooms.Sum(r => r.Capacity);
        bool hasNoDesc = Rooms.Any(r => r.Description == null);
        return $"共 {total} 間、大間 {bigRooms} 間、總座位 {totalSeats}、有沒描述的：{hasNoDesc}";
    }

    // ④ async：依序等待
    [HttpGet("async")]
    public async Task<string> AsyncDemo()
    {
        var start = DateTime.Now;
        string a = await FakeQueryAsync("場地資料", 1000);
        string b = await FakeQueryAsync("預約資料", 1000);
        int ms = (int)(DateTime.Now - start).TotalMilliseconds;
        return $"{a}、{b}，依序等待共花 {ms} ms";
    }

    // ④-2 async：同時等待
    [HttpGet("async-parallel")]
    public async Task<string> AsyncParallelDemo()
    {
        var start = DateTime.Now;
        Task<string> taskA = FakeQueryAsync("場地資料", 1000);
        Task<string> taskB = FakeQueryAsync("預約資料", 1000);
        string[] results = await Task.WhenAll(taskA, taskB);
        int ms = (int)(DateTime.Now - start).TotalMilliseconds;
        return $"{results[0]}、{results[1]}，同時等待共花 {ms} ms";
    }

    // 模擬查詢資料庫（假裝要等一段時間）
    private static async Task<string> FakeQueryAsync(string name, int delayMs)
    {
        await Task.Delay(delayMs);
        return $"{name}查詢完成";
    }
}