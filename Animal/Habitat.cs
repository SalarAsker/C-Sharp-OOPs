
namespace AnimalSystem;

public class Habitat
{
    public string HabitatName { get; set; }
    public string HabitatClimate { get; set; }

    public Habitat(string habitatName, string habitatClimate)
    {
        HabitatName = habitatName;
        HabitatClimate = habitatClimate;
    }

}