using System;
using System.Security.Cryptography.X509Certificates;

namespace Task1;

public class Operators
{
    public static int Add(int a, int b)
    {
        return a + b;
    }
    public static int Subtract(int a, int b)
    {
        return a - b;
    }
    public static int Multiply(int a, int b)
    {
        return a * b;
    }
    public static int Divide(int a, int b)
    {
        return a / b;
        
        }
    public static string OddEvenFinder(int number)
    {
        string result = number % 2 == 0 ? "Even" : "Odd";
        return result;
    }
}
