//Question 1 (a):

//A class is a reference type, while a struct is a value type. When we assign a class variable to another variable,
//    the reference is copied, so both variables refer to the same object. When we assign a struct variable to another variable, its value is copied.


//Question 1 (b):

//Classes are more suitable for large applications because they support inheritance, polymorphism, and reference sharing. 
//    They also make it easier to organize complex objects and reuse code

//Question 2:
//a) Which class is the parent class?

//Answer: Shipment

//b) Which class is the child class?

//Answer: ExpressShipment

//c) What members are inherited by ExpressShipment?

//Answer: TrackingCode.

//d) Why is inheritance better than duplicating the same code in multiple classes?

//Answer:

//Inheritance promotes code reusability, reduces code duplication, and makes the application easier to maintai

using assignment_6;
using System;

class program
{
    static void Main()
    {
        Console.WriteLine("SMART DELIVERY MANAGEMENT SYSTEM");

        Console.Write("\nEnter Center Name: ");
        string centerName = Console.ReadLine();

        DeliveryCenter center = new DeliveryCenter(centerName);

        // Standard Shipment

        Console.WriteLine("\n--- Standard Shipment ---");

        Console.Write("Tracking Code: ");
        string code1 = Console.ReadLine();

        Console.Write("Description: ");
        string desc1 = Console.ReadLine();

        Console.Write("Weight: ");
        decimal weight1 = decimal.Parse(Console.ReadLine());

        Console.Write("Delivery Fee: ");
        decimal fee1 = decimal.Parse(Console.ReadLine());

        Console.Write("City: ");
        string city1 = Console.ReadLine();

        Console.Write("Street: ");
        string street1 = Console.ReadLine();

        Console.Write("Building Number: ");
        int building1 = int.Parse(Console.ReadLine());

        DeliveryAddress address1 =
            new DeliveryAddress(city1, street1, building1);

        StandardShipment standard = new StandardShipment(
            code1, desc1, weight1, fee1, address1);

        // Express Shipment

        Console.WriteLine("\n--- Express Shipment ---");

        Console.Write("Tracking Code: ");
        string code2 = Console.ReadLine();

        Console.Write("Description: ");
        string desc2 = Console.ReadLine();

        Console.Write("Weight: ");
        decimal weight2 = decimal.Parse(Console.ReadLine());

        Console.Write("Delivery Fee: ");
        decimal fee2 = decimal.Parse(Console.ReadLine());

        Console.Write("City: ");
        string city2 = Console.ReadLine();

        Console.Write("Street: ");
        string street2 = Console.ReadLine();

        Console.Write("Building Number: ");
        int building2 = int.Parse(Console.ReadLine());

        Console.Write("Extra Fee: ");
        decimal extraFee = decimal.Parse(Console.ReadLine());

        DeliveryAddress address2 =
            new DeliveryAddress(city2, street2, building2);

        ExpressShipment express = new ExpressShipment(
            code2, desc2, weight2, fee2, address2, extraFee);

        // International Shipment

        Console.WriteLine("\n--- International Shipment ---");

        Console.Write("Tracking Code: ");
        string code3 = Console.ReadLine();

        Console.Write("Description: ");
        string desc3 = Console.ReadLine();

        Console.Write("Weight: ");
        decimal weight3 = decimal.Parse(Console.ReadLine());

        Console.Write("Delivery Fee: ");
        decimal fee3 = decimal.Parse(Console.ReadLine());

        Console.Write("City: ");
        string city3 = Console.ReadLine();

        Console.Write("Street: ");
        string street3 = Console.ReadLine();

        Console.Write("Building Number: ");
        int building3 = int.Parse(Console.ReadLine());

        Console.Write("Destination Country: ");
        string country = Console.ReadLine();

        Console.Write("Customs Fee: ");
        decimal customsFee = decimal.Parse(Console.ReadLine());

        DeliveryAddress address3 =
            new DeliveryAddress(city3, street3, building3);

        InternationalShipment international =
            new InternationalShipment(
                code3,
                desc3,
                weight3,
                fee3,
                address3,
                country,
                customsFee);

        // Add Shipments

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        // Print All Shipments

        center.PrintAllShipments();

        // Search Shipment

        Console.WriteLine("\n--- Search Shipment ---");

        Console.Write("Enter Tracking Code: ");
        string searchCode = Console.ReadLine();

        Shipment result = center[searchCode];

        if (result != null)
        {
            Console.WriteLine("\nShipment Found:");
            result.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        // Remove Shipment

        Console.WriteLine("\n--- Remove Shipment ---");

        Console.Write("Enter Tracking Code: ");
        string removeCode = Console.ReadLine();

        bool removed = center.RemoveShipment(removeCode);

        if (removed)
            Console.WriteLine("Shipment Removed Successfully.");
        else
            Console.WriteLine("Shipment not found.");

        // Print Remaining Shipments

        Console.WriteLine("\n--- Remaining Shipments ---");

        center.PrintAllShipments();

        Console.WriteLine("\nProgram Finished.");
    }
}


        

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return Street + ", Building " + BuildingNumber + ", " + City;
    }
}

