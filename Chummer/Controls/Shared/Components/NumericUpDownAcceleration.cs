// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// This file is based on the NumericUpDownAcceleration class from the System.Windows.Forms namespace.
namespace System.Windows.Forms
{

    /// <summary>
    ///  Comprises the information specifying how acceleration should be performed
    ///  on a Windows up-down control when the up/down button is pressed for certain
    ///  amount of time.
    /// </summary>
    public class NumericUpDownAcceleration
    {
        private int _seconds;        // Ideally we would use UInt32 but it is not CLS-compliant.
        private decimal _increment;  // Ideally we would use UInt32 but NumericUpDown uses Decimal values.

        public NumericUpDownAcceleration(int seconds, decimal increment)
        {
            if (seconds < 0 || increment < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(seconds), nameof(increment), "Seconds and increment must be greater than 0");
            }

            _seconds = seconds;
            _increment = increment;
        }

        /// <summary>
        ///  Determines the amount of time for the UpDown control to wait to set the increment
        ///  step when holding the up/down button.
        /// </summary>
        public int Seconds
        {
            get
            {
                return _seconds;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), nameof(_seconds), "Seconds must be greater than 0");
                }
                _seconds = value;
            }
        }

        /// <summary>
        ///  Determines the amount to increment by.
        /// </summary>
        public decimal Increment
        {
            get
            {
                return _increment;
            }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), nameof(_increment), "Increment must be greater than 0");
                }

                _increment = value;
            }
        }
    }
}