using System;
using System.Collections.Generic;
using UnityEngine;

public enum AbilitySourceTarget
{
    Any,
    Ally,
    Enemy
}

[Serializable]
public class AbilitySourceOverride
{
    [Header("[ Affected Ability ]")]
    public AffectedAbility affectedAbility;
    public AbilityType abilityType;
    public List<AbilityObject> specificAbilities = new();

    [Header("[ Target Source ]")]
    public AbilitySourceTarget target = AbilitySourceTarget.Any;
    public AbilitySchool targetSchool;
    public AttributeType targetAttribute;

    [Header("[ Scaling Override ]")]
    public AttributeType replacementAttribute;
    public float replacementScaling;
    public float replacementLevelScaling;

    public bool IsValidAbility(AbilityObject ability)
    {
        if (ability == null)
        {
            return false;
        }

        return affectedAbility == AffectedAbility.AnyAbility || 
              (affectedAbility == AffectedAbility.TypedAbility && ability.abilityType == abilityType) || 
              (affectedAbility == AffectedAbility.SpecificAbility && specificAbilities.Contains(ability));
    }

    public bool IsValidSource(AbilityObject ability, AbilitySource source, AbilitySourceTarget sourceTarget)
    {
        return IsValidAbility(ability) && 
            (target == AbilitySourceTarget.Any || target == sourceTarget) && 
            source.school == targetSchool && 
            source.attributeType == targetAttribute;
    }
}

public struct AbilitySourceValues
{
    public AttributeType attributeType;
    public float scaling;
    public float levelScaling;

    public AbilitySourceValues(AttributeType attributeType, float scaling, float levelScaling)
    {
        this.attributeType = attributeType;
        this.scaling = scaling;
        this.levelScaling = levelScaling;
    }

    public bool HasAttributeScaling()
    {
        return scaling != 0 || levelScaling != 0;
    }

    public float GetScaling(int level)
    {
        return scaling + levelScaling * (level - 1);
    }
}