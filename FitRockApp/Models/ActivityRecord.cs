using SQLite;

namespace FitRockApp.Models;

public class ActivityRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string Type { get; set; } = "Etkinlik";

    public int Steps { get; set; }

    public int HeartRateBpm { get; set; }

    public double Calories { get; set; }

    public string Note { get; set; } = "";
}
