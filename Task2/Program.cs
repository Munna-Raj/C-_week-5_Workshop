using System;

class Program
{
    static void Main(string[] args)
    {
        Car myCar = new Car();
        myCar.Brand = "Toyota";
        myCar.Speed = 100;
        myCar.Seats = 5;

        Motorcycle myBike = new Motorcycle();
        myBike.Brand = "Honda";
        myBike.Speed = 80;
        myBike.HasCarrier = true;


        Console.WriteLine("=== Car Info ===");
        myCar.Start();
        myCar.DisplayInfo();
        myCar.Stop();

        Console.WriteLine("\n=== Motorcycle Info ===");
        myBike.Start();
        myBike.DisplayInfo();
        myBike.Stop();
    }
}
