namespace Stage1_Lesson.Services;

// 共用父類別：每個物件被 new 出來時，就產生一組自己的短 ID
// 只要比對 ID，就知道「兩次注入拿到的是不是同一個物件」
public abstract class OperationTracker
{
    // Guid.NewGuid()：產生全世界不重複的亂數 ID（≈ 前端 crypto.randomUUID()）
    // Substring(0, 8)：只取前 8 個字，方便肉眼比對
    public string Id { get; } = Guid.NewGuid().ToString().Substring(0, 8);
}
