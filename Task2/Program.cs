// See https://aka.ms/new-console-template for more information
public class Circle
{
    
    // Constant value for PI
    public const double PI = 3.14;

    // Method to calculate area
    public double GetArea(double radius)
    {
        return PI * radius * radius;
    }

    // Method to calculate perimeter
    public double GetPerimeter(double radius)
    {
        return 2 * PI * radius;
    }

    static void Main()
    {
        // Trying to change the constant value
        Circle.PI = 3.14159; // This will cause a compilation error

        Circle c = new Circle();
    }
}
