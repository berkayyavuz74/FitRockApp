using SQLite;
using FitRockApp.Models;
using Microsoft.Maui.Storage;

namespace FitRockApp.Services;

public class AppDb
{
    private SQLiteAsyncConnection? _db;

    private async Task InitAsync()
    {
        if (_db != null)
            return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "fitrock.db3");
        _db = new SQLiteAsyncConnection(dbPath);

        await _db.CreateTableAsync<ActivityRecord>();
    }
        
    public async Task<List<ActivityRecord>> GetActivitiesAsync()
    {
        await InitAsync();
        return await _db!
            .Table<ActivityRecord>()
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task AddActivityAsync(ActivityRecord record)
    {
        await InitAsync();
        await _db!.InsertAsync(record);
    }

    public async Task DeleteActivityAsync(ActivityRecord record)
    {
        await InitAsync();
        await _db!.DeleteAsync(record);
    }
    public class TodaySummary
    {
        public int Steps { get; set; }
        public int HeartRateBpmAvg { get; set; }   // ortalama
        public double Calories { get; set; }
    }
    public async Task ClearAllActivitiesAsync()
    {
        await InitAsync();
        await _db.DeleteAllAsync<ActivityRecord>();
    }

    public async Task<TodaySummary> GetTodaySummaryAsync()
    {
        await InitAsync();

        var start = DateTime.Today;
        var end = start.AddDays(1);

        var list = await _db.Table<ActivityRecord>()
            .Where(x => x.CreatedAt >= start && x.CreatedAt < end)
            .ToListAsync();

        if (list.Count == 0)
            return new TodaySummary { Steps = 0, HeartRateBpmAvg = 0, Calories = 0 };

        int stepsSum = list.Sum(x => x.Steps);
        double calSum = list.Sum(x => x.Calories);

        // HR kayıtlarında 0 olanları dahil etmek istemezsen:
        var hrList = list.Where(x => x.HeartRateBpm > 0).Select(x => x.HeartRateBpm).ToList();
        int hrAvg = hrList.Count == 0 ? 0 : (int)Math.Round(hrList.Average());

        return new TodaySummary
        {
            Steps = stepsSum,
            HeartRateBpmAvg = hrAvg,
            Calories = calSum
        };
    }


}
