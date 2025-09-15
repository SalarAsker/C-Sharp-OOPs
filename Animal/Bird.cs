
namespace AnimalSystem;

public sealed class Bird : Animal
{
    public double WingSpan { get; set; }

    public Bird() { }

    public Bird(string name, int age, string species,Habitat habitat, double wingSpan) :
        base(name, age, species, habitat)
    {
        WingSpan = WingSpan;
    }
}