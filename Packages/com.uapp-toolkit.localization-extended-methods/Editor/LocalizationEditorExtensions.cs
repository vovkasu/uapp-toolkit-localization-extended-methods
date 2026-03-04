using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;

namespace UAppToolKit.Editor
{
    public class LocalizationEditorExtensions
    {
        public static LocalizedString AddLocalizationEntry(string tableName, string key, string value)
        {
            var tableCollection = LocalizationEditorSettings.GetStringTableCollection(tableName);
            foreach (var table in tableCollection.StringTables)
            {
                var entry = table.GetEntry(key);
                if (entry != null)
                {
                    Debug.LogWarning($"Key '{key}' already exists in table '{tableName}'.");
                    return new LocalizedString { TableReference = tableName, TableEntryReference = key };
                }
            }

            foreach (var table in tableCollection.StringTables)
            {
                var entry = table.AddEntry(key, value);
                Debug.Log($"Added key '{key}' with value '{value}' to table '{table.TableCollectionName}' for locale '{table.LocaleIdentifier}'.");
            }

            EditorUtility.SetDirty(tableCollection);
            AssetDatabase.SaveAssets();
            Debug.Log("Changes saved.");

            return new LocalizedString { TableReference = tableName, TableEntryReference = key };
        }

    }
}