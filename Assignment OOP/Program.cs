using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        DeliveryCenter center = new DeliveryCenter();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("\nEnter Shipment " + (i + 1) + " Data");

            string trackingCode = ReadRequiredString("Tracking Code: ");
            string description = ReadRequiredString("Description: ");
            decimal weight = ReadPositiveDecimal("Weight: ");
            decimal deliveryFee = ReadPositiveDecimal("Delivery Fee: ");

            Console.WriteLine("\nEnter Destination Data");
            string city = ReadRequiredString("City: ");
            string street = ReadRequiredString("Street: ");
            int buildingNumber = ReadInteger("Building Number: ");

            DeliveryAddress address = new DeliveryAddress(
                city,
                street,
                buildingNumber);

            Shipment shipment = new Shipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                address);

            if (center.AddShipment(shipment))
            {
                Console.WriteLine("Shipment added successfully.");
            }
            else
            {
                Console.WriteLine("Delivery Center is full.");
            }
        }

        Console.WriteLine("\n--- All Shipments ---");

        for (int i = 0; i < 3; i++)
        {
            center[i].PrintShipment();
        }

        string searchCode = ReadRequiredString("\nEnter a tracking code to search: ");
        Shipment foundShipment = center[searchCode];

        if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
        {
            Console.WriteLine("\nShipment found:");
            foundShipment.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        Console.WriteLine("\n--- Struct Copy Test ---");

        DeliveryAddress originalAddress = new DeliveryAddress(
            "Cairo",
            "Tahrir Street",
            15);

        DeliveryAddress copiedAddress = originalAddress;
        copiedAddress.City = "Alexandria";
        copiedAddress.Street = "Corniche Road";

        Console.WriteLine("Original Address: " + originalAddress.GetFullAddress());
        Console.WriteLine("Copied Address: " + copiedAddress.GetFullAddress());
    }

    static string ReadRequiredString(string message)
    {
        while (true)
        {
            Console.Write(message);
            string value = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Input cannot be empty. Try again.");
        }
    }

    static decimal ReadPositiveDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";
            decimal value;

            bool isValid = decimal.TryParse(
                input,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out value);

            if (!isValid)
            {
                isValid = decimal.TryParse(
                    input,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out value);
            }

            if (isValid && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a number greater than zero.");
        }
    }

    static int ReadInteger(string message)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";
            int value;

            if (int.TryParse(input, out value))
            {
                return value;
            }

            Console.WriteLine("Please enter a valid integer.");
        }
    }
}
