using System;

namespace ConsoleApp1
{
    public abstract class Vehicle
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }

        protected Vehicle(int id, string model, int year, string color)
        {
            Id = id;
            Model = model;
            Year = year;
            Color = color;
        }

        public virtual void ShowShortInfo()
        {
            Console.WriteLine($"[{Id}] {Model} ({Year})");
        }


        public virtual void ShowFullInfo()
        {
            Console.WriteLine("=== INFORMACJE O POJEŹDZIE ===");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Rok: {Year}");
            Console.WriteLine($"Kolor: {Color}");
            Console.WriteLine("=============================");
        }
    }
}