using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZD5_All_inclusive
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Задача 1: Книга
        private void btnTask1_Click(object sender, EventArgs e)
        {
            txtOutput.Clear();
            txtOutput.AppendText("Задача 1: Класс \"Книга\"\r\n");

            Book book1 = new Book();
            book1.title = "Война и мир";
            book1.pages = 1200;

            Book book2 = new Book();
            book2.title = "1984";
            book2.pages = 300;

            Book book3 = new Book();
            book3.pages = 500; 

            txtOutput.AppendText(book1.GetInfo() + "\r\n");
            txtOutput.AppendText(book2.GetInfo() + "\r\n");
            txtOutput.AppendText(book3.GetInfo() + "\r\n");
        }

        // Задача 2: Студент
        private void btnTask2_Click(object sender, EventArgs e)
        {
            txtOutput.Clear();
            txtOutput.AppendText("Задача 2: Класс \"Студент\"\r\n");

            Student student1 = new Student(); 
            Student student2 = new Student("Мария");
            Student student3 = new Student("Петр", 22);

            txtOutput.AppendText(student1.PrintInfo() + "\r\n");
            txtOutput.AppendText(student2.PrintInfo() + "\r\n");
            txtOutput.AppendText(student3.PrintInfo() + "\r\n");
        }

        // Задача 3: Автомобиль
        private void btnTask3_Click(object sender, EventArgs e)
        {
            txtOutput.Clear();
            txtOutput.AppendText("Задача 3: Класс \"Автомобиль\"\r\n");

            Car car1 = new Car
            {
                brand = "Toyota",
                model = "Camry",
                year = 2020
            };

            Car car2 = new Car
            {
                brand = "BMW",
                model = "X5",
                year = 2022
            };

            Car car3 = new Car
            {
                brand = "Lada",
                model = "Vesta"
            };

            txtOutput.AppendText(car1.GetInfo() + "\r\n");
            txtOutput.AppendText(car2.GetInfo() + "\r\n");
            txtOutput.AppendText(car3.GetInfo() + "\r\n");
        }

        // Задача 4: Треугольник
        private void btnTask4_Click(object sender, EventArgs e)
        {
            txtOutput.Clear();
            txtOutput.AppendText("Задача 4: Класс \"Треугольник\"\r\n");

            Triangle triangle1 = new Triangle(3, 4, 5);
            Triangle triangle2 = new Triangle(1, 2, 4);

            txtOutput.AppendText(triangle1.PrintSides() + "\r\n");
            txtOutput.AppendText("Треугольник валидный: " + triangle1.IsValid() + "\r\n\r\n");

            txtOutput.AppendText(triangle2.PrintSides() + "\r\n");
            txtOutput.AppendText("Треугольник валидный: " + triangle2.IsValid() + "\r\n");
        }

        // Задача 5: Точка
        private void btnTask5_Click(object sender, EventArgs e)
        {
            txtOutput.Clear();
            txtOutput.AppendText("Задача 5: Класс \"Точка\"\r\n");

            Point point1 = new Point(10, 20);

            (int x, int y) = point1;
            txtOutput.AppendText($"Точка 1: X={x}, Y={y}\r\n");

            Point point2 = new Point(5, 7);

            (int _, int y2) = point2;
            txtOutput.AppendText($"Точка 2: Y={y2} (X проигнорирован)\r\n");
        }
    }
}