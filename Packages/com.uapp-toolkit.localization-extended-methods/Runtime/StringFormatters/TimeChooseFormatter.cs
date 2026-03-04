using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Localization.SmartFormat.Core.Extensions;
using UnityEngine.Localization.SmartFormat.Core.Parsing;

namespace UAppToolKit.StringFormatters
{
    [Serializable]
    // Example {0:timechoose(m|s):%m'm '%s's'|%s's'|'%s's'}

    public class TimeChooseFormatter : FormatterBase, IFormatterLiteralExtractor
    {
        private const char SplitChar = '|';

        /// <summary>
        /// Creates a new instance of the formatter.
        /// </summary>
        public TimeChooseFormatter()
        {
            Names = DefaultNames;
        }

        /// <inheritdoc/>
        public override string[] DefaultNames => new[] { "timechoose", "tch" };

        /// <inheritdoc/>
        public override bool TryEvaluateFormat(IFormattingInfo formattingInfo)
        {
            var currentValue = formattingInfo.CurrentValue;

            TimeSpan fromTime;

            currentValue ??= TimeSpan.Zero;

            switch (currentValue)
            {
                case TimeSpan timeSpan:
                    fromTime = timeSpan;
                    break;
                default:
                    return false;
            }

            if (formattingInfo.FormatterOptions == "") return false;
            var chooseOptions = formattingInfo.FormatterOptions.Split(SplitChar);
            var formats = formattingInfo.Format.Split(SplitChar);
            if (formats.Count < 2) return false;

            var chosenFormat = DetermineChosenFormat(fromTime, formattingInfo, formats, chooseOptions);
            var stringFormat = chosenFormat.ToString();
            var timeString = fromTime.ToString(stringFormat);
            formattingInfo.Write(timeString);

            return true;
        }

        private Format DetermineChosenFormat(TimeSpan currentValue, IFormattingInfo formattingInfo, IList<Format> choiceFormats, string[] chooseOptions)
        {
            var currentValueString = GetTimeSpanKey(currentValue, chooseOptions);

            var chosenIndex = Array.IndexOf(chooseOptions, currentValueString);

            // Validate the number of formats:
            if (choiceFormats.Count < chooseOptions.Length)
                throw formattingInfo.FormattingException("You must specify at least " + chooseOptions.Length +
                    " choices");
            if (choiceFormats.Count > chooseOptions.Length + 1)
                throw formattingInfo.FormattingException("You cannot specify more than " + (chooseOptions.Length + 1) +
                    " choices");
            if (chosenIndex == -1 && choiceFormats.Count == chooseOptions.Length)
                throw formattingInfo.FormattingException("\"" + currentValueString +
                    "\" is not a valid choice, and a \"default\" choice was not supplied");

            if (chosenIndex == -1) chosenIndex = choiceFormats.Count - 1;

            var chosenFormat = choiceFormats[chosenIndex];
            return chosenFormat;
        }

        private string GetTimeSpanKey(TimeSpan currentValue, string[] chooseOptions)
        {
            if (currentValue.TotalDays >= 1 && chooseOptions.Contains("d")) return "d";
            if (currentValue.TotalHours >= 1 && chooseOptions.Contains("h")) return "h";
            if (currentValue.TotalMinutes >= 1 && chooseOptions.Contains("m")) return "m";
            if (currentValue.TotalSeconds >= 1 && chooseOptions.Contains("s")) return "s";
            return "none";
        }

        /// <inheritdoc/>
        public void WriteAllLiterals(IFormattingInfo formattingInfo)
        {
            if (formattingInfo.FormatterOptions == "")
                return;

            var formats = formattingInfo.Format.Split(SplitChar);
            if (formats.Count < 2)
                return;

            for (int i = 0; i < formats.Count; ++i)
            {
                formattingInfo.Write(formats[i], null);
            }
        }
    }
}