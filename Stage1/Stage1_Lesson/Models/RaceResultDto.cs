namespace Stage1_Lesson.Models;

// Mode：unsafe / safe
// TotalStock：一開始有幾張票；Buyers：同時有幾個人搶
// SuccessCount：回報「買到了」的人數；Remaining：最後剩下的票數
public record RaceResultDto(string Mode, int TotalStock, int Buyers, int SuccessCount, int Remaining);
