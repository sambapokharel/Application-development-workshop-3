namespace Task1;

public class Program
{
    public static void Main()
    {
        Operators op = new Operators();
    int sum = Operators.Add(5, 3);
    int difference = Operators.Subtract(10, 4);
    int product = Operators.Multiply(4, 7);
    int quotient = Operators.Divide(20, 5);
    string oddEven = Operators.OddEvenFinder(15);   

    Console.WriteLine($"Sum: {sum}");
    Console.WriteLine($"Difference: {difference}");
    Console.WriteLine($"Product: {product}");
    Console.WriteLine($"Quotient: {quotient}");
    Console.WriteLine($"Odd/Even: {oddEven}");
    }
    
}