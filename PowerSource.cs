using System;

namespace EcoGridSystem
{
    // Abstract base class representing a general power source
    public abstract class PowerSource
    {
        private string sourceID;
        private double baseOutput;

        public string SourceID
        {
            get { return sourceID; }
        }

        public double BaseOutput
        {
            get { return baseOutput; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Base output cannot be negative.");
                baseOutput = value;
            }
        }

        protected PowerSource(string id, double baseOutput)
        {
            sourceID = id;
            BaseOutput = baseOutput;
        }

        // Virtual method for polymorphism
        public virtual double CalculateOutput()
        {
            return baseOutput;
        }

        // Method overloading
        public void GenerateReport()
        {
            Console.WriteLine($"Source ID: {SourceID}");
            Console.WriteLine($"Total Output: {CalculateOutput()} kW");
        }

        public void GenerateReport(bool detailed)
        {
            if (detailed)
            {
                Console.WriteLine("---- Detailed Energy Report ----");
                Console.WriteLine($"Source ID: {SourceID}");
                Console.WriteLine($"Base Output: {BaseOutput} kW");
                Console.WriteLine($"Adjusted Output: {CalculateOutput()} kW");
                Console.WriteLine("--------------------------------");
            }
            else
            {
                GenerateReport();
            }
        }
    }
}