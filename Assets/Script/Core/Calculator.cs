using UnityEngine;

public static class Calculator
{
    public static int CalculateDamage(int attack, int defense)
    {
        int effectiveAttack = Mathf.Max(attack, 0);
        int effectiveDefense = Mathf.Max(defense, 0);

        if (effectiveAttack == 0)
        {
            return 0;
        }

        float damageMultiplier = effectiveAttack / (effectiveAttack + (float)effectiveDefense);
        int damage = Mathf.RoundToInt(effectiveAttack * damageMultiplier);
        return Mathf.Max(damage, 1);
    }
}