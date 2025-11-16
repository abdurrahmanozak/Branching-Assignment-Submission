
using System;

class ParcelShippingQuote
{
    static void Main()
    {
        Console.WriteLine("*** PACKAGE EXPRESS - QUOTE CALCULATOR ***");
        Console.WriteLine("Follow the instructions to get your shipping price.
");

        Console.Write("Weight of your parcel (in pounds): ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal weight))
        {
            Console.WriteLine("Invalid input. Please enter a numeric weight.");
            return;
        }

        if (weight > 50)
        {
            Console.WriteLine("This parcel is too heavy for Package Express delivery.");
            return;
        }

        Console.Write("Enter the parcel's width (inches): ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal width))
        {
            Console.WriteLine("Invalid width value.");
            return;
        }

        Console.Write("Enter the parcel's height (inches): ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal height))
        {
            Console.WriteLine("Invalid height value.");
            return;
        }

        Console.Write("Enter the parcel's length (inches): ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal length))
        {
            Console.WriteLine("Invalid length value.");
            return;
        }

        decimal dimensionSum = width + height + length;

        if (dimensionSum > 50)
        {
            Console.WriteLine("Parcel size exceeds the allowable shipping dimensions.");
            return;
        }

        decimal cost = (width * height * length * weight) / 100m;
        Console.WriteLine($"
Estimated Shipping Fee: ${cost:F2}");
        Console.WriteLine("Thanks for trusting Package Express!");
    }
}
