using System;

namespace ZD5_All_inclusive
{
    public class Student
    {
        public string name;
        public int age;

        public Student() : this("Иван", 18)
        {
        }

        public Student(string name) : this(name, 18)
        {
        }

        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public string PrintInfo()
        {
            return $"Имя: {name}, Возраст: {age}";
        }
    }
}