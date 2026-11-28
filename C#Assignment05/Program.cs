namespace C_Assignment05
{
    internal class Program
    {
        #region Assignment05
        static void Main(string[] args)
        {

            #region part 1 Theoretical
            #region Question 1
            /*
             onsider the following code:
            public struct DeliveryAddress 
            { 
            public string City;
            public string Street;
            }
            public class Customer
            {
            public string Name; 
            }
            a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified? 
            b) What happens when a Customer variable is copied into another variable and one variable modifies the object? 
            */
            Console.WriteLine("Question 1 p1 solution: \n\n=>  Copy of all its values is created because struct is a Value Type.\nModifying the copied variable does not affect the original variable.");
            Console.WriteLine("Question 1 p2 solution: \n\n=>  Only the reference is copied, not the actual object, because class is a Reference Type.\nModifying the copied variable the original variable.");
            #endregion
            Console.WriteLine("==============================================\n");
            #region Question 2
            /*
             Consider the following class:
            public class Shipment 
            {
            public string Description;
            public double Weight;
            public decimal DeliveryFee;
            }
            a) Identify at least three problems with this design from an encapsulation perspective.
            b) How can private fields and public properties improve this design? 
             */
            Console.WriteLine("Question 2 p1 solution: \n\n1.Public fields expose internal data and violate encapsulation.\n2. There is no validation to prevent invalid values.\n3. There is no controlled access to data modification..");
            Console.WriteLine("Question 2 p2 solution: \n\n2.Private fields hide the internal data, while public properties provide controlled access with validation. \nThis improves security, prevents invalid values, and maintains data integrity.\n\n=>Important: This is the main purpose of Encapsulation in C#.");

            #endregion
            Console.WriteLine("==============================================\n");
            #endregion
            #region Part 2 Practical

            #region Copy the original address and modify the copy
            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Nasr Street", 15);
            DeliveryAddress address2 = address1;
            address2.City = "Alexandria";
            address2.Street = "Corniche Street";
            address2.BuildingNumber = 25;
            #endregion
            #region Print both addresses
            Console.WriteLine("Original Address:");
            Console.WriteLine(address1.GetFullAddress());
            Console.WriteLine("\nCopied Address:");
            Console.WriteLine(address2.GetFullAddress());
            #endregion

            // A) Create DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // B) Enter data for three shipments
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                Console.Write("TrackingCode: ");
                string trackingCode = ReadRequiredText();

                Console.Write("Description: ");
                string description = ReadRequiredText();

                Console.Write("Weight: ");
                double weight = ReadPositiveDouble();

                Console.Write("DeliveryFee: ");
                decimal deliveryFee = ReadPositiveDecimal();

                Console.Write("City: ");
                string city = ReadRequiredText();

                Console.Write("Street: ");
                string street = ReadRequiredText();

                Console.Write("Building Number: ");
                int buildingNumber = ReadBuildingNumber();

                // Create DeliveryAddress
                DeliveryAddress destination =
                    new DeliveryAddress(city, street, buildingNumber);

                // C) Create Shipment
                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    destination
                );

                // Add Shipment to DeliveryCenter
                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to add shipment.");
                }
            }

            // D) Print all shipments using Integer Indexer
            Console.WriteLine("\n========== All Shipments ==========");

            for (int i = 0; i < 3; i++)
            {
                Shipment shipment = center[i];

                if (shipment != null)
                {
                    shipment.PrintShipment();
                }
            }

            // E) Ask user for TrackingCode
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = ReadRequiredText();

            // F) Search using String Indexer
            Shipment foundShipment = center[searchCode];

            // G) Print search result
            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment found:");
                Console.WriteLine(
                    $"{foundShipment.TrackingCode} - {foundShipment.Description}"
                );
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // H) Demonstrate Struct Copy Behavior
            Console.WriteLine("\n========== Struct Copy Test ==========");

            DeliveryAddress originalAddress =
                new DeliveryAddress("Cairo", "Tahrir Street", 15);

            // Copy original address
            DeliveryAddress copiedAddress = originalAddress;

            // Modify copied address
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            // Print both addresses
            Console.WriteLine("Original Address: " +
                originalAddress.GetFullAddress());

            Console.WriteLine("Copied Address: " +
                copiedAddress.GetFullAddress());
        }

        // Read non-empty string
        static string ReadRequiredText()
        {
            string value;

            do
            {
                value = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(value))
                    Console.Write("Invalid input. Try again: ");

            } while (string.IsNullOrWhiteSpace(value));

            return value;
        }

        // Read positive double
        static double ReadPositiveDouble()
        {
            double value;

            while (!double.TryParse(Console.ReadLine(), out value)
                   || value <= 0)
            {
                Console.Write("Enter a number greater than 0: ");
            }

            return value;
        }

        // Read positive decimal
        static decimal ReadPositiveDecimal()
        {
            decimal value;

            while (!decimal.TryParse(Console.ReadLine(), out value)
                   || value <= 0)
            {
                Console.Write("Enter a fee greater than 0: ");
            }

            return value;
        }

        // Read building number
        static int ReadBuildingNumber()
        {
            int value;

            while (!int.TryParse(Console.ReadLine(), out value)
                   || value < 0)
            {
                Console.Write("Enter a valid building number: ");
            }

            return value;
            #endregion
            
        }
        #region Struct and Classes Definitions
        #region struct DeliveryAddress

        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            // Constructor
            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            // Get Full Address
            public string GetFullAddress()
            {
                return $"{BuildingNumber} {Street}, {City}";
            }
        }
        #endregion
        #region Class Shipment
        public class Shipment
        {
            // Private Fields
            private string trackingCode = string.Empty;
            private string description = string.Empty;
            private double weight;
            private decimal deliveryFee;
            private DeliveryAddress destination;

            // TrackingCode: Read Only from outside
            public string TrackingCode
            {
                get { return trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        trackingCode = value;
                }
            }

            // Description: Read / Write with validation
            public string Description
            {
                get { return description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }
            }

            // Weight: Read / Write with validation
            public double Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            // DeliveryFee: Public Getter / Private Setter
            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                private set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            // Destination: Read / Write
            public DeliveryAddress Destination
            {
                get { return destination; }
                set { destination = value; }
            }

            // Calculated Property
            public decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + ((decimal)Weight * 5);
                }
            }
        #endregion
        #endregion
            #region ReliveryCenter Class

            #endregion
            #region Constructors and Methods
            #region First Constructor
            public Shipment(string trackingCode)
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    throw new ArgumentException("Invalid Tracking Code");

                TrackingCode = trackingCode;
                Description = "Unknown";
                Weight = 1;
                DeliveryFee = 50;

                Destination = new DeliveryAddress(
                    "Unknown", "Unknown", 0
                );
            }
            #endregion
            #region Second Constructor
            public Shipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    throw new ArgumentException("Invalid Tracking Code");

                if (string.IsNullOrWhiteSpace(description))
                    throw new ArgumentException("Invalid Description");

                if (weight <= 0)
                    throw new ArgumentException("Weight must be greater than 0");

                if (deliveryFee <= 0)
                    throw new ArgumentException("Delivery Fee must be greater than 0");

                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }
            #endregion
            #region Update Delivery Fee method

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                {
                    DeliveryFee = newFee;
                }
            }
            #endregion
            #region Print Shipment method
            public void PrintShipment()
            {
                Console.WriteLine("==================================");
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight} KG");
                Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
                Console.WriteLine("==================================");
            }
        }
            #endregion
            #endregion


        public class DeliveryCenter
        {
            // Private Array: Maximum 10 Shipments
            private Shipment[] shipments = new Shipment[10];

            // Integer Indexer
            public Shipment this[int index]
            {
                get
                {
                    if (index >= 0 && index < shipments.Length)
                        return shipments[index];

                    return null;
                }

                set
                {
                    if (index >= 0 && index < shipments.Length)
                        shipments[index] = value;
                }
            }
            #region string indexer
            // String Indexer
            public Shipment? this[string trackingCode]
            {
                get
                {
                    foreach (Shipment shipment in shipments)
                    {
                        if (shipment != null &&
                            shipment.TrackingCode == trackingCode)
                        {
                            return shipment;
                        }
                    }

                    return null;
                }
            }
            #endregion
            #region AddShipment method

            public bool AddShipment(Shipment shipment)
            {
                if (shipment == null)
                    return false;

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] == null)
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }

                return false;
            }
            #endregion
        }




    }
    #endregion
}
