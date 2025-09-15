

using AnimalSystem;
using System.Buffers;

// Create two habitats

Habitat savanna = new Habitat("African Savanna", "Hot");
Habitat desert = new Habitat("African Desert", "Hot and dry");


Bird parrot = new Bird("Parror", 2, "Bird",savanna ,4);
Mammal loin = new Mammal("Lion", 10, "Mammal",desert, true);


parrot.DisplayAnimalInfo();
Console.WriteLine(parrot.DisplayHabitatInfo());

loin.DisplayAnimalInfo(); 
Console.WriteLine(loin.DisplayHabitatInfo());