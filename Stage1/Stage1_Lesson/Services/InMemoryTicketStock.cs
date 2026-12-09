namespace Stage1_Lesson.Services;

// ⚠️ 反面教材：把庫存放在 Singleton 的欄位裡
// 在 Program.cs 用 AddSingleton 註冊 → 所有 Request、所有執行緒共用這一個 _remaining
public class InMemoryTicketStock
{
    private readonly object _lockObject = new();   // lock 用的「鑰匙」，任何物件都可以，慣例是 new 一個 object
    private int _remaining;

    public int Remaining => _remaining;

    public void Reset(int totalStock)
    {
        _remaining = totalStock;
    }

    // ❌ 不安全版：「檢查」和「扣除」分成兩步，中間可能被別人插隊
    public bool TryBuyUnsafe()
    {
        if (_remaining >= 1)           // ① 檢查：還有票嗎？
        {
            Thread.Sleep(1);           // 模擬真實世界的處理時間（查會員、算價錢），故意把空窗放大
            _remaining -= 1;           // ② 扣除
            return true;
        }
        return false;
    }

    // ✅ 單機安全版：lock 包起來的區塊，同一時間只允許一個執行緒進去
    // （≈ 只有一間廁所、一把鑰匙，拿到鑰匙的人出來前，其他人只能排隊）
    public bool TryBuySafe()
    {
        lock (_lockObject)
        {
            if (_remaining >= 1)
            {
                Thread.Sleep(1);
                _remaining -= 1;
                return true;
            }
            return false;
        }
    }
}
