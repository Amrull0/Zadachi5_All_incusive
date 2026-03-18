using System;

namespace ZD5_All_inclusive
{
    public class Car
    {
        public string brand = "Unknown";
        public string model = "Unknown";
        public int year = 2000;

        public Car()
        {
        }

        public string GetInfo()
        {
            return $"Автомобиль: {brand} {model}, {year} год";
        }
    }
}