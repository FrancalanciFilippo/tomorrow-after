using System.Collections.Generic;
using UnityEngine;

public interface IBattleManager
{
    public void StartBattle(ICombatant attacker, List<ICombatant> defenders, IAttack attack);
    public void IncreaseTurn();
    public int getTurn();
    public bool CheckIfBattleIsOver();
    public bool AllEnemyDefeated();
    public bool PlayerDefeated();
    public bool CheckEnemyDefeated(Enemy enemy);

    //public Dialogue DialogueLine(int turn);


}
