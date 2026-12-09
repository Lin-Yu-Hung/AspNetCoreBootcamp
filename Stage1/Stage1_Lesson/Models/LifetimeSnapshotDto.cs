namespace Stage1_Lesson.Models;

// Source：是誰拿到的這組物件；後面三個欄位是它拿到的物件 ID
public record LifetimeSnapshotDto(string Source, string SingletonId, string ScopedId, string TransientId);
