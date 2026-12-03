using System;

/*
 ================= Part 01 : Theoretical Questions =================

 Question 1
 a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
    DeliveryAddress is a struct, so it is a value type. When we copy it into another
    variable, a completely new copy of the data is created. Changing the copy does not
    affect the original variable, because each variable has its own data.

 b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
    Customer is a class, so it is a reference type. Copying the variable only copies the
    reference, so both variables point to the same object in the heap. If one variable
    modifies the object, the change appears in the other variable too.


 Question 2
 a) Problems with the Shipment struct from an encapsulation perspective:
    1. All the fields are public, so any code outside the struct can change them directly.
    2. There is no validation, so we can set Weight or DeliveryFee to a negative value,
       or set Description to null or empty.
    3. There is no control over reading and writing, for example we cannot make a field
       read-only from outside.
    4. There is no place to calculate values from other fields (like an estimated cost).
    5. If we want to change how the data is stored later, all the code that uses the
       fields will break.

 b) How private fields and public properties improve this design:
    - Making the fields private hides the data, so it can only be changed through the
      struct's own code.
    - Public properties let us add validation in the setter and reject invalid values.
    - We can control access, for example a getter only, or a public getter with a private setter.
    - We can create calculated properties without storing extra data.
    - We can change the internal implementation without affecting the code that uses the struct.
*/

namespace SmartDelivery
{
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
            return BuildingNumber + " " + Street + ", " + City;
        }
    }

    public struct Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost
        {
            get { return _deliveryFee + (decimal)_weight * 5; }
        }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
            : this()
        {
            // default values first, so invalid input keeps them
            _trackingCode = "UNKNOWN";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = destination;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + " KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }

    public struct DeliveryCenter
    {
        private Shipment[] _shipments;

        // struct can't have field initializer so the array is created here
        private Shipment[] Shipments
        {
            get
            {
                if (_shipments == null)
                    _shipments = new Shipment[10];
                return _shipments;
            }
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= Shipments.Length)
                    return default;
                return Shipments[index];
            }
            set
            {
                if (index < 0 || index >= Shipments.Length)
                    return;
                Shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < Shipments.Length; i++)
                {
                    if (Shipments[i].TrackingCode == trackingCode)
                        return Shipments[i];
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < Shipments.Length; i++)
            {
                if (Shipments[i].TrackingCode == null)
                {
                    Shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("Enter Shipment " + i + " Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double.TryParse(Console.ReadLine(), out double weight);

                Console.Write("Delivery Fee: ");
                decimal.TryParse(Console.ReadLine(), out decimal fee);

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int.TryParse(Console.ReadLine(), out int building);

                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code, description, weight, fee, address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full.\n");
            }

            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment found = center[searchCode];
            if (found.TrackingCode != null)
                Console.WriteLine("Shipment found: " + found.TrackingCode + " - " + found.Description);
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("\n--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            Console.WriteLine("Original Address: " + original.GetFullAddress());
            Console.WriteLine("Copied Address: " + copy.GetFullAddress());

            Console.ReadLine();
        }
    }
}
