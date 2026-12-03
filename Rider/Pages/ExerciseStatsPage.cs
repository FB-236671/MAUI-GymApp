using MAUI_GymApp.Rider.Database.Objects;
using Microcharts;

namespace MAUI_GymApp;

public class ExerciseStatsPage : ContentPage
{
    VerticalStackLayout _layout;
    public ExerciseStatsPage(UserRepository user, ExerciseRepository exercise)
    {
        Background = Colors.White;
        _layout = new VerticalStackLayout()
        {
            Padding = new Thickness(16, 16, 16, 0),
            Spacing = 16,
            Children = { UIElements.MakeLabel(exercise.Name + " Statistics", 30), UIElements.MakeLine() }
        };

        foreach (View chart in ChartStats.ExerciseInfo(user.UserId, exercise.ExerciseId))
        {
            _layout.Children.Add(chart);
        }

        Content = new ScrollView { Content = _layout };
    }
}