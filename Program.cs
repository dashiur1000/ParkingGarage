using ParkingGarage.orchestrator;
using ParkingGarage.parking;
using ParkingGarage.vehicle;
using System;
using System.Reflection.Metadata.Ecma335;
namespace ParkingGarage.program;
class Program
{
    static void Main()
    {
        int main = 1;
        while (main == 1)
        {
            var parking = new Parking(0, 0);
            List<Vehicle> Reservations = new List<Vehicle>();
            List<Vehicle> vehicles = new List<Vehicle>();
            var parkingreservation = new ParkingReservation();
            var entry = new ParkingEntry();
            var exit = new ParkingExit();

            Console.WriteLine("====================");
            Console.WriteLine("\nTo reserve a seat and check in enter 1\nTo check in enter 2\nTo check out enter 4\nTo exit enter 0");
            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                int create = 1;
                while (create == 1)
                {
                    Console.WriteLine("Regular car enter 1\nDisabled car enter 2\nMotorcycle enter 3");
                    Console.Write("Enter your choice: ");
                    string choiceCar = Console.ReadLine();
                    if (choiceCar == "1")
                    {
                        Console.Write("Enter vehicle number: ");
                        string carNumStr = Console.ReadLine();
                        if (!int.TryParse(carNumStr, out var carNum))
                        {
                            Console.WriteLine("Invalid vehicle number!");
                            create = 0;
                        }
                        DateTime start = DateTime.Now;
                        var regularcar = new RegularCar(carNum, 0, 0, start, DateTime.Now);
                        Console.WriteLine($"Vehicle number {carNum} created successfully!");
                        vehicles.Add(regularcar);
                        Console.WriteLine("Reservation");
                        regularcar.Reservation();
                        Console.WriteLine($"Vehicle number {carNum} entered the parking lot.");
                        Console.Write("To exit the parking lot, press 1: ");
                        string exitFrom = Console.ReadLine();
                        if(exitFrom == "1")
                        {
                            DateTime end = DateTime.Now;
                            regularcar.getcheckOutTime(end);
                            TimeSpan time = end - start;
                            int timeInt = int.Parse(time.ToString());
                            Console.WriteLine("For payment");

                        }
                        create = 0;
                        
                    }
                    if (choiceCar == "2")
                    {
                        Console.Write("Enter vehicle number: ");
                        string carNumStr = Console.ReadLine();
                        if (!int.TryParse(carNumStr, out var carNum))
                        {
                            Console.WriteLine("Invalid vehicle number!");
                            create = 0;
                        }
                        DateTime start = DateTime.Now;
                        var disabledCar = new DisabledCar(carNum, 0, 0, start, DateTime.Now);
                        vehicles.Add(disabledCar);
                        Console.WriteLine($"Vehicle number {carNum} created successfully!");
                        Console.WriteLine("Reservation");
                        disabledCar.Reservation();
                        Console.WriteLine($"Vehicle number {carNum} entered the parking lot.");
                        create = 0;
                    }
                    if (choiceCar == "3")
                    {
                        Console.Write("Enter vehicle number: ");
                        string carNumStr = Console.ReadLine();
                        if (!int.TryParse(carNumStr, out var carNum))
                        {
                            Console.WriteLine("Invalid vehicle number!");
                            create = 0;
                        }
                        DateTime start = DateTime.Now;
                        var motorcycle = new Motorcycle(carNum, 0, 0, start, DateTime.Now);
                        vehicles.Add(motorcycle);
                        Console.WriteLine($"Vehicle number {carNum} created successfully!");
                        Console.WriteLine($"Vehicle number {carNum} entered the parking lot.");

                        create = 0;
                    }
                    if (choiceCar == "0")
                    {
                        main = 0;
                    }
                    else
                    {
                        //Console.WriteLine("Wrong choice!");
                        create = 0;
                    }
                }


            }
            if (choice == "2")
            {
                
                }
            }
        }
    }

