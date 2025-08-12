

using _12august.transit;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace _12august
{
    class Program
    {

        static void Main(string[] args)
        {

            Car car1 = new Car
            {
                FactoryName = "Porsche",
                Model = "911",
                Color = "Pink",
                DriveTime = 1,
                DrivePath = 120,
                DoorCount = 2,
                IsElctricCar = true,
            };

            

            Vehicle bike1 = new Bicycle
            {
                FactoryName = "UMESEE",
                Model = "MOUNTAIN",
                Color = "red",
                DriveTime = 1,
                DrivePath = 30,
                GetType = "mountain"
            };
            Vehicle[] vehicles = { car1,  bike1 };

            foreach (Vehicle v in vehicles)
            {
                Console.WriteLine("\n=======================");
                Console.WriteLine(v.ToString());
                v.GetInfo();
                v.DefineNatureHarmness();
            }
        }
    }
}
