using CarLibrary;
using CarLibrary.Data;
using CarLibrary.CarBuilders;
using CarLibrary.Enums;
using CarLibrary.Factories;
using CreationalPatterns.AbstractFactory;
using CreationalPatterns.Builder;
using CreationalPatterns.FactoryMethod;
using CreationalPatterns.Prototype;
using CreationalPatterns.Singletone;
using System.Runtime.CompilerServices;

static void CallAbstractFactory()
{
    string material = "concrete";
    IMaterialFactory materialFactory = material switch
    {
        "concrete" => new ConcreteFactory(),
        "brick" => new BrickFactory(),
        _ => throw new ArgumentException("Unknown material"),
    };

    var app = new CreationalPatterns.AbstractFactory.Application(materialFactory);
    app.AddMaterial();
}

static void CallFactoryMethod()
{
    string jobTitle = "UX/UI";
    Creator creator = jobTitle switch
    {
        "UX/UI" => new UxuiCreator(),
        "Csharp" => new CsharpCreator(),
        "QA" => new QACreator(),
        _ => throw new ArgumentException("Unknown employee"),
    };

    var app = new CreationalPatterns.FactoryMethod.Application(creator);
    app.AnswerSomething();
}

static void CallBuilder()
{
    string builderType = "reptile";
    IAnimalBuilder builder = builderType switch
    {
        "reptile" => new ReptileBuilder(),
        "mammal" => new MammalBuilder(),
        _ => throw new ArgumentException("Unknown type"),
    };
    
    var app = new CreationalPatterns.Builder.Application(builder);
    app.AddAnimal();
}

static void CloneDog()
{
    Dog initialDog = new() { 
        Name = "Suzi", 
        Breed = "German Shepherd", 
        Age = 3, 
        Owner = new Owner { Name = "Daniil", PhoneNumber = "01234567890" } 
    };

    var clonedDog = initialDog.Clone();

    clonedDog.Owner.Name = "Alex";
    clonedDog.Owner.PhoneNumber = "09876543210";

    Console.WriteLine($"First: {initialDog}\nThen: {clonedDog}");
}

static void InstantiateSingletone()
{
    var first = BadDatabaseConnection.GetInstance();
    first.Connect();
    first.Connect();

    var second = BadDatabaseConnection.GetInstance();
    second.Connect();
}

static void ShowAllCars()
{
    var storage = new CarStorage();
    var factory = new BrandFactory();

    var audi = factory.CloneExisting("Tesla");
    var volvo = factory.CloneExisting("Volvo");
    var tiger = factory.CloneExisting("Tiger");

    storage.Add(audi);
    storage.Add(volvo);
    storage.Add(tiger);
    Console.WriteLine("\nPre-built cars:");
    storage.PrintCars();

    var teslaCyberTruck = factory.BuildFromExisting("Tesla", changes =>
    {
        if (changes is VehicleBuilder buildChanges)
        {
            buildChanges.SetDrive(WheelDrive.Back).SetClass(VehicleClass.Coupe).SetMaxSpeed(180).SetWeight(3);
        }
    });
    storage.Add(teslaCyberTruck);

    var customCargo = new CargoBuilder()
        .SetBrand("Super Cargo Truck")
        .SetLength(999999)
        .SetWeight(999)
        .SetMaxSpeed(999)
        .SetTonnage(9999)
        .SetTankVolume(100500)
        .SetAxles(100)
        .Build();
    storage.Add(customCargo);

    Console.WriteLine("\nAfter adding customized cars:");
    storage.PrintCars();

    storage.Remove(tiger);
    storage.Remove(audi);
    storage.Remove(volvo);

    Console.WriteLine("\nAfter removing some cars:");
    storage.PrintCars();
}

Console.WriteLine("\nTask 1:");
Console.WriteLine("\nAbstract factory output:");
Console.WriteLine("---------------------------");
CallAbstractFactory();
Console.WriteLine("\nFactory method output:");
Console.WriteLine("---------------------------");
CallFactoryMethod();
Console.WriteLine("\nBuilder output:");
Console.WriteLine("---------------------------");
CallBuilder();
Console.WriteLine("\nSingletone output:");
Console.WriteLine("---------------------------");
InstantiateSingletone();
Console.WriteLine("\nPrototype output:");
Console.WriteLine("---------------------------");
CloneDog();
Console.WriteLine("---------------------------");
Console.WriteLine("\nTask 2:");
ShowAllCars();