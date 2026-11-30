using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Common
{
    public enum BloodTypes
    {
      
        APositive=1,
        ANegative=2, 
        BPositive=3,
        BNegative=4,
        ABPositive=5,
        ABNegative=6,
        OPositive=7,
        ONegative=8
    }

    public static class BloodTypeExtensions
    {
        public static bool IsValid(this BloodTypes bloodType)
            => Enum.IsDefined(typeof(BloodTypes), bloodType);

        public static bool IsValidValue(int value)
            => Enum.IsDefined(typeof(BloodTypes), value);
    }
}

