namespace OOP_Session01
{
    internal class Program
    {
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

        public struct DeliveryAddress
        {
            public string City;
            public string Street;
        }

        public class Customer
        {
            public string Name;
        }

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

        public class Shipment 
        {
            private string description = "Unknown";
            private double weight = 1;
            private decimal deliveryFee = 50;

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
                private set // can only be changed from inside the class
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            public Shipment(string description, double weight, decimal deliveryFee)
            {
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                DeliveryFee = newFee; 
            }
        }

        static void Main(string[] args)
        {
            Shipment shipment = new Shipment("Laptop", 3, 100);
            Console.WriteLine($"Before: {shipment.Description} - {shipment.Weight} KG - {shipment.DeliveryFee} EGP");

            // Try to assign invalid values
            shipment.Description = "";      // rejected (empty)
            shipment.Weight = -5;           // rejected (not > 0)
            shipment.UpdateDeliveryFee(0);  // rejected (not > 0)
            //shipment.DeliveryFee = 200;   // Compile error: the setter is private

            Console.WriteLine($"After invalid values: {shipment.Description} - {shipment.Weight} KG - {shipment.DeliveryFee} EGP");

            // Assign valid values
            shipment.Description = "Phone";
            shipment.Weight = 0.5;
            shipment.UpdateDeliveryFee(40);

            Console.WriteLine($"After valid values: {shipment.Description} - {shipment.Weight} KG - {shipment.DeliveryFee} EGP");
        }

        //---------------------//
    }
}
