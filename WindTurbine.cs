using System;

namespace EcoGridSystem
{
    public class WindTurbine : PowerSource
    {
        private double windSpeed;

        public double WindSpeed
        {
            get { return windSpeed; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Wind speed cannot be negative.");
                windSpeed = value;
            }
        }

        public WindTurbine(string id, double baseOutput, double wind)
            : base(id, baseOutput)
        {
            WindSpeed = wind;
        }

        public override double CalculateOutput()
        {
            return BaseOutput * (WindSpeed / 50);
        }
    }
}