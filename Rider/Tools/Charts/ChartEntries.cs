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

    public static ChartEntry[] PerExercise(int exerciseId, string type, List<Chart.ExerciseStatsRepository> data)
    {
        ChartEntry[] entries = new ChartEntry[data.Count];

        for (int i = 0; i < data.Count; i++)
        {
            if (data[i].ExerciseId == exerciseId)
            {
                if (type == "best")
                {
                    entries[i] = MakeEntry(data[i].Date.ToString(), data[i].Weight, "");
                }
                else if (type == "onerm")
                {
                    entries[i] = MakeEntry(data[i].Date.ToString(), data[i].OneRM, "");
                }
            }
        }
        return entries;
    }

    public static ChartEntry[] ByWeek(int numOfWeeks, List<WorkoutRepository> workouts, Func<WorkoutRepository, int> getValue)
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

            entries[i] = MakeEntry(label, totals[i], " kg");
        }

        return entries;
    }

    public static ChartEntry MakeEntry(string label, int value, string ender) => new(value)
    {
        Label = label,
        ValueLabel = Convert.ToString(value) + ender,
        Color = SKColor.Parse("#000000")
    };
}