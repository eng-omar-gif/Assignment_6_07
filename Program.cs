
using System.Numerics;

namespace Assignment_OOP02
/*

 Question 1 

     A- Class is a reference type, while a Struct is a value type. Classes support inheritance, while structs cannot inherit from other classes or structs.When a class object is assigned to another variable, both variables refer to the same object.
        When a struct is assigned, its value is copied.Classes are suitable for complex objects, while structs are suitable for small data structures.


     B-  Classes are more suitable for large applications because they support inheritance and polymorphism,
        promote code reusability, reduce code duplication, and make the

 Question 2

 
    A - the parent class is class Shipment
 
    B - the child class is class ExpressShipment

    C - the members are inherited by ExpressShipment is TrackingCode
    ExpressShipment inherits the accessible members of Shipment

    D - to avoid repeat our code when make alot of classes have the same fields and property
    inheritance promotes code reusability, reduces code duplication, makes the code easier to maintain,
    and allows child classes to extend or customize the functionality of the parent class.
*/



{

    internal class Program
    {
        static void Main(string[] args)
        {
            // ==============================
            //      DELIVERY CENTER
            // ==============================

            Console.WriteLine("========================================");
            Console.WriteLine("          DELIVERY CENTER SYSTEM");
            Console.WriteLine("========================================");

            Console.Write("\nEnter Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);


            // ==============================
            //      ADD STANDARD SHIPMENT
            // ==============================

            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine("          STANDARD SHIPMENT");
            Console.WriteLine("----------------------------------------");

            StandardShipment standard = ReadStandardShipment();

            center.AddShipment(standard);


            // ==============================
            //      ADD EXPRESS SHIPMENT
            // ==============================

            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine("           EXPRESS SHIPMENT");
            Console.WriteLine("----------------------------------------");

            ExpressShipment express = ReadExpressShipment();

            center.AddShipment(express);


            // ==============================
            //      ADD INTERNATIONAL SHIPMENT
            // ==============================

            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine("        INTERNATIONAL SHIPMENT");
            Console.WriteLine("----------------------------------------");

            InternationalShipment international = ReadInternationalShipment();

            center.AddShipment(international);


            // ==============================
            //      DISPLAY ALL SHIPMENTS
            // ==============================

            Console.WriteLine("\n========================================");
            Console.WriteLine("             ALL SHIPMENTS");
            Console.WriteLine("========================================");

            center.PrintAllShipments();


            // ==============================
            //      SEARCH SHIPMENT
            // ==============================

            Console.WriteLine("\n========================================");
            Console.WriteLine("             SEARCH SHIPMENT");
            Console.WriteLine("========================================");

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found!");
                Console.WriteLine("----------------------------------------");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("\nShipment Not Found!");
            }


            // ==============================
            //      REMOVE SHIPMENT
            // ==============================

            Console.WriteLine("\n========================================");
            Console.WriteLine("             REMOVE SHIPMENT");
            Console.WriteLine("========================================");

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
            {
                Console.WriteLine("\nShipment Removed Successfully!");
            }
            else
            {
                Console.WriteLine("\nShipment Not Found!");
            }


            // ==============================
            //      REMAINING SHIPMENTS
            // ==============================

            Console.WriteLine("\n========================================");
            Console.WriteLine("          REMAINING SHIPMENTS");
            Console.WriteLine("========================================");

            center.PrintAllShipments();


            // ==============================
            //          END PROGRAM
            // ==============================

            Console.WriteLine("\n========================================");
            Console.WriteLine("             END OF PROGRAM");
            Console.WriteLine("========================================");

            Console.ReadKey();
        }


        // ========================================
        //          HELPER METHODS
        // ========================================

        static DeliveryAddress ReadAddress()
        {
            Console.Write("\nCity: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber = int.Parse(Console.ReadLine());

            return new DeliveryAddress(city, street, buildingNumber);
        }


        static StandardShipment ReadStandardShipment()
        {
            Console.Write("\nTracking Code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address = ReadAddress();

            return new StandardShipment(
                code, description, weight, fee, address
            );
        }


        static ExpressShipment ReadExpressShipment()
        {
            Console.Write("\nTracking Code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address = ReadAddress();

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            return new ExpressShipment(
                code, description, weight, fee, address, extraFee
            );
        }


        static InternationalShipment ReadInternationalShipment()
        {
            Console.Write("\nTracking Code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address = ReadAddress();

            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            return new InternationalShipment(
                code, description, weight, fee, address, country, customsFee
            );
        }
    }

}