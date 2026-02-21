using System;

namespace EcoGridSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Polymorphism: base reference, derived objects
                PowerSource solar = new SolarPanel("SOL-01", 500, 80);
                PowerSource wind = new WindTurbine("WND-01", 600, 40);

                solar.GenerateReport(true);
                Console.WriteLine();
                wind.GenerateReport(true);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Input Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nSystem Shutdown.");
            }
        }
    }
}