using MAUI_GymApp.Rider.Database.Queries;

namespace MAUI_GymApp.Rider.Database.Objects;

public class Chart
{
    public static List<ChartRepository> GetMuscleChartStats(int userId)
    {
        string sql = "SELECT ws.sets, m.name FROM workoutexercises ws JOIN workout w ON ws.workoutId = w.workoutId JOIN exercise e ON ws.exerciseId = e.exerciseId JOIN muscle m ON e.muscleId = m.muscleId WHERE w.userId = @userId";

        return GeneralQueries.GetMultiple(sql, reader => new ChartRepository()
            {
                Value = reader.GetInt32(0),
                Name = reader.GetString(1)
            },
            command => command.Parameters.AddWithValue("@userId", userId)
        );
    }
    
    public static List<ChartRepository> GetCategoryChartStats(int userId)
    {
        string sql = "SELECT ws.sets, c.name FROM workoutexercises ws JOIN workout w ON ws.workoutId = w.workoutId JOIN exercise e ON ws.exerciseId = e.exerciseId JOIN muscle m ON e.muscleId = m.muscleId JOIN category c ON m.categoryId = c.categoryId WHERE w.userId = @userId";

        return GeneralQueries.GetMultiple(sql, reader => new ChartRepository()
            {
                Value = reader.GetInt32(0),
                Name = reader.GetString(1)
            },
            command => command.Parameters.AddWithValue("@userId", userId)
        );
    }

    public static List<ExerciseStatsRepository> GetExerciseStats(int userId, int exerciseId)
    {
        string sql = "SELECT w.date, MAX(ws.weight) AS bestWeight, MAX(CASE WHEN ws.reps <= 10 THEN ws.weight * 36.0 / (37.0 - ws.reps) ELSE ws.weight * (1 + ws.reps / 30.0) END) AS oneRM FROM workoutsets ws JOIN workoutexercises we ON ws.workoutexercisesId = we.workoutexercisesId JOIN workout w ON we.workoutId = w.workoutId WHERE w.userId = @userId AND we.exerciseId = @exerciseId AND ws.reps > 0 GROUP BY w.workoutId ORDER BY w.date";

        return GeneralQueries.GetMultiple(sql, reader => new ExerciseStatsRepository()
        {
            ExerciseId = exerciseId,
            Date = reader.GetInt64(0),
            Weight = reader.GetDouble(1),
            OneRM = Convert.ToInt32(Math.Round(reader.GetDouble(2), 0))
        },
        command =>
        {
            command.Parameters.AddWithValue("@userId", userId);
            command.Parameters.AddWithValue("@exerciseId", exerciseId);
        });
    }

    public class ChartRepository
    {
        public string Name { get; set; }
        public int Value { get; set; }
    }

    public class ExerciseStatsRepository
    {
        public int ExerciseId { get; set; }
        public long Date { get; set; }
        public double Weight { get; set; }
        public int OneRM { get; set; }
    }
}