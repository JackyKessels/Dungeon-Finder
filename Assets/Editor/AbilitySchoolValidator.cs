using UnityEditor;
using UnityEngine;

public static class AbilitySourceValidator
{
    [MenuItem("Tools/Validation/Validate Damage Reduction")]
    public static void ValidateDamageReduction()
    {
        string[] guids = AssetDatabase.FindAssets("t:ScriptableObject");

        int deviations = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);

            if (asset == null)
                continue;

            SerializedObject serializedObject = new SerializedObject(asset);
            SerializedProperty property = serializedObject.GetIterator();

            while (property.Next(true))
            {
                if (property.propertyType != SerializedPropertyType.Generic)
                    continue;

                var schoolProperty = property.FindPropertyRelative("school");
                var reductionProperty = property.FindPropertyRelative("reductionType");

                if (schoolProperty == null || reductionProperty == null)
                    continue;

                var school = (AbilitySchool)schoolProperty.intValue;
                var reduction = (ReductionType)reductionProperty.intValue;

                ReductionType expected = GetExpectedReduction(school);

                if (reduction != expected)
                {
                    Debug.LogWarning(
                        $"{asset.name}: {property.propertyPath} — " +
                        $"{school} uses {reduction}, expected {expected}.",
                        asset);

                    deviations++;
                }
            }
        }

        Debug.Log($"Damage reduction validation complete. " +
                  $"Found {deviations} deviations.");
    }

    private static ReductionType GetExpectedReduction(AbilitySchool school)
    {
        return school switch
        {
            AbilitySchool.Physical => ReductionType.Armor,
            AbilitySchool.Healing => ReductionType.None,
            AbilitySchool.Sacrificial => ReductionType.None,
            _ => ReductionType.Resistance
        };
    }
}