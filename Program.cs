using System;

namespace Properties_Voirin_Eric
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            car.Model = "Ford";
            car.Model = "Mustang";

            Console.WriteLine($"Make: {car.Make}, Model: {car.Model}");

            Car car2 = new Car();
            car2.Make = "Chevy";
            car2.Model = "Camaro";

            Console.WriteLine($"Make: {car2.Make}, Model: {car2.Model}");

            Car car3 = new Car();
            Console.WriteLine($"Make: {car3.Make}, Model: {car3.Model}");
        }
    }
}
