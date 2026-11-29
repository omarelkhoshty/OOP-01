namespace OOP_Session01
{
    internal class Program
    {
        //==================== Part 01 : Theoretical Questions ====================//

        ////Q01:Consider the following code:
        ////public struct DeliveryAddress { public string City; public string Street; }
        ////public class Customer { public string Name; }

        ////a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

        ////Answer:
        ////DeliveryAddress is a struct, so it is a Value Type.
        ////When we copy it into another variable, a completely new copy of the data is created (each variable has its own City and Street).
        ////So modifying the copy does NOT affect the original variable, the original keeps its old values.

        ////b) What happens when a Customer variable is copied into another variable and one variable modifies the object?

        ////Answer:
        ////Customer is a class, so it is a Reference Type.
        ////When we copy it into another variable, only the reference (address) is copied, not the object itself.
        ////Both variables point to the SAME object in the Heap.
        ////So if one variable modifies the object (ex: Name), the change appears through the other variable too.

        //public struct DeliveryAddress
        //{
        //    public string City;
        //    public string Street;
        //}

        //public class Customer
        //{
        //    public string Name;
        //}

        //static void Main(string[] args)
        //{
        //    // a) Struct (Value Type)
        //    DeliveryAddress address1 = new DeliveryAddress();
        //    address1.City = "Cairo";
        //    address1.Street = "Tahrir Street";

        //    DeliveryAddress address2 = address1; // copy of the data
        //    address2.Street = "Makram Ebeid Street";

        //    Console.WriteLine(address1.Street); // Tahrir Street      (original did not change)
        //    Console.WriteLine(address2.Street); // Makram Ebeid Street

        //    // b) Class (Reference Type)
        //    Customer customer1 = new Customer();
        //    customer1.Name = "Omar";

        //    Customer customer2 = customer1; // copy of the reference
        //    customer2.Name = "Ahmed";

        //    Console.WriteLine(customer1.Name); // Ahmed (same object)
        //    Console.WriteLine(customer2.Name); // Ahmed
        //}

        //---------------------//

        ////Q02:Consider the following class: public class Shipment { public string Description; public double Weight; public decimal DeliveryFee; }

        ////a) Identify at least three problems with this design from an encapsulation perspective.

        ////Answer:
        ////1- No data hiding: all fields are public, so any code outside the class can read and change them directly.
        ////2- No validation for Description: it can be set to null or an empty string.
        ////3- No validation for Weight: it can be set to 0 or a negative value, which is not logical for a shipment.
        ////4- No validation for DeliveryFee: it can also be set to 0 or a negative value.
        ////5- No access control: we can't make a field read-only, or allow changing it only from inside the class (ex: DeliveryFee).
        ////6- Hard to change later: if the internal implementation changes, all code that uses the fields directly must change too.

        ////b) How can private fields and public properties improve this design?

        ////Answer:
        ////1- Private fields hide the data, so it can't be read or changed directly from outside the class.
        ////2- Public properties act as a controlled gate to the private fields:
        ////   - The set accessor can validate the value before storing it (ex: Weight must be greater than 0),
        ////     and reject invalid values, keeping the previous valid value.
        ////   - We can control the access level (ex: public get + private set, or get only for read-only data).
        ////3- Properties can be calculated when requested (ex: EstimatedCost) without storing extra fields.
        ////4- The internal implementation can change later without breaking the code that uses the class,
        ////   because that code uses the properties, not the fields.

        //public class Shipment 
        //{
        //    private string description = "Unknown";
        //    private double weight = 1;
        //    private decimal deliveryFee = 50;

        //    public string Description
        //    {
        //        get { return description; }
        //        set
        //        {
        //            if (!string.IsNullOrWhiteSpace(value))
        //                description = value;
        //        }
        //    }

        //    public double Weight
        //    {
        //        get { return weight; }
        //        set
        //        {
        //            if (value > 0)
        //                weight = value;
        //        }
        //    }

        //    public decimal DeliveryFee
        //    {
        //        get { return deliveryFee; }
        //        private set // can only be changed from inside the class
        //        {
        //            if (value > 0)
        //                deliveryFee = value;
        //        }
        //    }

        //    public Shipment(string description, double weight, decimal deliveryFee)
        //    {
        //        Description = description;
        //        Weight = weight;
        //        DeliveryFee = deliveryFee;
        //    }

        //    public void UpdateDeliveryFee(decimal newFee)
        //    {
        //        DeliveryFee = newFee; 
        //    }
        //}

        //static void Main(string[] args)
        //{
        //    Shipment shipment = new Shipment("Laptop", 3, 100);
        //    Console.WriteLine($"Before: {shipment.Description} - {shipment.Weight} KG - {shipment.DeliveryFee} EGP");

        //    // Try to assign invalid values
        //    shipment.Description = "";      // rejected (empty)
        //    shipment.Weight = -5;           // rejected (not > 0)
        //    shipment.UpdateDeliveryFee(0);  // rejected (not > 0)
        //    //shipment.DeliveryFee = 200;   // Compile error: the setter is private

        //    Console.WriteLine($"After invalid values: {shipment.Description} - {shipment.Weight} KG - {shipment.DeliveryFee} EGP");

        //    // Assign valid values
        //    shipment.Description = "Phone";
        //    shipment.Weight = 0.5;
        //    shipment.UpdateDeliveryFee(40);

        //    Console.WriteLine($"After valid values: {shipment.Description} - {shipment.Weight} KG - {shipment.DeliveryFee} EGP");
        //}

        //---------------------//

        //==================== Part 02 : Practical - Smart Delivery Management System ====================//

        ////Q06: In Main, build a Console Application that does the following:
        ////a) Create a DeliveryCenter object.
        ////b) Ask the user to enter data for three shipments.
        ////c) Create each Shipment and add it to the DeliveryCenter.
        ////d) Print the three shipments using the integer indexer.
        ////e) Ask the user to enter a tracking code.
        ////f) Search for the shipment using the string indexer.
        ////g) Print the shipment when found, or print "Shipment not found."
        ////h) Demonstrate the DeliveryAddress struct copy behavior.
        ////(Q01 -> Q05 are written below the Program class)

        static void Main(string[] args)
        {
            // a) Create a DeliveryCenter object
            DeliveryCenter center = new DeliveryCenter();

            // b) + c) Read three shipments from the user and add them to the center
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                string trackingCode = ReadText("Tracking Code: ");
                string description = ReadText("Description: ");
                double weight = ReadDouble("Weight: ");
                decimal deliveryFee = ReadDecimal("Delivery Fee: ");
                string city = ReadText("City: ");
                string street = ReadText("Street: ");
                int buildingNumber = ReadInt("Building Number: ");

                DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, destination);

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full, shipment was not added.\n");
            }

            // d) Print the three shipments using the integer indexer
            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                Shipment? shipment = center[i];
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine();
                }
            }

            bool searchAgain;

            do
            {
                // e) Ask the user to enter a tracking code
                string searchCode = ReadText("Enter a tracking code to search: ");

                // f) Search using the string indexer
                Shipment? found = center[searchCode];

                // g) Print the shipment when found, or "Shipment not found."
                if (found != null)
                {
                    Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
                    found.PrintShipment();

                    // h) Demonstrate the struct copy behavior using the shipment the user searched for
                    StructCopyTest(found);
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                // Ask if the user wants to search for another shipment (N closes the program)
                searchAgain = AskYesNo("\nDo you want to search for another shipment? (Y/N): ");
                Console.WriteLine();

            } while (searchAgain);
        }

        // h) Demonstrate the DeliveryAddress struct copy behavior
        static void StructCopyTest(Shipment testShipment)
        {
            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress originalAddress = testShipment.Destination;
            DeliveryAddress copiedAddress = originalAddress; // a full copy of the data (Value Type)

            Console.WriteLine($"Using shipment: {testShipment.TrackingCode}");
            Console.WriteLine($"Address before copy: {originalAddress.GetFullAddress()}");

            // The user enters the new values, and we change ONLY the copy
            Console.WriteLine("\nEnter new data for the COPIED address:");
            copiedAddress.City = ReadText("City: ");
            copiedAddress.Street = ReadText("Street: ");
            copiedAddress.BuildingNumber = ReadInt("Building Number: ");

            Console.WriteLine();
            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}"); // did not change
            Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");    // changed
            Console.WriteLine($"Shipment Destination: {testShipment.Destination.GetFullAddress()}"); // still the original
        }

        //---------------------//
        // Helper methods to read valid input from the user

        static string ReadText(string message)
        {
            string? input;
            do
            {
                Console.Write(message);
                input = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(input));

            return input.Trim();
        }

        // Returns true for y/Y, false for n/N, and asks again for anything else
        static bool AskYesNo(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? answer = Console.ReadLine()?.Trim();

                if (answer == "y" || answer == "Y")
                    return true;
                if (answer == "n" || answer == "N")
                    return false;

                Console.WriteLine("Invalid choice, please enter Y or N.");
            }
        }

        static double ReadDouble(string message)
        {
            double value;
            Console.Write(message);
            while (!double.TryParse(Console.ReadLine(), out value) || value <= 0)
                Console.Write("Invalid value, enter a number greater than 0: ");

            return value;
        }

        static decimal ReadDecimal(string message)
        {
            decimal value;
            Console.Write(message);
            while (!decimal.TryParse(Console.ReadLine(), out value) || value <= 0)
                Console.Write("Invalid value, enter a number greater than 0: ");

            return value;
        }

        static int ReadInt(string message)
        {
            int value;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out value) || value <= 0)
                Console.Write("Invalid value, enter a whole number greater than 0: ");

            return value;
        }
    }

    //---------------------//

    ////Q01: Create a DeliveryAddress struct with:
    ////City (string), Street (string), BuildingNumber (int),
    ////A constructor that initializes all fields, and
    ////A GetFullAddress() method that returns the complete address as one string.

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
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    //---------------------//

    ////Q02: Create a Shipment class with TrackingCode, Description, Weight, DeliveryFee and Destination (DeliveryAddress).
    ////Apply encapsulation using private fields and public properties:
    ////- TrackingCode / Description cannot be null, empty, or whitespace.
    ////- Weight / DeliveryFee must be greater than 0.
    ////- If an invalid value is assigned, keep the previous valid value.
    ////Properties: TrackingCode (read-only from outside), Description (read/write + validation),
    ////Weight (read/write + validation), DeliveryFee (public get, private set), Destination (read/write),
    ////EstimatedCost (calculated: DeliveryFee + (Weight * 5), not stored in a field).

    ////Q03: Add constructor overloading to Shipment:
    ////- First constructor receives only trackingCode and uses defaults:
    ////  Description = "Unknown", Weight = 1, DeliveryFee = 50, and a default destination.
    ////- Second constructor receives trackingCode, description, weight, deliveryFee, and destination.
    ////- Each constructor must initialize the object with valid data.

    ////Q04: Add the following methods to Shipment:
    ////- UpdateDeliveryFee(decimal newFee): updates the fee only when newFee > 0.
    ////- PrintShipment(): prints all shipment information, including the estimated cost.

    public class Shipment
    {
        // Private fields start with valid default values,
        // so if the constructor receives an invalid value the object still holds valid data.
        private string trackingCode = "N/A";
        private string description = "Unknown";
        private double weight = 1;
        private decimal deliveryFee = 50;
        private DeliveryAddress destination;

        // Q02: Properties

        public string TrackingCode
        {
            get { return trackingCode; }
            private set // read-only from outside the class
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        // Calculated every time it is requested, not stored in a field
        public decimal EstimatedCost
        {
            get { return DeliveryFee + (decimal)(Weight * 5); }
        }

        // Q03: Constructor overloading

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            // Assign through the properties so the validation rules are applied
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Q04: Methods

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    //---------------------//

    ////Q05: Create a DeliveryCenter class:
    ////- Stores up to 10 shipments using a private Shipment array.
    ////- Integer indexer this[int index] to get or set a shipment by position
    ////  (invalid index: getter returns null, setter does nothing).
    ////- String indexer this[string trackingCode] returns the first shipment with the matching tracking code, or null.
    ////- bool AddShipment(Shipment shipment): adds to the first empty position and returns true, or false when full.

    public class DeliveryCenter
    {
        private Shipment?[] shipments = new Shipment?[10];

        public Shipment? this[int index]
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

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    Shipment? current = shipments[i];
                    if (current != null && current.TrackingCode == trackingCode)
                        return current;
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false; // center is full
        }
    }
}
