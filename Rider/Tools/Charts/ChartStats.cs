using MAUI_GymApp.Rider.Database.Objects;

namespace MAUI_GymApp;

public static class ChartStats
{
    private static readonly string[] Categories = { "Arms", "Legs", "Back", "Chest", "Abs" };

    private static readonly string[] Muscles =
    {
        "Bicep", "Tricep", "Forearm", "Calf", "Lats", "Shoulders", "Glutes",
        "Chest", "Quadriceps", "Hamstrings", "Traps", "Abs", "Upper Back", "Lower Back"
    };

    public static List<View> StatsTab(int userId) => new()
    {
        new ChartCard(
            new ChartDefinition
            {
                Title = "Category Chart",
                Type = ChartType.Radar,
                GetEntries = () => ChartEntries.FromLabels(Categories, Chart.GetCategoryChartStats(userId))
            },
            new ChartDefinition
            {
                Title = "Muscle Chart",
                Type = ChartType.Radar,
                GetEntries = () => ChartEntries.FromLabels(Muscles, Chart.GetMuscleChartStats(userId))
            }),

        new ChartCard(
            new ChartDefinition()
            {
                Title = "Weekly Duration",
                Type = ChartType.Bar,
                GetEntries = () => ChartEntries.ByWeek(8, Workout.GetWorkoutsSince(userId, DateTimeOffset.UtcNow.AddDays(-56).ToUnixTimeSeconds()), workout => workout.Duration, " s")
            },
            new ChartDefinition()
            {
                Title = "Weekly Volume",
                Type = ChartType.Bar,
                GetEntries = () => ChartEntries.ByWeek(8, Workout.GetWorkoutsSince(userId, DateTimeOffset.UtcNow.AddDays(-56).ToUnixTimeSeconds()), workout => workout.Volume, " kg")
            })
    };

    public static List<View> ExerciseInfo(int userId, int exerciseId) => new()
    {
        new ChartCard(
            new ChartDefinition
            {
                Title = "Best Weight Graph",
                Type = ChartType.Line,
                GetEntries = () => ChartEntries.PerExercise("best", Chart.GetExerciseStats(userId, exerciseId))
            },
            new ChartDefinition
            {
                Title = "1 Rep Max Graph",
                Type = ChartType.Line,
                GetEntries = () => ChartEntries.PerExercise("onerm", Chart.GetExerciseStats(userId, exerciseId))
            })
    };
}