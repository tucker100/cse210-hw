using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Test each class on its own
        Square testSquare = new Square("Red", 3);
        Console.WriteLine($"Square: {testSquare.GetColor()}, area {testSquare.GetArea()}");

        Rectangle testRectangle = new Rectangle("Blue", 4, 5);
        Console.WriteLine($"Rectangle: {testRectangle.GetColor()}, area {testRectangle.GetArea()}");

        Circle testCircle = new Circle("Green", 6);
        Console.WriteLine($"Circle: {testCircle.GetColor()}, area {testCircle.GetArea():F2}");
        Console.WriteLine();

        // Store different shapes in one list of the base type
        List<Shape> shapes = new List<Shape>();
        shapes.Add(new Square("Red", 3));
        shapes.Add(new Rectangle("Blue", 4, 5));
        shapes.Add(new Circle("Green", 6));

        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();
            Console.WriteLine($"The {color} shape has an area of {area:F2}.");
        }
    }
}
