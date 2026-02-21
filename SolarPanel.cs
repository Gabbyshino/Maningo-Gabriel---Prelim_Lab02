using System;

namespace EcoGridSystem
{
    public class SolarPanel : PowerSource
    {
        private double sunlightIntensity;

        public double SunlightIntensity
        {
            get { return sunlightIntensity; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Sunlight intensity cannot be negative.");
                sunlightIntensity = value;
            }
        }

        public SolarPanel(string id, double baseOutput, double sunlight)
            : base(id, baseOutput)
        {
            SunlightIntensity = sunlight;
        }

        public override double CalculateOutput()
        {
            return BaseOutput * (SunlightIntensity / 100);
        }
    }
}