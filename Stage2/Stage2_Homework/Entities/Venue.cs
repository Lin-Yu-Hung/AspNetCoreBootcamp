namespace Stage2_Homework.Entities;

public class Venue
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";

    public List<Show> Shows { get; set; } = new();  // 導覽屬性：這個 Venue 有哪些 show

}
