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

        static void Main(string[] args)
        {
            // a) Struct (Value Type)
            DeliveryAddress address1 = new DeliveryAddress();
            address1.City = "Cairo";
            address1.Street = "Tahrir Street";

            DeliveryAddress address2 = address1; // copy of the data
            address2.Street = "Makram Ebeid Street";

            Console.WriteLine(address1.Street); // Tahrir Street      (original did not change)
            Console.WriteLine(address2.Street); // Makram Ebeid Street

            // b) Class (Reference Type)
            Customer customer1 = new Customer();
            customer1.Name = "Omar";

            Customer customer2 = customer1; // copy of the reference
            customer2.Name = "Ahmed";

            Console.WriteLine(customer1.Name); // Ahmed (same object)
            Console.WriteLine(customer2.Name); // Ahmed
        }

        //---------------------//
    }
}
