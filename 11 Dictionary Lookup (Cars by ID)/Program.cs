using Cars;
public class Program()
{
    static void Main()
    {
        Car car1 = CarCreated();
        Car car2 = CarCreated();

        Dictionary<Guid, Car> garage = new Dictionary<Guid, Car>();
        garage.Add(car1.Id, car1);
        garage.Add(car2.Id, car2);

        foreach (var car in garage)
        {
            
            Console.WriteLine("ID:" + car.Key+ "|Model: " + car.Value.Model);
            
        }
    }
    static Car CarCreated()
    {
        Console.WriteLine("What is the model of your car");
        string input = Console.ReadLine();

        Car car = new Car(input);
        return car;
    }
}