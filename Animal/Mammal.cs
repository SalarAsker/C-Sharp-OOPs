
namespace AnimalSystem;

public sealed class Mammal : Animal
{
    public bool HasFur { get; set; }

    public Mammal() { }

    public Mammal(string name, int age, string species,Habitat habitat, bool hasFur):
        base(name, age, species, habitat)
    {
        hasFur = hasFur;
    }
}