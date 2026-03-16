using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            // Static binding, occurs at compile time. It is when the method to be called is determined based on the reference type of the object.
            // Dynamic binding, occurs at runtime. It is when the method to be called is determined based on the actual type of the object.
            // Static binding happens when a method is not marked as virtual or when it is called on a reference of a base class type.
            // Dynamic binding happens when a method is marked as virtual and is called on a reference of a derived class type.
            #endregion
            #region Q2
            // Method overloading is when multiple methods have the same name but different parameters. It is a compile-time polymorphism.
            // Method overriding is when a derived class provides a specific implementation of a method that is already defined in its base class. It is a runtime polymorphism.
            #endregion
            #region Q3
            // The keywords used for method overriding are "virtual", "override"
            // virtual is used in the base class to indicate
            // override is used in the derived class to indicate
            #endregion
            #region Practical Question
            var cinema = new Cinema();
            cinema.Open();

            var standard = new StandardTicket("Inception", 100m, "A-5");
            var vip = new VIPTicket("Avengers", 200m, loungeAccess: true, serviceFee: 50m);
            var imax = new IMAXTicket("Dune", 180m, is3D: false);

            Console.WriteLine("========== SetPrice Test ==========");
            standard.SetPrice(150m);           
            standard.SetPrice(100m, 1.5m);     

            cinema.AddTicket(standard);
            cinema.AddTicket(vip);
            cinema.AddTicket(imax);
            cinema.PrintAllTickets();

            Cinema.ProcessTicket(vip);

            
            cinema.Close();




            #endregion



        }
    }
}
