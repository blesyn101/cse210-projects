using System;

class Program
{
    static void Main(string[] args)
    {
        //List of shapes
        List<Shape> shapes = new List<Shape>();

        // Create diff shapes
        Square square = new Square("blue", 5);
        Rectangle rectangle = new Rectangle("red", 4, 6);
        Circle circle = new Circle("green", 3);

        // Add shapes to the list
        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(circle);

        // Loop through the shapes
        foreach (Shape shape in shapes)
        {
            Console.WriteLine(shape.GetColor());
            Console.WriteLine(shape.GetArea());
        }
    }
}