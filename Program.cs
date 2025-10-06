using System;
using System.Collections.Generic;

namespace InterfacesShapes
{
    // інтерфейс для фігури
    interface IShape
    {
        void Draw();
    }

    // інтерфейс для кольорової фігури (успадковується від IShape)
    interface IColoredShape : IShape
    {
        void SetColor(string color);
    }

    // клас коло, реалізує інтерфейс IColoredShape
    class Circle : IColoredShape
    {
        private string color; // поле для зберігання кольору

        public Circle(string color)
        {
            this.color = color;
        }

        // метод для малювання (умовно)
        public void Draw()
        {
            Console.WriteLine($"Це коло кольору: {color}");
        }

        // метод для задання кольору
        public void SetColor(string color)
        {
            this.color = color;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // список з інтерфейсами IShape
            List<IShape> shapes = new List<IShape>();

            // додаю кола з різними кольорами
            shapes.Add(new Circle("червоний"));
            shapes.Add(new Circle("зелений"));
            shapes.Add(new Circle("синій"));

            // вивід на екран
            foreach (IShape shape in shapes)
            {
                shape.Draw();
            }

            Console.ReadKey();
        }
    }
}

