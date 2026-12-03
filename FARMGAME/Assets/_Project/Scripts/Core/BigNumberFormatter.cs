using System;
using System.Globalization;

namespace EcoFarm
{
    public static class BigNumberFormatter
    {
        private static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Qa", "Qi" };

        public static string Format(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return "0";

            bool negative = value < 0;
            double abs = Math.Abs(value);
            if (abs < 1000.0)
            {
                long rounded = (long)Math.Floor(abs + 1e-6);
                return negative ? "-" + rounded.ToString(CultureInfo.InvariantCulture) : rounded.ToString(CultureInfo.InvariantCulture);
            }

            int suffixIndex = 0;
            while (abs >= 1000.0 && suffixIndex < Suffixes.Length - 1)
            {
                abs /= 1000.0;
                suffixIndex++;
            }

            string formatted = abs >= 100.0
                ? abs.ToString("0", CultureInfo.InvariantCulture)
                : abs >= 10.0
                    ? abs.ToString("0.0", CultureInfo.InvariantCulture)
                    : abs.ToString("0.##", CultureInfo.InvariantCulture);

            return (negative ? "-" : "") + formatted + Suffixes[suffixIndex];
        }
    }
}
