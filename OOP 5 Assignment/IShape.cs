using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_5_Assignment
{
    public interface IShape
    {
        public double Area { get; }
        public void DisplayShapeInfo()
    }

    public interface ICircle : IShape
    {
        public double Radius { get; set; }
    }

    public class Circle : ICircle
    {
        public double Radius { get; set; }
        public double Area => Math.PI * Radius * Radius;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Radius: {Radius}, Area: {Area}");
        }
    }

    public interface IRectangle : IShape
    {
        public double Height { get; set; }
        public double Width { get; set; }
    }

    public class Rectangle : IRectangle
    {
        public double Height { get; set; }
        public double Width { get; set; }
        public double Area => Height * Width;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Height: {Height}, Width: {Width}, Area: {Area}");
        }
    }
}
