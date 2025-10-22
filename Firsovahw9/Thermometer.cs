using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Firsovahw9
{
    internal class Thermometer
    {
        public event Action<int> TemperatureTooHigh;

        public void Measure(int value)
        {
            Console.WriteLine($"Измерение: {value}°C");

            if (value > 100)
            {

                TemperatureTooHigh?.Invoke(value);
            }
        }
    }
}
