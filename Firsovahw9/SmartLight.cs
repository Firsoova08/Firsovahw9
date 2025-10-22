using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Firsovahw9
{
    internal class SmartLight
    {
        public bool IsOn { get; private set; }
        public int Brightness { get; set; } = 50;

        public event Action<bool> OnStateChanged;

        public void Toggle()
        {
            IsOn = !IsOn;
            OnStateChanged?.Invoke(IsOn);
        }
    }
}
