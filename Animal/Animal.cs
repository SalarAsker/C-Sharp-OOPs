
namespace AnimalSystem;

public class Animal
{
    protected string name;
    protected int age;
    protected string species;

    protected Habitat habitat; // Containment

    public Animal() {  }
    public Animal(string _name, int _age, string _species, Habitat _habitat)
    {
        Name = _name;
        Age = _age;
        Species = _species;
        habitat = _habitat;
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }
    public string Species
    {
        get { return species; }
        set { species = value; }
    }
    // Containment object expose
    public Habitat GetHabitat
    {
        get { return habitat; }
        set { habitat = value; }
    }
    public string DisplayHabitatInfo()
    {
        return $"Habitat Name: {habitat.HabitatName}. Habitat Climate: {habitat.HabitatClimate}";
    }
    public void DisplayAnimalInfo()
    {
        Console.WriteLine($"Name: {Name}" +
            $"\nAge: {Age}" +
            $"\nSpecies: {Species}");
    }
}