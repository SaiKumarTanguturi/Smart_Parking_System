using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartParkingSystem
{
    // ================= VEHICLE (ABSTRACT) =================
    abstract class Vehicle
    {
        public string VehicleNumber { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }

        public Vehicle(string number)
        {
            VehicleNumber = number;
            EntryTime = DateTime.Now;
        }

        public long GetParkingMinutes()
        {
            if (ExitTime == null) return 0;
            return (long)(ExitTime.Value - EntryTime).TotalMinutes;
        }

        public abstract double CalculateCharge();

        public override string ToString()
        {
            return $"{VehicleNumber} | {GetType().Name} | Entry: {EntryTime}" +
                   (ExitTime != null ? $" | Exit: {ExitTime}" : "");
        }
    }

    // ================= BIKE =================
    class Bike : Vehicle
    {
        public Bike(string number) : base(number) { }

        public override double CalculateCharge()
        {
            return 15 + (GetParkingMinutes() * 0.08);
        }
    }

    // ================= CAR =================
    class Car : Vehicle
    {
        public Car(string number) : base(number) { }

        public override double CalculateCharge()
        {
            return 30 + (GetParkingMinutes() * 0.16);
        }
    }

    // ================= TRUCK =================
    class Truck : Vehicle
    {
        public Truck(string number) : base(number) { }

        public override double CalculateCharge()
        {
            return 50 + (GetParkingMinutes() * 0.33);
        }
    }

    // ================= PARKING SLOT =================
    class ParkingSlot
    {
        public int SlotNumber { get; }
        public bool IsOccupied { get; private set; }
        public Vehicle Vehicle { get; private set; }

        public ParkingSlot(int number)
        {
            SlotNumber = number;
        }

        public void ParkVehicle(Vehicle v)
        {
            Vehicle = v;
            IsOccupied = true;
        }

        public void RemoveVehicle()
        {
            Vehicle = null;
            IsOccupied = false;
        }

        public override string ToString()
        {
            return IsOccupied
                ? $"Slot {SlotNumber}: Occupied by {Vehicle.VehicleNumber}"
                : $"Slot {SlotNumber}: Empty";
        }
    }

    // ================= TRANSACTION MODEL =================
    class Transaction
    {
        public DateTime Date { get; set; }
        public string VehicleNumber { get; set; }
        public double Amount { get; set; }
    }

    // ================= PARKING LOT =================
    class ParkingLot
    {
        private List<ParkingSlot> slots;
        private double totalRevenue = 0;

        // Store transactions in memory
        private List<Transaction> transactions = new List<Transaction>();

        public ParkingLot(int capacity)
        {
            slots = new List<ParkingSlot>();
            for (int i = 1; i <= capacity; i++)
                slots.Add(new ParkingSlot(i));
        }

        public void ParkVehicle(Vehicle vehicle)
        {
            foreach (var slot in slots)
            {
                if (!slot.IsOccupied)
                {
                    slot.ParkVehicle(vehicle);
                    Console.WriteLine($"Vehicle parked in slot {slot.SlotNumber}");
                    return;
                }
            }
            Console.WriteLine("No Available slots!");
        }

        public void RemoveVehicle(string number)
        {
            foreach (var slot in slots)
            {
                if (slot.IsOccupied && slot.Vehicle.VehicleNumber == number)
                {
                    Vehicle v = slot.Vehicle;
                    v.ExitTime = DateTime.Now;

                    double charge = v.CalculateCharge();
                    totalRevenue += charge;

                    // Save transaction in memory
                    transactions.Add(new Transaction
                    {
                        Date = DateTime.Now,
                        VehicleNumber = number,
                        Amount = charge
                    });

                    slot.RemoveVehicle();

                    Console.WriteLine($"Vehicle {number} removed.");
                    Console.WriteLine($"Parking Duration: {v.GetParkingMinutes()} minutes");
                    Console.WriteLine($"Parking Fee: ₹{charge:F2}");
                    return;
                }
            }
            Console.WriteLine("Vehicle not found!");
        }

        public void DisplayStatus()
        {
            foreach (var slot in slots)
                Console.WriteLine(slot);
        }

        public void ShowAdminReport()
        {
            Console.WriteLine("\n=== Admin Report ===");
            Console.WriteLine($"Total Revenue: ₹{totalRevenue:F2}");

            int occupied = slots.Count(s => s.IsOccupied);
            Console.WriteLine($"Currently Occupied Slots: {occupied}/{slots.Count}");
        }

        public void GenerateMonthlyReport(int month, int year)
        {
            var monthlyData = transactions
                .Where(t => t.Date.Month == month && t.Date.Year == year)
                .ToList();

            Console.WriteLine($"\nMonthly Report ({month}/{year})");
            Console.WriteLine($"Total Vehicles: {monthlyData.Count}");
            Console.WriteLine($"Total Revenue: ₹{monthlyData.Sum(t => t.Amount):F2}");
        }

        public void ClearTransactions()
        {
            transactions.Clear();
            Console.WriteLine("Transactions cleared!");
        }
    }

    // ================= MAIN =================
    class Program
    {
        static void Main()
        {
            ParkingLot lot = new ParkingLot(10);
            int choice;

            do
            {
                Console.WriteLine("\n--- Smart Parking System ---");
                Console.WriteLine("1. Park Vehicle");
                Console.WriteLine("2. Remove Vehicle");
                Console.WriteLine("3. View Parking Status");
                Console.WriteLine("4. Admin Panel");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter vehicle number: ");
                        string number = Console.ReadLine();

                        Console.Write("Enter type (Car/Bike/Truck): ");
                        string type = Console.ReadLine().ToLower();

                        Vehicle v = type switch
                        {
                            "car" => new Car(number),
                            "bike" => new Bike(number),
                            "truck" => new Truck(number),
                            _ => null
                        };

                        if (v != null) lot.ParkVehicle(v);
                        else Console.WriteLine("Invalid vehicle type!");
                        break;

                    case 2:
                        Console.Write("Enter vehicle number to remove: ");
                        lot.RemoveVehicle(Console.ReadLine());
                        break;

                    case 3:
                        lot.DisplayStatus();
                        break;

                    case 4:
                        Console.Write("Enter admin password: ");
                        string pass = Console.ReadLine();

                        if (pass == "sai@123")
                        {
                            int adminChoice;
                            do
                            {
                                Console.WriteLine("\n=== Admin Panel ===");
                                Console.WriteLine("1. Show Summary Report");
                                Console.WriteLine("2. Generate Monthly Report");
                                Console.WriteLine("3. Clear Transactions");
                                Console.WriteLine("4. Back");
                                Console.Write("Enter choice: ");
                                adminChoice = int.Parse(Console.ReadLine());

                                switch (adminChoice)
                                {
                                    case 1:
                                        lot.ShowAdminReport();
                                        break;

                                    case 2:
                                        Console.Write("Enter month (1-12): ");
                                        int m = int.Parse(Console.ReadLine());
                                        Console.Write("Enter year: ");
                                        int y = int.Parse(Console.ReadLine());
                                        lot.GenerateMonthlyReport(m, y);
                                        break;

                                    case 3:
                                        lot.ClearTransactions();
                                        break;
                                }

                            } while (adminChoice != 4);
                        }
                        else
                        {
                            Console.WriteLine("Wrong password!");
                        }
                        break;

                    case 5:
                        Console.WriteLine("Thank You!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (choice != 5);
        }
    }
}