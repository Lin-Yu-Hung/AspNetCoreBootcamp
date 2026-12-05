using Microsoft.AspNetCore.Mvc;
using Stage1_Homework.Models;

namespace Stage1_Homework.Controllers;

[ApiController]
[Route("[controller]")]
public class EquipmentController : ControllerBase
{
    // 假資料
    private static readonly List<EquipmentDto> Equipments = new List<EquipmentDto>
    {
        new EquipmentDto(1, "投影機", "視聽設備", 2, "可連接 HDMI"),
        new EquipmentDto(2, "麥克風", "視聽設備", 5, null),
        new EquipmentDto(3, "白板筆", "文具用品", 20, null),
        new EquipmentDto(4, "椅子", "家具", 50, null),
        new EquipmentDto(5, "桌子", "家具", 0, null),
    };

    [HttpGet("available")]
    public List<string> GetAvailableEquipmentByCategory(string? category)
    {
        return Equipments
        .Where(e => (category == null || e.Category == category) && e.Stock > 0)
        .OrderBy(e => e.Name)
        .Select(e => e.Name)
        .ToList();
    }

    [HttpGet("{id}/note")]
    public string GetNoteByEquipmentId(int id)
    {
        var equipment = Equipments.FirstOrDefault(e => e.Id == id);
        if (equipment == null)
        {
            return "查無此設備";
        }
        return equipment.Note ?? "無備註";
    }

    [HttpGet("{id}/restock")]
    public string PreviewRestock(int id, int amount = 0)
    {
        var equipment = Equipments.FirstOrDefault(e => e.Id == id);
        if (equipment == null) return "查無此設備";
        var newData = equipment with { Stock = equipment.Stock + amount };
        return newData.ToString();
    }

    private static async Task<int> GetTotalStockAsync()
    {
        var totalStock = Equipments.Sum(e => e.Stock);
        await Task.Delay(500);
        return totalStock;
    }
    private static async Task<int> GetOutOfStockCountAsync()
    {
        var outOfStockCount = Equipments.Count(e => e.Stock == 0);
        await Task.Delay(500);
        return outOfStockCount;
    }

    [HttpGet("summary")]
    public async Task<string> GetSummaryAsync()
    {
        var start = DateTime.Now;
        var totalStock = GetTotalStockAsync();
        var outOfStockCount = GetOutOfStockCountAsync();
        int[] summaryList = await Task.WhenAll(totalStock, outOfStockCount);
        var duration = (int)(DateTime.Now - start).TotalMilliseconds;
        return $"總庫存 {summaryList[0]} 件，缺貨 {summaryList[1]} 項，耗時 {duration} ms";
    }
}