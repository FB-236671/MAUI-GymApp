using MAUI_GymApp.Rider.Database.Objects;
using Microcharts;
using SkiaSharp;
using Chart = MAUI_GymApp.Rider.Database.Objects.Chart;

namespace MAUI_GymApp;

public class ChartEntries
{
    public static ChartEntry[] FromLabels(string[] labels, List<Chart.ChartRepository> data)
    {
        ChartEntry[] entries = new ChartEntry[labels.Length];

        for (int i = 0; i < labels.Length; i++)
        {
            int total = 0;

            foreach (Chart.ChartRepository item in data)
            {
                if (item.Name == labels[i])
                {
                    total += item.Value;
                }
            }
            entries[i] = MakeEntry(labels[i], total, " s");
        }
        return entries;
    }

    public static ChartEntry[] PerExercise(string type, List<Chart.ExerciseStatsRepository> data)
    {
        ChartEntry[] entries = new ChartEntry[data.Count];

        for (int i = 0; i < data.Count; i++)
        {
            string label = DateTimeOffset.FromUnixTimeSeconds(data[i].Date).LocalDateTime.ToString("dd MMM");

            if (type == "best")
            {
                entries[i] = MakeEntry(label, data[i].Weight, "");
            }
            else
            {
                entries[i] = MakeEntry(label, data[i].OneRM, "");
            }
        }
        return entries;
    }

    public static ChartEntry[] ByWeek(int numOfWeeks, List<WorkoutRepository> workouts, Func<WorkoutRepository, int> getValue, string ender)
    {
        long secondsInWeek = 604800;
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        int[] totals = new int[numOfWeeks];

        foreach (WorkoutRepository workout in workouts)
        {
            int weeksAgo = (int)((now - workout.Date) / secondsInWeek);

            if (weeksAgo < numOfWeeks)
            {
                totals[numOfWeeks - 1 - weeksAgo] += getValue(workout);
            }
        }

        ChartEntry[] entries = new ChartEntry[numOfWeeks];

        for (int i = 0; i < numOfWeeks; i++)
        {
            int weeksAgo = numOfWeeks - 1 - i;
            string label;

            if (weeksAgo == 0)
            {
                label = "This week";
            }
            else
            {
                label = "week " + weeksAgo;
            }

            entries[i] = MakeEntry(label, totals[i], ender);
        }

        return entries;
    }

    public static ChartEntry MakeEntry(string label, double value, string ender) => new((float)value)
    {
        Label = label,
        ValueLabel = value.ToString("0.##") + ender,
        Color = SKColor.Parse("#000000")
    };
}