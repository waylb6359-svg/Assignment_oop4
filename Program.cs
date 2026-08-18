namespace Assignment_oop4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1  Abstraction

            #region a)  What is Abstraction in Object-Oriented Programming?
            //Abstraction : يعني إننا نظهر للمستخدم المعلومات والوظائف المهمة فقط، ونخفي تفاصيل التنفيذ الداخلية اللي مش محتاج يعرفها.

            #endregion


            #region b)  Why is abstraction considered one of the four pillars of OOP?
            //عشان بتخفي التفاصيل اللي مش مهمة وبتظهر بس الحاجات الأساسية اللي محتاج أتعامل معاها.

            #endregion
            #endregion

            /////////////////////////////////////////////////////////////////////////////////////////////

            #region Q2  Abstract Classes vs. Interfaces

            #region a)  What is the difference between an Abstract Class and an Interface?
            //Abstract Class: ممكن تحتوي على بيانات (fields) وmethods عادية وabstract methods، وممكن يكون ليها constructor.
            //Interface: بتحدد قواعد/ عقد الكلاس لازم يلتزم بيها، والكلاس يقدر يطبق أكتر من Interface.
            #endregion

            #region b)  When would you choose an Interface instead of an Abstract Class?
            //abstract:الكلاس يقدر يرث من الكلاس واحدة بس
            //interfaces:لكن الكلاس  يقدر يعمل Implement لأكتر من Interface.
            #endregion

            #region c)  Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //الـ Interface بتحدد عقد (Contract) بيوضح الحاجات اللي الـ Class لازم ينفذها.
            #endregion

            #endregion


            #region Main


            DeliveryCenter center = new DeliveryCenter(20);

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            center.CenterName = centerName;


            // ==========================================
            // Create Driver
            // ==========================================

            Console.Write("Enter Driver ID: ");
            int driverId;

            while (!int.TryParse(Console.ReadLine(), out driverId))
            {
                Console.Write("Invalid input. Enter Driver ID again: ");
            }

            Console.Write("Enter Driver Full Name: ");
            string driverName = Console.ReadLine();

            Console.Write("Enter Driver Phone Number: ");
            string phoneNumber = Console.ReadLine();

            Driver driver = new Driver();

            driver.DriverId = driverId;
            driver.FullName = driverName;
            driver.PhoneNumber = phoneNumber;

            center.Driver = driver;


            // ==========================================
            // Shipment 1 - Standard
            // ==========================================

            #region Shipment 1 - Standard

            Console.WriteLine("\n===== Enter Standard Shipment Data =====");

            Console.Write("Tracking Code: ");
            string trackingCode1 = Console.ReadLine();

            Console.Write("Description: ");
            string description1 = Console.ReadLine();

            decimal weight1;

            Console.Write("Weight: ");

            while (!decimal.TryParse(Console.ReadLine(), out weight1))
            {
                Console.Write("Invalid input. Enter Weight again: ");
            }


            decimal fee1;

            Console.Write("Delivery Fee: ");

            while (!decimal.TryParse(Console.ReadLine(), out fee1))
            {
                Console.Write("Invalid input. Enter Delivery Fee again: ");
            }


            Console.Write("City: ");
            string city1 = Console.ReadLine();

            Console.Write("Street: ");
            string street1 = Console.ReadLine();

            int buildingNumber1;

            Console.Write("Building Number: ");

            while (!int.TryParse(Console.ReadLine(), out buildingNumber1))
            {
                Console.Write("Invalid input. Enter Building Number again: ");
            }


            DeliveryAddress address1 = new DeliveryAddress(city1, street1, buildingNumber1);


            StandardShipment shipment1 =
                new StandardShipment(
                    trackingCode1,
                    description1,
                    weight1,
                    fee1,
                    address1);


            if (center.AddShipment(shipment1))
            {
                Console.WriteLine("Shipment added successfully.");
            }

            #endregion


            // ==========================================
            // Shipment 2 - Express
            // ==========================================

            #region Shipment 2 - Express

            Console.WriteLine("\n===== Enter Express Shipment Data =====");

            Console.Write("Tracking Code: ");
            string trackingCode2 = Console.ReadLine();

            Console.Write("Description: ");
            string description2 = Console.ReadLine();

            decimal weight2;

            Console.Write("Weight: ");

            while (!decimal.TryParse(Console.ReadLine(), out weight2))
            {
                Console.Write("Invalid input. Enter Weight again: ");
            }


            decimal fee2;

            Console.Write("Delivery Fee: ");

            while (!decimal.TryParse(Console.ReadLine(), out fee2))
            {
                Console.Write("Invalid input. Enter Delivery Fee again: ");
            }


            Console.Write("Extra Fee: ");

            decimal extraFee;

            while (!decimal.TryParse(Console.ReadLine(), out extraFee))
            {
                Console.Write("Invalid input. Enter Extra Fee again: ");
            }


            Console.Write("City: ");
            string city2 = Console.ReadLine();

            Console.Write("Street: ");
            string street2 = Console.ReadLine();

            int buildingNumber2;

            Console.Write("Building Number: ");

            while (!int.TryParse(Console.ReadLine(), out buildingNumber2))
            {
                Console.Write("Invalid input. Enter Building Number again: ");
            }


            DeliveryAddress address2 =
                new DeliveryAddress(city2, street2, buildingNumber2);


            ExpressShipment shipment2 =
                new ExpressShipment(
                    trackingCode2,
                    description2,
                    weight2,
                    fee2,
                    address2,
                    extraFee);


            if (center.AddShipment(shipment2))
            {
                Console.WriteLine("Shipment added successfully.");
            }

            #endregion


            // ==========================================
            // Shipment 3 - International
            // ==========================================

            #region Shipment 3 - International

            Console.WriteLine("\n===== Enter International Shipment Data =====");

            Console.Write("Tracking Code: ");
            string trackingCode3 = Console.ReadLine();

            Console.Write("Description: ");
            string description3 = Console.ReadLine();

            decimal weight3;

            Console.Write("Weight: ");

            while (!decimal.TryParse(Console.ReadLine(), out weight3))
            {
                Console.Write("Invalid input. Enter Weight again: ");
            }


            decimal fee3;

            Console.Write("Delivery Fee: ");

            while (!decimal.TryParse(Console.ReadLine(), out fee3))
            {
                Console.Write("Invalid input. Enter Delivery Fee again: ");
            }


            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            Console.Write("Customs Fee: ");

            decimal customsFee;

            while (!decimal.TryParse(Console.ReadLine(), out customsFee))
            {
                Console.Write("Invalid input. Enter Customs Fee again: ");
            }


            Console.Write("City: ");
            string city3 = Console.ReadLine();

            Console.Write("Street: ");
            string street3 = Console.ReadLine();

            int buildingNumber3;

            Console.Write("Building Number: ");

            while (!int.TryParse(Console.ReadLine(), out buildingNumber3))
            {
                Console.Write("Invalid input. Enter Building Number again: ");
            }


            DeliveryAddress address3 =
                new DeliveryAddress(city3, street3, buildingNumber3);


            InternationalShipment shipment3 =
                new InternationalShipment(
                    trackingCode3,
                    description3,
                    weight3,
                    fee3,
                    address3,
                    country,
                    customsFee);


            if (center.AddShipment(shipment3))
            {
                Console.WriteLine("Shipment added successfully.");
            }

            #endregion


            // ==========================================
            // Print All Shipments
            // ==========================================

            #region Print All Shipments

            Console.WriteLine("\n===== All Shipments =====");

            center.PrintAllShipments();

            #endregion


            // ==========================================
            // Delivery Helper - NEW
            // ==========================================

            #region Delivery Helper

            Console.WriteLine("\n===== Printing Using DeliveryHelper =====");

            DeliveryHelper.PrintShipmentDetails(shipment1);

            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(shipment2);

            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(shipment3);

            #endregion


            // ==========================================
            // Search Shipment
            // ==========================================

            #region Search Shipment

            Console.Write("\nEnter Tracking Code to Search: ");

            string searchCode = Console.ReadLine();

            Shipment? result = center[searchCode];

            if (result != null)
            {
                Console.WriteLine("\nShipment Found:");

                result.PrintShipment();
            }
            else
            {
                Console.WriteLine("\nShipment not found.");
            }

            #endregion


            // ==========================================
            // Remove Shipment
            // ==========================================

            #region Remove Shipment

            Console.Write("\nEnter Tracking Code to Remove: ");

            string codeToRemove = Console.ReadLine();

            if (center.RemoveShipment(codeToRemove))
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            #endregion


            // ==========================================
            // Print After Remove
            // ==========================================

            #region Print After Remove

            Console.WriteLine("\n===== Shipments After Remove =====");

            center.PrintAllShipments();

            #endregion


            // ==========================================
            // Update Weight - NEW
            // ==========================================

            #region Update Weight

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\n===== Updating Weight =====");

            Console.WriteLine($"Original Weight : {shipment1.Weight} KG");

            shipment1.UpdateWeight(5);

            Console.WriteLine($"Updated Weight : {shipment1.Weight} KG");

            shipment1.UpdateWeight(5, 0.5m);

            Console.WriteLine(
                $"Updated Weight After Packing : {shipment1.Weight} KG");

            #endregion


            // ==========================================
            // Shipment[] - NEW
            // ==========================================

            #region Shipment Array

            Console.WriteLine("\n===== Printing Using Shipment[] =====");

            Shipment[] shipmentArray =
            {
                shipment1,
                shipment2,
                shipment3
            };

            foreach (Shipment shipment in shipmentArray)
            {
                shipment.PrintShipment();

                Console.WriteLine();
            }

            #endregion


            // ==========================================
            // Struct Copy Test
            // ==========================================

            #region Struct Copy Test

            Console.WriteLine("\n===== Struct Copy Test =====");

            DeliveryAddress originalAddress =
                new DeliveryAddress("Cairo", "Tahrir Street", 15);

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.City = "Cairo";
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine("Original Address:");

            Console.WriteLine(originalAddress.GetFullAddress());

            Console.WriteLine("Copied Address:");

            Console.WriteLine(copiedAddress.GetFullAddress());

            #endregion


            // ==========================================
            // Sealed Class - NEW
            // ==========================================

            #region Sealed Class

            Console.WriteLine("\n===== Sealed Class Test =====");

            CompletedShipment completedShipment =
                new CompletedShipment("SH004");

            Console.WriteLine(
                "CompletedShipment is a sealed class.");

            #endregion


            // ==========================================
            // Sealed Method - NEW
            // ==========================================

            #region Sealed Method

            Console.WriteLine("\n===== Sealed Method Test =====");

            PriorityInternationalShipment priorityShipment = new PriorityInternationalShipment("SH005", "Computer", 5, 100, new DeliveryAddress("Cairo", "Nasr City", 30), "France", 50, 1, 40);

            priorityShipment.GenerateCustomsReport();

            #endregion


            // ==========================================
            // Tracking Status - NEW
            // ==========================================

            #region Tracking Status

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            Console.WriteLine(shipment1.GetTrackingStatus());
            Console.WriteLine();

            Console.WriteLine(shipment2.GetTrackingStatus());
            Console.WriteLine();

            Console.WriteLine(shipment3.GetTrackingStatus());

            #endregion


            // ==========================================
            // Insurance - NEW
            // ==========================================

            #region Insurance

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");

            Console.WriteLine(
                $"Standard Shipment Insurance : {shipment1.CalculateInsurance():F2} EGP");

            Console.WriteLine(
                $"Express Shipment Insurance : {shipment2.CalculateInsurance():F2} EGP");

            Console.WriteLine(
                $"International Shipment Insurance : {shipment3.CalculateInsurance():F2} EGP");

            #endregion


            // ==========================================
            // ITrackable[] - NEW
            // ==========================================

            #region ITrackable Array

            Console.WriteLine("\n==========================================");
            Console.WriteLine("ITrackable[]");
            Console.WriteLine("==========================================");

            ITrackable[] trackableShipments =
            {
                shipment1,
                shipment2,
                shipment3
            };

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            #endregion


            // ==========================================
            // IInsurable[] - NEW
            // ==========================================

            #region IInsurable Array

            Console.WriteLine("\n==========================================");
            Console.WriteLine("IInsurable[]");
            Console.WriteLine("==========================================");

            IInsurable[] insurableShipments =
            {
                shipment1,
                shipment2,
                shipment3
            };

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine(
                    $"Insurance Cost: {shipment.CalculateInsurance():F2} EGP");
            }

            #endregion


            // ==========================================
            // Final Message - NEW
            // ==========================================

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            #endregion
        }
    }
}

