using System.Collections.Generic;
using System.Linq;
using UnityEngine.Localization;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace UAppToolKit
{
    public static class LocalizationExtensions
    {
        public static LocalizedString SetArguments(this LocalizedString localizedString, params object[] args)
        {
            localizedString.Arguments = args.ToList();
            return localizedString;
        }

        public static LocalizedString SetArgument(this LocalizedString localizedString, int index, object arg)
        {
            localizedString.Arguments ??= new List<object>();

            if (localizedString.Arguments.Count <= index)
            {
                localizedString.Arguments.Add(arg);
            }
            else
            {
                localizedString.Arguments[index] = arg;
            }

            return localizedString;
        }

        public static LocalizedString SetArgument(this LocalizedString localizedString, string name, int value)
        {
            localizedString.Add(name, new IntVariable { Value = value });
            return localizedString;
        }

        public static LocalizedString SetArgument(this LocalizedString localizedString, string name, float value)
        {
            localizedString.Add(name, new FloatVariable { Value = value });
            return localizedString;
        }

        public static LocalizedString SetArgument(this LocalizedString localizedString, string name, string value)
        {
            localizedString.Add(name, new StringVariable { Value = value });
            return localizedString;
        }

        public static LocalizedString SetArgument(this LocalizedString localizedString, string name, bool value)
        {
            localizedString.Add(name, new BoolVariable { Value = value });
            return localizedString;
        }

        public static LocalizedString SetArgument(this LocalizedString localizedString, string name, LocalizedString value)
        {
            localizedString.Add(name, value);
            return localizedString;
        }

        public static LocalizedString Clone(this LocalizedString localizedString)
        {
            return new LocalizedString
            {
                TableReference = localizedString.TableReference,
                TableEntryReference = localizedString.TableEntryReference
            };
        }
    }
}