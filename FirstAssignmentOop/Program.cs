
using System.ComponentModel;
namespace FirstAssignmentOop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Console.WriteLine("Smart Delivery Managment System");
             DeliveryAddress deliveryAddress = new DeliveryAddress(City: "assuit", Street: "azahra", BuildingNumber: 10);
             Console.WriteLine(deliveryAddress.GetFullAddree());
             DeliveryAddress deliveryAddress1 = deliveryAddress;
             deliveryAddress1.buildingNumber = 15;
             Console.WriteLine(deliveryAddress.GetFullAddree());
             Console.WriteLine(deliveryAddress1.GetFullAddree());
             DeliveryCenter deliveryCenter = new DeliveryCenter();
             Shipment shipment = new Shipment();
             for (int i = 0; i < 3; i++)
             {
                 Console.WriteLine("Enter your shipment info");
                 Console.Write("Enter TrackingCode:");
                 shipment.TrackingCode = Console.ReadLine();
                 Console.Write("Enter Description:");
                 shipment.Description = Console.ReadLine();
                 Console.Write("Enter weight:");
                 shipment.Weight = int.Parse(Console.ReadLine());
                 Console.Write("Enter DeliveryFee:");
                 shipment.DeliveryFee = decimal.Parse(Console.ReadLine());
                 Console.Write("Enter Destination");
                 Console.Write("Enter city:");
                 deliveryAddress.city = Console.ReadLine();
                 Console.Write("Enter Street:");
                 deliveryAddress.street = Console.ReadLine();
                 Console.Write("Enter buildingNumber:");
                 deliveryAddress.buildingNumber = int.Parse(Console.ReadLine());
                 Console.WriteLine("Shipment Added Successfully");
                 Console.WriteLine("---------------------------------------");
                 Console.WriteLine($"TrackingCode:{shipment.TrackingCode}");
                 Console.WriteLine($"Description:{shipment.Description}");
                 Console.WriteLine($"Weight:{shipment.Weight}");
                 Console.WriteLine($"DeliveryFee:{shipment.DeliveryFee}");
                 Console.Write($"Destination:{deliveryAddress.buildingNumber},");
                 Console.Write($"{deliveryAddress.street},");
                 Console.WriteLine($"{deliveryAddress.city}");
                 Console.WriteLine($"EstimatedCost :{shipment.EstimatedCost}");
                 Console.WriteLine("---------------------------------------");
             }
             Console.Write("Enter TrackingCode:");
             string trackCode = Console.ReadLine();
             Shipment result = deliveryCenter[trackCode];
             if (result != null)
             {
                 Console.WriteLine("shipment is found");
                 Console.Write($"trackingcode:{result.TrackingCode}");
                 Console.WriteLine($"description:{result.Description}");
             }
             else
             {
                 Console.WriteLine("Shipment not found");
             }
             // DeliveryCenter deliveryCenter = new DeliveryCenter();
             Console.WriteLine("Enter Delivery Center Name");
             deliveryCenter.centerName = Console.ReadLine();
             Console.WriteLine("Shipment Added Successfully");
             Console.WriteLine("Shipment Added Successfully");
             Console.WriteLine("Shipment Added Successfully");
             Console.WriteLine("==========================================");
             Console.WriteLine($"Delivery Center :{deliveryCenter.centerName}");
             Console.WriteLine("==========================================");
             StandardShipment standardShipment = new StandardShipment("SHOO1", "Laptop", 3, 44, deliveryAddress);
             Console.WriteLine("Standard Shipment");
             Console.WriteLine($"TrackingCode:{standardShipment.TrackingCode}");
             Console.WriteLine($"Description:{standardShipment.Description}");
             Console.WriteLine($"Weight:{standardShipment.Weight}KG");
             Console.WriteLine($"Delivery Fee{standardShipment.DeliveryFee}EGP");
             Console.WriteLine($"Estimated Cost:{standardShipment.EstimatedCost}EGP");
             Console.WriteLine("---------------------------------------------");
             ExpressShipment expressShipment = new ExpressShipment("Cs", "Computer Science", 4, 55, deliveryAddress, 55);
             Console.WriteLine("Express Shipment");
             Console.WriteLine($"TrackingCode:{expressShipment.TrackingCode}");
             Console.WriteLine($"Description:{expressShipment.Description}");
             Console.WriteLine($"Weight:{expressShipment.Weight}KG");
             Console.WriteLine($"Delivery Fee{expressShipment.DeliveryFee}EGP");
             Console.WriteLine($"Estimated Cost:{expressShipment.EstimatedCost}EGP");
             Console.WriteLine("---------------------------------------------");
             InternationalShipment internationalShipment = new InternationalShipment("SE", "Software Engineering", 4, 55, deliveryAddress, "Egypt", 55);
             Console.WriteLine("International Shipment");
             Console.WriteLine($"TrackingCode:{internationalShipment.TrackingCode}");
             Console.WriteLine($"Description:{internationalShipment.Description}");
             Console.WriteLine($"Weight:{internationalShipment.Weight}KG");
             Console.WriteLine($"Delivery Fee{internationalShipment.DeliveryFee}EGP");
             Console.WriteLine($"Estimated Cost:{internationalShipment.EstimatedCost}EGP");
             Console.WriteLine($"Destination Country :{internationalShipment.DestinationCountry}");
             Console.WriteLine($"Delivery Fee{internationalShipment.CustomsFee}EGP");
             Console.WriteLine("---------------------------------------------");
             Console.WriteLine("Enter Tracking Code To Remove: ");
             trackCode = Console.ReadLine();
             deliveryCenter.RemoveShipment(trackCode);
             Console.WriteLine("Shipment Removed Successfully. ");
             Console.WriteLine("==========================================");
             Console.WriteLine("Remaing Shipments");
             Console.WriteLine("==========================================");
             deliveryCenter.PrintAllShipmment();*/

            //  Shipment shipment = new Shipment();
            /* DeliveryAddress address = new DeliveryAddress();
               Console.WriteLine("==========================================");
               Console.WriteLine("Delivery Center");
               Console.WriteLine("==========================================");
               Driver driver = new Driver();

               DeliveryCenter deliveryCenter = new DeliveryCenter();
               deliveryCenter.Driver = driver;
               driver.DriverName = "Ahmed";
               Console.WriteLine($"Driver:{driver.DriverName}");
               Console.WriteLine("------------------------------------------");
               Console.WriteLine("Standerd Shipment");
               StandardShipment standardShipment = new StandardShipment(trackingCode: "cs", description: "Computer Science", weight: 11, deliveryFee: 55, destination: address);
               Console.WriteLine($"Tracking Code:{standardShipment.TrackingCode}");
               Console.WriteLine($"Description:{standardShipment.Description}");
               Console.WriteLine($"Weight:{standardShipment.Weight}kg");
               Console.WriteLine($"DeliveryFee:{standardShipment.DeliveryFee}EGP");
               Console.WriteLine($"Estimated Cost:{standardShipment.EstimatedCost}EGP");
               Console.WriteLine("------------------------------------------");
               Console.WriteLine("Express Shipment");
               ExpressShipment expressShipment = new ExpressShipment(trackingCode: "cs", description: "Computer Science", weight: 11, deliveryFee: 55, destination: address, extraFee: 55);
               Console.WriteLine($"Tracking Code:{expressShipment.TrackingCode}");
               Console.WriteLine($"Description:{expressShipment.Description}");
               Console.WriteLine($"Weight:{expressShipment.Weight} KG");
               Console.WriteLine($"DeliveryFee:{expressShipment.DeliveryFee}  EGP");
               Console.WriteLine($"Extra fee:{expressShipment.ExtraFee} EGP");
               Console.WriteLine($"Estimated Cost:{expressShipment.EstimatedCost} EGP");
               Console.WriteLine("------------------------------------------");
               Console.WriteLine("Internatonal Shipment");
               InternationalShipment internationalShipment = new InternationalShipment(trackingCode: "cs", description: "Computer Science", weight: 11, deliveryFee: 55, destination: address, destinationCountry: "Egypt", customsFee: 44);
               Console.WriteLine($"Tracking Code:{internationalShipment.TrackingCode}");
               Console.WriteLine($"Description:{internationalShipment.Description}");
               Console.WriteLine($"Weight:{internationalShipment.Weight} EGP");
               Console.WriteLine($"DeliveryFee:{internationalShipment.DeliveryFee} EGP");
               Console.WriteLine($"Destination Country:{internationalShipment.DestinationCountry} ");
               Console.WriteLine($"Custom Fee:{internationalShipment.CustomsFee} EGP");
               Console.WriteLine($"Estimated Cost:{internationalShipment.EstimatedCost} EGP");
               Console.WriteLine("==========================================");
               Console.WriteLine("Printing by using Delivery Helper...");
               Console.WriteLine("Standard Shipment Printed Successfully.");
               Console.WriteLine("Express Shipment Printed Successfully.");
               Console.WriteLine("International Shipment Printed Successfully.");
               Console.WriteLine("==========================================");
               Console.WriteLine("Updating Weight...");
               standardShipment.Weight = 5;
               Console.WriteLine($"Orignal Weight:{standardShipment.Weight} KG");
               standardShipment.UpdataWeight(10);
               Console.WriteLine($"Update Weight:{standardShipment.Weight} KG");
               standardShipment.UpdataWeight(standardShipment.Weight, 15);
               Console.WriteLine($"Update Weight After Packing:{standardShipment.Weight} KG");
               Console.WriteLine("==========================================");
               Console.WriteLine("Printing Using Shipment[]...");
               Console.WriteLine("Express shipment");
               expressShipment.PrintShipment();
               Console.WriteLine("-----------------------------------------");
               Console.WriteLine("Standerd shipment ");
               standardShipment.PrintShipment();
               Console.WriteLine("-----------------------------------------");
               Console.WriteLine("international shipment");
               internationalShipment.PrintShipment();*/

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Driver driver = new Driver();
            Console.WriteLine("Standerd Shipment");
            DeliveryAddress deliveryAddress=new DeliveryAddress();
            StandardShipment standardShipment=new StandardShipment(trackingCode: "SH001",description: "Laptop",weight:4,deliveryFee:44,destination:deliveryAddress);
            Console.WriteLine($"Tracking Code : {standardShipment.TrackingCode}");
            Console.WriteLine($"Description : {standardShipment.Description}");
            Console.WriteLine($"Estimated Cost: {standardShipment.EstimatedCost()} EGP");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("Express Shipment");
            ExpressShipment expressShipment=new ExpressShipment(trackingCode: "SH002",description:"PC",weight:4,deliveryFee:11,destination:deliveryAddress,extraFee:14);
            Console.WriteLine($"Tracking Code : {expressShipment.TrackingCode}");
            Console.WriteLine($"Extra Fee : {expressShipment.ExtraFee}");
            Console.WriteLine($"Estimated Cost: {expressShipment.EstimatedCost()} EGP");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("Express Shipment");
            InternationalShipment internationalShipment = new InternationalShipment(trackingCode: "SH003", description: "PC", weight: 4, deliveryFee: 11, destination: deliveryAddress, destinationCountry:"Egypt",customsFee:44);
            Console.WriteLine($"Tracking Code : {internationalShipment.TrackingCode}");
            Console.WriteLine($"DestinationCountry : {internationalShipment.DestinationCountry}");
            Console.WriteLine($"Estimated Cost: {internationalShipment.EstimatedCost()} EGP");
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine(standardShipment.GetTrackingStatus());
            Console.WriteLine(expressShipment.GetTrackingStatus());
            Console.WriteLine(internationalShipment.GetTrackingStatus());
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine($"Standerd Shipment Insurance:{standardShipment.CalculateInsurance()}");
            Console.WriteLine($"Exress Shipment Insurance:{expressShipment.CalculateInsurance()}");
            Console.WriteLine($"International Shipment Insurance:{internationalShipment.CalculateInsurance()}");
            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

        }
        /*Sealed class is a class can inheritant from any class but can not inhterite from it
         sealed method is a method can not override from it but it can override from another method 
         */


    }
}
