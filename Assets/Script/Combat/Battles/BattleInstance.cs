using System.Collections;
using UnityEngine;

public class BattleInstance : MonoBehaviour
{
    public ICombatant FirstCombatant { get; private set; }
    public ICombatant SecondCombatant { get; private set; }
    public IAttack Attack { get; private set; }
    private bool isBattleRunning = false;
    public bool IsBattleRunning => isBattleRunning;

    public static BattleInstance Create(
        ICombatant firstCombatant,
        ICombatant secondCombatant,
        IAttack attack,
        Transform firstPivot,
        Transform secondPivot,
        Transform parent = null)
    {
        GameObject battleObject = new GameObject(nameof(BattleInstance));
        if (parent != null)
        {
            battleObject.transform.SetParent(parent);
        }

        BattleInstance battleInstance = battleObject.AddComponent<BattleInstance>();
        battleInstance.Initialize(firstCombatant, secondCombatant, attack, firstPivot, secondPivot);
        return battleInstance;
    }

    private void Initialize(
        ICombatant firstCombatant,
        ICombatant secondCombatant,
        IAttack attack,
        Transform firstPivot,
        Transform secondPivot)
    {
        FirstCombatant = firstCombatant;
        SecondCombatant = secondCombatant;
        Attack = attack;
        FirstPivot = firstPivot;
        SecondPivot = secondPivot;
    }

    private Transform FirstPivot { get; set; }
    private Transform SecondPivot { get; set; }

    public void StartAttack()
    {
        StartCoroutine(StartAttackCoroutine());
    }

    public IEnumerator StartAttackCoroutine()
    {
        isBattleRunning = true;
        Attack.StartAttack(FirstCombatant, SecondCombatant, FirstPivot, SecondPivot);
        while (Attack.GetRunning())
        {
            yield return null;
        }
        isBattleRunning = false;
    }
}
