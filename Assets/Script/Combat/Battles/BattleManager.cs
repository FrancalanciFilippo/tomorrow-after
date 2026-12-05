using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    List<Enemy> enemies = new List<Enemy>();
    Player player;
    private BattleInstance currentBattleInstance;

    private void Start()
    {
        Enemy attacker = FindFirstObjectByType<Enemy>();
        Player defender = FindFirstObjectByType<Player>();

        if (attacker == null || defender == null)
        {
            Debug.LogError("Per avviare il test servono un Enemy attivo e un Player attivo nella scena.", this);
            return;
        }

        EnemyAttack attack = attacker.Attacks[0];
        if (attack == null)
        {
            Debug.LogError("Il nemico non ha un EnemyAttack nella lista.", attacker);
            return;
        }

        StartBattle(attacker, new List<ICombatant> { defender }, attack);
    }

    public void InitializeBattleManager(Player p, BattleInfo battleInfo)
    {
        player = p;
        // Initialize the battle manager with the provided player and battle info
    }

    public void StartBattle(ICombatant attacker, List<ICombatant> defenders, IAttack attack)
    {
        if (currentBattleInstance != null)
        {
            Debug.LogWarning("È già in corso una battaglia.", this);
            return;
        }

        if (attacker == null || attack == null)
        {
            Debug.LogWarning("L'attaccante e l'attacco devono essere assegnati.", this);
            return;
        }

        if (defenders == null || defenders.Count != 1)
        {
            Debug.LogWarning("La battaglia richiede esattamente un difensore.", this);
            return;
        }

        if (InputManager.Instance == null)
        {
            Debug.LogError("InputManager non presente nella scena.", this);
            return;
        }

        BattleInstance battleInstance = null;
        if (attacker is Player player && defenders.Count == 1 && defenders[0] is Enemy enemy)
        {
            battleInstance = BattleInstance.Create(player, enemy, attack, transform);
        }
        else if (attacker is Enemy enemy2 && defenders.Count == 1 && defenders[0] is Player player2)
        {
            battleInstance = BattleInstance.Create(enemy2, player2, attack, transform);
        }

        if (battleInstance == null)
        {
            Debug.LogWarning("La combinazione di combattenti non è supportata.", this);
            return;
        }

        currentBattleInstance = battleInstance;
        InputManager.Instance.SetMode(InputManagerMode.Battle);
        currentBattleInstance.StartAttack();
        StartCoroutine(WaitForBattleCompletion(currentBattleInstance));
    }

    private IEnumerator WaitForBattleCompletion(BattleInstance battleInstance)
    {
        while (battleInstance != null && battleInstance.IsBattleRunning)
        {
            yield return null;
        }

        if (battleInstance != null)
        {
            Destroy(battleInstance.gameObject);
        }

        if (currentBattleInstance == battleInstance)
        {
            currentBattleInstance = null;
        }

        if (InputManager.Instance != null)
        {
            InputManager.Instance.SetMode(InputManagerMode.UI);
        }
    }
}



