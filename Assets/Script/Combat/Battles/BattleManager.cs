using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour, IBattleManager
{
    [SerializeField] private List<Enemy> enemies = new List<Enemy>();
    [SerializeField] private PlayerCombatant player;
    [SerializeField] private Transform playerPivot;
    [SerializeField] private Transform leftEnemyPivot;
    [SerializeField] private Transform rightEnemyPivot;
    [SerializeField] private Transform centerEnemyPivot;
    [SerializeField] private Transform bigEnemyPivot;
    
    private int turn;
    private BattleInstance currentBattleInstance;

    private void Start()
    {
        Enemy attacker = FindFirstObjectByType<Enemy>();
        PlayerCombatant defender = player != null ? player : FindFirstObjectByType<PlayerCombatant>();

        if (attacker == null || defender == null)
        {
            Debug.LogError("Per avviare il test servono un Enemy attivo e un Player attivo nella scena.", this);
            return;
        }

        EnemyAttack attack = GetFirstAttack(attacker);
        if (attack == null)
        {
            Debug.LogError("Il nemico non ha un EnemyAttack valido nelle liste degli attacchi.", attacker);
            return;
        }

        player = defender;
        enemies.Clear();
        enemies.Add(attacker);
        StartBattle(attacker, new List<ICombatant> { defender }, attack);
    }

    public void InitializeBattleManager(PlayerCombatant p, BattleInfo battleInfo)
    {
        if (p == null)
        {
            Debug.LogError("Per inizializzare la battaglia serve un PlayerCombatant valido.", this);
            return;
        }

        if (battleInfo == null)
        {
            Debug.LogError("Per inizializzare la battaglia serve un BattleInfo valido.", this);
            return;
        }

        player = p;
        List<Enemy> enemyList = new List<Enemy>();
        if (battleInfo.enemy != null)
        {
            foreach (GameObject enemyPrefab in battleInfo.enemy)
            {
                Enemy enemy = InstantiateEnemy(enemyPrefab);
                if (enemy != null)
                {
                    enemyList.Add(enemy);
                }
            }
        }

        Enemy bigEnemy = InstantiateEnemy(battleInfo.BigEnemy);
        if (bigEnemy != null)
        {
            enemyList.Add(bigEnemy);
        }

        if (enemyList.Count == 0)
        {
            Debug.LogError("BattleInfo non contiene prefab validi con un componente Enemy.", this);
            return;
        }

        enemies = enemyList;
        turn = 0;
    }

    private Enemy InstantiateEnemy(GameObject enemyPrefab)
    {
        if (enemyPrefab == null)
        {
            return null;
        }

        GameObject enemyInstance = Instantiate(enemyPrefab, transform);
        Enemy enemy = enemyInstance.GetComponent<Enemy>();
        if (enemy == null)
        {
            Debug.LogWarning($"Il prefab {enemyPrefab.name} non ha un componente Enemy.", this);
            Destroy(enemyInstance);
        }

        return enemy;
    }

    private EnemyAttack GetFirstAttack(Enemy enemy)
    {
        if (enemy.SequencialAttack != null)
        {
            foreach (EnemyAttack attack in enemy.SequencialAttack)
            {
                if (attack != null)
                {
                    EnemyAttack attacktemp = attack;
                    enemy.SequencialAttack.Remove(attack);
                    return attacktemp;
                }
            }
        }

        if (enemy.RandomAttack != null)
        {
            int randomIndex = Random.Range(0, enemy.RandomAttack.Count);
            EnemyAttack attack = enemy.RandomAttack[randomIndex];

            if (attack != null)
            {
                return attack;
            }
        }

        return null;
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

        if (defenders[0] == null)
        {
            Debug.LogWarning("Il difensore deve essere assegnato.", this);
            return;
        }

        if (InputManager.Instance == null)
        {
            Debug.LogError("InputManager non presente nella scena.", this);
            return;
        }

        Transform attackerPivot = GetCombatantPivot(attacker);
        Transform defenderPivot = GetCombatantPivot(defenders[0]);
        if (attackerPivot == null || defenderPivot == null)
        {
            Debug.LogError("Assegna i pivot di posizione mancanti nel BattleManager.", this);
            return;
        }

        BattleInstance battleInstance = null;
        if (attacker is PlayerCombatant player && defenders.Count == 1 && defenders[0] is Enemy enemy)
        {
            battleInstance = BattleInstance.Create(player, enemy, attack, attackerPivot, defenderPivot, transform);
        }
        else if (attacker is Enemy enemy2 && defenders.Count == 1 && defenders[0] is PlayerCombatant player2)
        {
            battleInstance = BattleInstance.Create(enemy2, player2, attack, attackerPivot, defenderPivot, transform);
        }

        if (battleInstance == null)
        {
            Debug.LogWarning("La combinazione di combattenti non è supportata.", this);
            return;
        }

        if (attacker is Enemy enemyAttacker && !enemies.Contains(enemyAttacker))
        {
            enemies.Add(enemyAttacker);
        }
        if (attacker is PlayerCombatant attackingPlayer)
        {
            player = attackingPlayer;
        }
        if (defenders[0] is Enemy enemyDefender && !enemies.Contains(enemyDefender))
        {
            enemies.Add(enemyDefender);
        }
        if (defenders[0] is PlayerCombatant defendingPlayer)
        {
            player = defendingPlayer;
        }

        currentBattleInstance = battleInstance;
        InputManager.Instance.SetMode(InputManagerMode.Battle);
        currentBattleInstance.StartAttack();
        StartCoroutine(WaitForBattleCompletion(currentBattleInstance));
    }

    private Transform GetCombatantPivot(ICombatant combatant)
    {
        if (combatant is PlayerCombatant)
        {
            return playerPivot;
        }

        if (combatant is Enemy enemy)
        {
            return GetEnemyPivot(enemy.Position);
        }

        return null;
    }

    private Transform GetEnemyPivot(EnemyPosition position)
    {
        switch (position)
        {
            case EnemyPosition.Left:
                return leftEnemyPivot;
            case EnemyPosition.Right:
                return rightEnemyPivot;
            case EnemyPosition.Center:
                return centerEnemyPivot;
            case EnemyPosition.Big:
                return bigEnemyPivot;
            default:
                return null;
        }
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

    public void IncreaseTurn()
    {
        turn++;
    }

    public bool CheckIfBattleIsOver()
    {
        return AllEnemyDefeated() || PlayerDefeated();
    }

    public bool AllEnemyDefeated()
    {
        if (enemies.Count == 0)
        {
            return false;
        }

        foreach (Enemy enemy in enemies)
        {
            if (enemy != null && !enemy.IsDead())
            {
                return false;
            }
        }

        return true;
    }

    public bool PlayerDefeated()
    {
        return player != null && player.IsDead();
    }

    public int getTurn()
    {
        return turn;
    }

    public bool CheckEnemyDefeated(Enemy enemy)
    {
        if (enemy == null)
        {
            Debug.LogWarning("Il nemico passato è nullo.", this);
            return false;
        }

        return enemy.IsDead();
    }
}
