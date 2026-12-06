using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Passive Ability", menuName = "Unit/Ability Object/Passive Ability Source Modifier")]
public class PassiveAbilitySourceModifier : PassiveAbility
{
    [Header("[ Ability Source Modifications ]")]
    public List<AbilitySourceOverride> modifications = new();

    public override void ActivatePassive(Unit unit)
    {
    }

    public override void DeactivatePassive(Unit unit)
    {
    }

    public override string ParseDescription(string s, TooltipObject tooltipInfo)
    {
        string temp = base.ParseDescription(s, tooltipInfo);

        for (int i = 0; i < modifications.Count; i++)
        {
            var modification = modifications[i];
            string prefix = (i + 1).ToString();

            string color = ColorDatabase.AttributeColor(modification.replacementAttribute);
            string attributeName = GeneralUtilities.GetCorrectAttributeName(modification.replacementAttribute);

            string originalAttributeName = GeneralUtilities.GetCorrectAttributeName(modification.targetAttribute);
            string originalColor = ColorDatabase.AttributeColor(modification.targetAttribute);

            Unit unit = GeneralUtilities.GetCorrectUnit(tooltipInfo);

            int abilityLevel = 1;

            if (unit != null && 
                modification.affectedAbility == AffectedAbility.SpecificAbility && 
                modification.specificAbilities.Count == 1)
            {
                abilityLevel = Mathf.Max(unit.spellbook.GetAbilityLevel(modification.specificAbilities[0]), 1);
            }

            float totalScaling = modification.replacementScaling + modification.replacementLevelScaling * (abilityLevel - 1);

            string scaling = $"{totalScaling * 100:0.##}%";
            string levelScaling = $"{modification.replacementLevelScaling * 100:0.##}%";

            temp = AbilityTooltipHandler.DetermineSpecificAbilities(temp, $"<{prefix}ability>", modification.specificAbilities);

            temp = temp.Replace($"<{prefix}scaling>", $"<color={color}>({scaling} {attributeName})</color>");
            temp = temp.Replace($"<{prefix}levelscaling>", $"<color={color}>({levelScaling} {attributeName})</color>");
            temp = temp.Replace($"<{prefix}originalattribute>", $"<color={originalColor}>{originalAttributeName}</color>");
        }

        return temp;
    }
}