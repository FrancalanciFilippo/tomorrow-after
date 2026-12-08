using UnityEngine;

public interface IAttack
{
    public void StartAttack(
        ICombatant attacker,
        ICombatant defender,
        Transform attackerPivot,
        Transform defenderPivot);
    public bool GetRunning();
    public void SetRunning(bool running);
}
