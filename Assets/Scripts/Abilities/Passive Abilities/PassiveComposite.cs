using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Passive Ability", menuName = "Unit/Ability Object/Passive Composite")]
public class PassiveComposite : PassiveAbility
{
    [Header("[ Composite Passives ]")]
    public List<PassiveAbility> passives = new();

    public override void ActivatePassive(Unit unit)
    {
        foreach (PassiveAbility passive in passives)
        {
            passive.ActivatePassive(unit);
        }
    }

    public override void DeactivatePassive(Unit unit)
    {
        for (int i = passives.Count - 1; i >= 0; i--)
        {
            passives[i].DeactivatePassive(unit);
        }
    }

    protected override string GetPassiveDescription(TooltipObject tooltipInfo)
    {
        string temp = "";

        for (int i = 0; i < passives.Count; i++)
        {
            PassiveAbility passive = passives[i];

            var color = passive.isPositive ? ColorDatabase.Positive : ColorDatabase.Negative;
            string separator = i == 0 ? "\n" : "\n\n";

            temp += $"{separator}<color={color}>Passive {i + 1}: </color>{passive.ParseDescription(passive.description, tooltipInfo)}";
        }

        return temp;
    }
}