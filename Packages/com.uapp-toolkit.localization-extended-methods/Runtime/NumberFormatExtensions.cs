using System;

namespace UAppToolKit
{
    public static class NumberFormatExtensions
    {
        private static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Q", "QQ", "S", "SS", "O", "N" };

        public static string ToStringWithSuffix(this int value)
            => ToStringWithSuffix((long)value, 1000);

        public static string ToStringWithSuffix(this long value)
            => ToStringWithSuffix(value, 1000);

        public static string ToStringWithSuffix(this float value)
            => ToStringWithSuffix(value, 1000);

        public static string ToStringWithDelayedSuffix(this int value)
            => ToStringWithSuffix(value, 10000);

        public static string ToStringWithVeryDelayedSuffix(this float value)
            => ToStringWithSuffix(value, 10000000);

        private static string ToStringWithSuffix(this long value, int threshold)
        {
            if (value < threshold)
            {
                return value.ToString();
            }

            return ((float)value).ToStringWithSuffix();
        }

        private static string ToStringWithSuffix(float value, int threshold)
        {
            var suffixIndex = 0;
            var trimmedValue = value;
            while (Math.Abs(trimmedValue) >= threshold)
            {
                trimmedValue /= 1000;
                suffixIndex++;
            }

            var format = trimmedValue switch
            {
                < 10 => "{0:0.##}",
                < 100 => "{0:0.#}",
                _ => "{0:0}"
            };
            var formattedNumber = string.Format(format, trimmedValue);
            return $"{formattedNumber}{Suffixes[suffixIndex]}";
        }

        public static string ToPercent(this float value)
        {
            var percents = value * 100f;
            if (MathF.Abs(percents) > 0.01f)
            {
                return $"{percents:0.##}%";
            }

            return $"{percents:0.###}%";
        }
    }
}