using System.Runtime.CompilerServices;

using System;
using System.Collections.Generic;
using System.Linq;


public abstract class Vehicle
{
    private string make;
    private string model;
    private int year;
    private double dailyRate;


    public string Make
    {
        get => make;
        set => make = value;
    }

    public string Model
    {
        get => model;
        set => model = value;
    }

    public int Year
    {
        get => year;
        set => year = value;
    }

    public double DailyRate
    {
        get => dailyRate;
        set
        {
            if (value <= 0)
                throw new ArgumentException("DailyRate must be greater than 0.");
            dailyRate = value;
        }
    }

   
    public Vehicle(string make, string model, int year, double dailyRate)
    {
        Make = make;
        Model = model;
        Year = year;
        DailyRate = dailyRate;
    }

    
    public abstract double CalculateRentalCost(int days);

    
    public virtual string GetDescription()
    {
        return $"{Year} {Make} {Model} — RM {DailyRate:F2}/day";
    }
}


public class Car : Vehicle
{
    public int NumPassengers { get; set; }

    public Car(string make, string model, int year, double dailyRate, int numPassengers)
        : base(make, model, year, dailyRate)
    {
        NumPassengers = numPassengers;
    }

    public override double CalculateRentalCost(int days)
    {
        return DailyRate * days;
    }

    public override string GetDescription()
    {
        return $"{Year} {Make} {Model} ({NumPassengers} passengers) — RM {DailyRate:F2}/day";
    }
}


public class Motorcycle : Vehicle
{
    public bool HasSidecar { get; set; }

    public Motorcycle(string make, string model, int year, double dailyRate, bool hasSidecar)
        : base(make, model, year, dailyRate)
    {
        HasSidecar = hasSidecar;
    }

    public override double CalculateRentalCost(int days)
    {
      
        if (!HasSidecar)
            return DailyRate * days * 0.90;
        return DailyRate * days;
    }

    public override string GetDescription()
    {
        string sidecarInfo = HasSidecar ? "with sidecar" : "no sidecar";
        return $"{Year} {Make} {Model} ({sidecarInfo}) — RM {DailyRate:F2}/day";
    }
}


public class Truck : Vehicle
{
    public double PayloadTons { get; set; }

    public Truck(string make, string model, int year, double dailyRate, double payloadTons)
        : base(make, model, year, dailyRate)
    {
        PayloadTons = payloadTons;
    }

    public override double CalculateRentalCost(int days)
    {
        
        double surchargePerDay = 30 * PayloadTons;
        return (DailyRate + surchargePerDay) * days;
    }

    public override string GetDescription()
    {
        return $"{Year} {Make} {Model} ({PayloadTons} tons) — RM {DailyRate:F2}/day";
    }
}


class Program
{
    static void Main(string[] args)
    {
        
        List<Vehicle> fleet = new List<Vehicle>
        {
            new Car("Toyota", "Camry", 2022, 150.00, 5),
            new Motorcycle("Honda", "CBR", 2021, 80.00, false),
            new Truck("Volvo", "FH", 2020, 200.00, 8.5)
        };

        int rentalDays = 5;

        foreach (Vehicle v in fleet)
        {
            Console.WriteLine(v.GetDescription());
            Console.WriteLine($"  5-day rental cost: RM {v.CalculateRentalCost(rentalDays):F2}");
            Console.WriteLine();
        }

        Vehicle mostExpensive = fleet.OrderByDescending(v => v.CalculateRentalCost(rentalDays)).First();
        Console.WriteLine($"Most expensive: {mostExpensive.Year} {mostExpensive.Make} {mostExpensive.Model} — RM {mostExpensive.CalculateRentalCost(rentalDays):F2}");
    }
}
