
Rabbit rabbit = new Rabbit();
Lion lion = new Lion();
Fish fish = new Fish();

rabbit.Flee();
lion.Fight();
fish.Fight();
fish.Flee();


interface IPrey
{
    void Flee();
}

interface IPredator
{
    void Fight();
}

class Rabbit : IPrey
{
    public void Flee()
    {
        Console.WriteLine("Rabbit Flees");
    }
}

class Lion : IPredator
{
    public void Fight()
    {
        Console.WriteLine("Lion Attacks");
    }
}

class Fish : IPrey, IPredator
{
    public void Flee()
    {
        Console.WriteLine("Small Fish Flees");
    }
    public void Fight()
    {
        Console.WriteLine("Big Fish Attacks");
    }
}
