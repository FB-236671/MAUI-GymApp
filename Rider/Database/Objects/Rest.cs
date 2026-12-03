using MAUI_GymApp.Rider.Database.Queries;

namespace MAUI_GymApp.Rider.Database.Objects;

public class Rest
{
    public static List<RestRepository> GetRest()
    {
        string sql = "SELECT * FROM rest";

        return GeneralQueries.GetMultiple(sql, reader => new RestRepository
        {
            RestId = reader.GetInt32(0),
            Name = reader.GetString(1),
            Seconds = reader.GetInt32(2)
        });
    }

    public static List<string> RestNameList()
    {
        List<string> restList = new List<string>();
        List<RestRepository> passerList = GetRest();

        foreach (RestRepository passer in passerList)
        {
            restList.Add(passer.Name);
        }

        return restList;
    }
}

public class RestRepository
{
    public int RestId { get; set; }
    public string Name { get; set; }
    public int Seconds { get; set; }
}