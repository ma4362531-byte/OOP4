//using Microsoft.VisualBasic;
//using System.ComponentModel;
//using System.Diagnostics.Contracts;

//namespace OOP4
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
            #region Q1 Part1

            //A) What is Abstraction in Object - Oriented Programming?

            // Abstraction is an OOP concept that hides internal implementation details

            //b) Why is abstraction considered one of the four pillars of OOP?

            // It reduces system complexity, enhances security, improves code maintainability, and allows developers to focus on high - level interactions rather than implementation details.

            #region Q2 Part1

            //A) What is the difference between an Abstract Class and an Interface?

            //An Abstract Class can contain implemented methods, fields, and constructor logic, representing an "IS-A" relationship.An Interface contains only method declarations(contracts without state), representing a "CAN-DO" capability.

            // B) When would you choose an Interface instead of an Abstract Class ?

            //Choose an Interface when you want to define a specific capability or contract across unrelated classes, or when you need multiple inheritance of behavior.

            //           c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

            //No, a class cannot inherit from multiple abstract classes because C# supports single class inheritance. Yes, a class can implement multiple interfaces.



            #endregion


            #endregion



            #region Part2

//            using System;
//            using System.Collections.Generic;

//namespace DeliverySystem
//    {
//        public struct DeliveryAddress
//        {
//            public string Street { get; set; }
//            public string City { get; set; }
//            public string Country { get; set; }

//            public DeliveryAddress(string street, string city, string country)
//            {
//                Street = street;
//                City = city;
//                Country = country;
//            }

//            public override string ToString() => $"{Street}, {City}, {Country}";
//        }

//        public interface ITrackable
//        {
//            string GetTrackingStatus();
//        }

//        public interface IInsurable
//        {
//            decimal CalculateInsurance();
//        }

//        public abstract class Shipment
//        {
//            public string TrackingCode { get; set; }
//            public string Description { get; set; }
//            public decimal Weight { get; set; }
//            public decimal DeliveryFee { get; set; }
//            public DeliveryAddress Destination { get; set; }

//            protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
//            {
//                TrackingCode = trackingCode;
//                Description = description;
//                Weight = weight;
//                DeliveryFee = deliveryFee;
//                Destination = destination;
//            }

//            public abstract decimal EstimatedCost { get; }
//            public abstract void PrintShipment();
//        }

//        public class StandardShipment : Shipment, ITrackable, IInsurable
//        {
//            public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
//                : base(trackingCode, description, weight, deliveryFee, destination) { }

//            public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

//            public override void PrintShipment()
//            {
//                Console.WriteLine($"Tracking Code : {TrackingCode}");
//                Console.WriteLine($"Description   : {Description}");
//                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
//            }

//            public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";
//            public decimal CalculateInsurance() => EstimatedCost * 0.05m;
//        }

//        public class ExpressShipment : Shipment, ITrackable, IInsurable
//        {
//            public decimal ExtraFee { get; set; } = 30;

//            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
//                : base(trackingCode, description, weight, deliveryFee, destination) { }

//            public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

//            public override void PrintShipment()
//            {
//                Console.WriteLine($"Tracking Code : {TrackingCode}");
//                Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
//                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
//            }

//            public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";
//            public decimal CalculateInsurance() => EstimatedCost * 0.08m;
//        }

//        public class InternationalShipment : Shipment, ITrackable, IInsurable
//        {
//            public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
//                : base(trackingCode, description, weight, deliveryFee, destination) { }

//            public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + 100;

//            public override void PrintShipment()
//            {
//                Console.WriteLine($"Tracking Code       : {TrackingCode}");
//                Console.WriteLine($"Destination Country : {Destination.Country}");
//                Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
//            }

//            public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";
//            public decimal CalculateInsurance() => EstimatedCost * 0.12m;
//        }

//        public class DeliveryCenter
//        {
//            private List<Shipment> shipments = new List<Shipment>();

//            public void AddShipment(Shipment shipment) => shipments.Add(shipment);

//            public void PrintAllDetails()
//            {
//                Console.WriteLine("----------------------------------------");
//                Console.WriteLine("Delivery Center");
//                Console.WriteLine("----------------------------------------\n");

//                foreach (var shipment in shipments)
//                {
//                    if (shipment is StandardShipment) Console.WriteLine("Standard Shipment\n");
//                    else if (shipment is ExpressShipment) Console.WriteLine("Express Shipment\n");
//                    else if (shipment is InternationalShipment) Console.WriteLine("International Shipment\n");

//                    shipment.PrintShipment();
//                    Console.WriteLine("\n----------------------------------------\n");
//                }
//            }

//            public void PrintTrackingStatuses()
//            {
//                Console.WriteLine("Tracking Status\n");
//                foreach (var shipment in shipments)
//                {
//                    if (shipment is ITrackable trackable)
//                    {
//                        Console.WriteLine(trackable.GetTrackingStatus());
//                    }
//                }
//                Console.WriteLine("\n----------------------------------------\n");
//            }

//            public void PrintInsuranceCosts()
//            {
//                Console.WriteLine("Insurance\n");
//                foreach (var shipment in shipments)
//                {
//                    if (shipment is StandardShipment standard)
//                        Console.WriteLine($"Standard Shipment Insurance : {standard.CalculateInsurance():F2} EGP");
//                    else if (shipment is ExpressShipment express)
//                        Console.WriteLine($"Express Shipment Insurance  : {express.CalculateInsurance():F2} EGP");
//                    else if (shipment is InternationalShipment inter)
//                        Console.WriteLine($"International Shipment Insurance : {inter.CalculateInsurance():F2} EGP");
//                }
//                Console.WriteLine("\n----------------------------------------\n");
//            }
//        }

//        class Program
//        {
//            static void Main(string[] args)
//            {
//                var addr = new DeliveryAddress("Street 1", "Cairo", "Germany");

//                var standard = new StandardShipment("SH001", "Laptop", 2, 15, addr);
//                var express = new ExpressShipment("SH002", "Documents", 2, 40, addr);
//                var international = new InternationalShipment("SH003", "Mobile", 2, 140, addr);

//                var center = new DeliveryCenter();
//                center.AddShipment(standard);
//                center.AddShipment(express);
//                center.AddShipment(international);

//                center.PrintAllDetails();
//                center.PrintTrackingStatuses();
//                center.PrintInsuranceCosts();

//                ITrackable[] trackables = new ITrackable[] { standard, express, international };
//                IInsurable[] insurables = new IInsurable[] { standard, express, international };

//                Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
//            }
//        }
//    }



            #endregion





//}
//    }
//}
