using System.Security.Cryptography.X509Certificates;
using static OOP_Session01.Deliveryaddress;

namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1(A)
            /// لما نعمل كوبي للقيم ال موجوده في اول مكان ونحطها في مكان تاني 
            /// وبعدين نغير القيم دي التغيير هيكون في المكان الجديد بس المكان الاول القيم فيه هتكون زي الاول مش هتتغير 
            /// Struct (value type )
            /// stored in stack only
            #endregion
            #region Question 1(b)
            /// object (refrance type)
            /// الداتا بتكون متخزنه في ال heap 
            /// وال stack بيكون فيه العنوان بس 
            /// عنوان ال object 
            /// اي تغيير هيحصل في الاتنين 
            #endregion

            #region Question 2
            /// 1. No Data Protection 
            /// اي كلاس يقدر يغير في القيم
            /// 2. No Validation 
            /// يعني ممكن تكون زيرو او سالب 
            /// 3. no control 
            /// الكلاس مش قادر يتحكم في تعديل البيانات 
            #endregion

            DeliveryAddress address1 = new DeliveryAddress("cairo", "Benha Street", 15);
            DeliveryAddress address2 = address1;

            address2.City = "GIZA";
            address2.Street = "tahrier";
            address2.BuildingNumber = 10;

            Console.WriteLine(address1);
            Console.WriteLine(address2);

        }
        static void Main(string[] args)
        {
            Shipment shipment1 = new Shipment("sh100");
            DeliveryCenter center1 = new DeliveryCenter();

            Console.WriteLine(center.AddShipment(shipment1));
            Console.WriteLine(center.AddShipment(shipment2));

            center[2] = shipment1;
            shipment result = center1["sh100"]

                result.PrintShipment();

        }

        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("enter shipment" + (i + 1) + "Data");

                Console.WriteLine("Tracking code: ");
                string code = Console.ReadLine();

                Console.WriteLine("description: ");
                string description = Console.ReadLine();

                Console.WriteLine("weight: ");
                double weight = double.Parse(Console.WriteLine());

                Console.WriteLine("Deliveryfee: ");
                decimal fee = decimal.Parse(Console.WriteLine());

                Console.WriteLine("city: ");
                string city = Console.ReadLine();

                Console.WriteLine("street: ");
                string street = Console.ReadLine();

                Console.WriteLine("building number: ");
                int building = int.Parse(Console.WriteLine());

                
                DeliveryAddress address = new DeliveryAddress(city, street, building);

              
                Shipment shipment = new Shipment( code, description, weight, fee, address);

                bool added = center.AddShipment(shipment);

                if (added) 
                    Console.WriteLine("Shipment Added Successfully!");
                else
                    Console.WriteLine("Delivery Center is Full!");

            }


           
            Console.WriteLine("All Shipments");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("\nShipment Number " + (i + 1));

                Shipment s = center[i];

                s.PrintShipment();
            }

           
            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

           
            Shipment result = center[searchCode];

            
            if (!string.IsNullOrEmpty(result.TrackingCode))
            {
                Console.WriteLine("Shipment Found!");
                result.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            
            Console.WriteLine("copy demonstate");

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Nasr Street", 15);

            DeliveryAddress address2 = address1;

            address2.City = "Alexandria";

            Console.WriteLine("Original Address:");
            Console.WriteLine(address1);

            Console.WriteLine("Copied Address:");
            Console.WriteLine(address2);

            Console.ReadLine();
        }
    }

        
}  

