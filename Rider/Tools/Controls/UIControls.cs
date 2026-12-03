using MAUI_GymApp.Rider.Database.Objects;

namespace MAUI_GymApp;

public class UIControls
{
    public static View BuildWorkoutCard(RoutineExercisesRepository routineExercisesObject, List<List<SetParser>> setListList, EventHandler<CheckedChangedEventArgs> onCheckChanged)
    {
        VerticalStackLayout workoutLayout = new VerticalStackLayout()
        {
            Padding = new Thickness(20, 14),
            Spacing = 12,
            Children =
            {
                new HorizontalStackLayout()
                {
                    Spacing = 20,
                    Children =
                    {
                        UIElements.MakeLabel(Exercise.GetExerciseById(routineExercisesObject.ExerciseId).Name, 22, Colors.Black, LayoutOptions.Center),
                        UIElements.MakeButton(Equipment.GetEquipmentById(routineExercisesObject.EquipmentId).Name.ToString(), Colors.White, Colors.Black, Colors.Black, 5, 6, 14, 5)
                    }
                },
                UIElements.MakeLine(),
            }
        };

        List<SetParser> setList = new();

        workoutLayout.Children.Add(new HorizontalStackLayout()
        {
            Spacing = 8,
            Children =
                {
                    UIElements.MakeLabel("    weight", 8), UIElements.MakeLabel(" reps", 8)
                }
        });

        for (int i = 1; i <= routineExercisesObject.Sets; i++)
        {
            Entry weight = UIElements.MakeIntBox("_", Colors.Gray, Colors.Black, 12, 50, LayoutOptions.End);
            Entry reps = UIElements.MakeIntBox("_", Colors.Gray, Colors.Black, 12, 50, LayoutOptions.End);
            CheckBox checkBox = new CheckBox();

            checkBox.BindingContext = routineExercisesObject;
            checkBox.CheckedChanged += onCheckChanged;
            
            workoutLayout.Children.Add(new HorizontalStackLayout()
            {
                Spacing = 8,
                Children =
                {
                    UIElements.MakeButton(i.ToString(), Colors.White, Colors.Black, Colors.Black, 5, 6, 10, 5), 
                    weight, reps, checkBox
                }
            });

            SetParser set = new SetParser();
            set.SetNumber = i;
            set.Weight = weight;
            set.Reps = reps;
            set.CheckBox = checkBox;
            set.EquipmentMultiplier = Equipment.GetEquipmentById(routineExercisesObject.EquipmentId).Multiplier;
            setList.Add(set);
        }

        setListList.Add(setList);
        
        return UIElements.MakeCard(Colors.LightGray, workoutLayout);
    }

    public static View BuildRoutineCard(string name, List<RoutineDataRepository> routineExerciseList)
    {
        Entry setEntry = UIElements.MakeIntBox("Sets", Colors.White, Colors.Black, 16, 50, LayoutOptions.End);
        Picker restPicker = UIElements.MakeSelector("Rest", Rest.RestNameList(), Colors.White, 16);
        Picker equipmentPicker = UIElements.MakeSelector("Equipment", Equipment.EquipmentNameList(), Colors.White, 16);
        Button removeButton = UIElements.MakeButton("🗑", Colors.Black, Colors.White, Colors.White, 2, 6, 18, 40, 40, 0);

        VerticalStackLayout workoutLayout = new VerticalStackLayout()
        {
            Padding = new Thickness(20, 14),
            Spacing = 12,
            Children =
            {
                new HorizontalStackLayout()
                {
                    Padding = new Thickness(20, 14),
                    Spacing = 20,
                    Children =
                    {
                        UIElements.MakeLabel(name, 22, Colors.Black, LayoutOptions.Center),
                        removeButton
                    }
                },
                new HorizontalStackLayout()
                {
                    Padding = new Thickness(20, 14),
                    Spacing = 20,
                    Children =
                    {
                        setEntry,
                        restPicker,
                        equipmentPicker
                    }
                }
            }
        };

        RoutineDataRepository routineData = new RoutineDataRepository();
        routineData.Name = name;
        routineData.SetEntry = setEntry;
        routineData.RestPicker = restPicker;
        routineData.EquipmentPicker = equipmentPicker;
        routineExerciseList.Add(routineData);

        View card = UIElements.MakeCard(Colors.LightGray, workoutLayout);

        removeButton.Clicked += (sender, e) =>
        {
            if (card.Parent is Layout parent)
            {
                parent.Children.Remove(card);
            }
            routineExerciseList.Remove(routineData);
        };

        return card;
    }
}