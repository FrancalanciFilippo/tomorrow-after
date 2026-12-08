using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum ProjectileType
{
    DODGE = 0,
    PARRY = 1,
    BAIT = 2,
    CROSS = 3
}

public class EnemyAttack : MonoBehaviour, IAttack
{
    public const float CrossArrivalTolerance = 0.1f;
    [SerializeField] private int PTReward = 5;
    [SerializeField] private Projectile projectileData;
    public Projectile ProjectileData => projectileData;
    [SerializeField] private List<Action> actions = new List<Action>();
    private PlayerCombatant player;
    private Enemy enemy;

    [SerializeField] private EnemyRailFactory enemyRailFactoryPrefab;
    private bool isRunning;

    private void OnBattleEventReceived(InputType type)
    {
        List<Action> openActions = GetOpenActions();
        if (openActions.Count == 0)
        {
            return;
        }

        HandleBaitActions(openActions);

        List<Action> responseActions = openActions
            .Where(action => action.ProjectileType != ProjectileType.BAIT)
            .OrderBy(action => action.ArrivalTime)
            .ToList();
        if (responseActions.Count == 0)
        {
            return;
        }

        List<Action> arrivalGroup = GetArrivalGroup(responseActions);
        if (type == InputType.CROSS)
        {
            HandleCrossInput(responseActions, arrivalGroup);
            return;
        }

        HandleDodgeOrParryInput(type, arrivalGroup);
    }

    private List<Action> GetOpenActions()
    {
        return actions
            .Where(action => action != null &&
                             action.State == ActionState.EXECUTING &&
                             action.IsWindowOpen)
            .ToList();
    }

    private void HandleBaitActions(List<Action> openActions)
    {
        foreach (Action action in openActions.Where(action => action.ProjectileType == ProjectileType.BAIT))
        {
            action.MarkFailed();
            DamageOpponent();
        }
    }

    private List<Action> GetArrivalGroup(List<Action> sortedActions)
    {
        Action firstAction = sortedActions[0];
        return sortedActions
            .TakeWhile(action => action.ArrivalTime - firstAction.ArrivalTime <= CrossArrivalTolerance)
            .ToList();
    }

    private void HandleCrossInput(List<Action> responseActions, List<Action> arrivalGroup)
    {
        List<Action> crossedActions = responseActions
            .Where(action => action.ProjectileType == ProjectileType.CROSS)
            .ToList();
        List<Action> crossGroup = crossedActions.Count > 0
            ? GetArrivalGroup(crossedActions)
            : new List<Action>();

        if (crossGroup.Count < 2)
        {
            HandleIncorrectInput(arrivalGroup);
            return;
        }

        foreach (Action action in crossGroup)
        {
            action.MarkHandled();
        }

        LogSuccessfulInput(InputType.CROSS);
    }

    private void HandleDodgeOrParryInput(InputType type, List<Action> arrivalGroup)
    {
        ProjectileType expectedType;
        if (type == InputType.DODGE)
        {
            expectedType = ProjectileType.DODGE;
        }
        else if (type == InputType.PARRY)
        {
            expectedType = ProjectileType.PARRY;
        }
        else
        {
            return;
        }

        Action matchingAction = arrivalGroup.FirstOrDefault(action => action.ProjectileType == expectedType);
        if (matchingAction != null)
        {
            matchingAction.MarkHandled();
            LogSuccessfulInput(type);
        }
        else
        {
            HandleIncorrectInput(arrivalGroup);
        }
    }

    private void OnActionInsuccessfulEvent()
    {
        DamageOpponent();
    }

    private void HandleIncorrectInput(List<Action> failedActions)
    {
        foreach (Action action in failedActions)
        {
            if (action.State == ActionState.EXECUTING &&
                action.ProjectileType != ProjectileType.BAIT)
            {
                action.MarkFailed();
                DamageOpponent();
            }
        }
    }

    private void DamageOpponent()
    {
        Debug.Log("<color=#FF0000><b>AVVERSARIO PRENDE DANNO</b></color>", this);
        int damage = Calculator.CalculateDamage(enemy.GetAttack(), player.GetDefense());
        player.TakeDamage(damage);
    }

    private void LogSuccessfulInput(InputType type)
    {
        Debug.Log($"<color=#00FF00><b>GIUSTO: {type}</b></color>", this);
        player.IncreasePT(PTReward);
    }

    private IEnumerator AttackCoroutine(ProjectileRail[] rails)
    {
        EventManager.Instance.battleEvent.InputPlayerEvent += OnBattleEventReceived;
        EventManager.Instance.battleEvent.ActionInsuccessfulEvent += OnActionInsuccessfulEvent;
        float timer = 0f;

        foreach (Action action in actions)
        {
            if (action == null)
            {
                Debug.LogWarning("La lista delle azioni contiene un elemento non assegnato.", this);
                continue;
            }

            action.ResetState();
        }
        MarkCrossedActions();

        foreach (Action action in actions.Where(action => action != null).OrderBy(action => action.TimeToShot))
        {
            while (timer < action.TimeToShot)
            {
                timer += Time.deltaTime;
                yield return null;
            }

            if (action.RailIndex < 0 || action.RailIndex >= rails.Length)
            {
                Debug.LogWarning($"L'indice rail {action.RailIndex} dell'azione non corrisponde a un rail disponibile.", this);
                action.MarkFailed();
                continue;
            }

            StartCoroutine(action.Execute(projectileData, rails[action.RailIndex]));
        }

        while (actions.Any(action => action != null && (action.State == ActionState.WAITING || action.State == ActionState.EXECUTING)))
        {
            yield return null;
        }
        EventManager.Instance.battleEvent.InputPlayerEvent -= OnBattleEventReceived;
        EventManager.Instance.battleEvent.ActionInsuccessfulEvent -= OnActionInsuccessfulEvent;
        yield return new WaitForSeconds(1f);
        SetRunning(false);
        
    }

    private void MarkCrossedActions()
    {
        List<Action> orderedActions = actions
            .Where(action => action != null &&
                             (action.ConfiguredProjectileType == ProjectileType.DODGE ||
                              action.ConfiguredProjectileType == ProjectileType.PARRY))
            .OrderBy(action => action.ArrivalTime)
            .ToList();

        int groupStart = 0;
        while (groupStart < orderedActions.Count)
        {
            int groupEnd = groupStart + 1;
            while (groupEnd < orderedActions.Count &&
                   orderedActions[groupEnd].ArrivalTime - orderedActions[groupStart].ArrivalTime <= CrossArrivalTolerance)
            {
                groupEnd++;
            }

            if (groupEnd - groupStart > 1)
            {
                for (int i = groupStart; i < groupEnd; i++)
                {
                    orderedActions[i].MakeItCross();
                }
            }

            groupStart = groupEnd;
        }
    }

    private ProjectileRail[] StartEnemyAttack(
        Enemy attacker,
        PlayerCombatant target,
        Transform attackerPivot,
        Transform targetPivot)
    {
        if (enemyRailFactoryPrefab == null)
        {
            Debug.LogWarning("Assegna un EnemyRailFactory all'attacco.", this);
            return new ProjectileRail[0];
        }

        if (attacker == null || target == null || attackerPivot == null || targetPivot == null)
        {
            Debug.LogWarning("L'attacco richiede combattenti e pivot validi.", this);
            return new ProjectileRail[0];
        }

        player = target;
        enemy = attacker;
        EnemyRailFactory enemyRailFactory = Instantiate(enemyRailFactoryPrefab, transform.position, Quaternion.identity);
        enemyRailFactory.transform.SetParent(transform);
        enemyRailFactory.setX(attackerPivot, targetPivot);
        ProjectileRail[] rails = enemyRailFactory.BuildRails();
        Destroy(enemyRailFactory.gameObject);
        return rails;
    }

    public void StartAttack(
        ICombatant attacker,
        ICombatant defender,
        Transform attackerPivot,
        Transform defenderPivot)
    {
        if (GetRunning())
        {
            Debug.LogWarning("L'attacco è già in esecuzione.", this);
            return;
        }

        SetRunning(true);
        ProjectileRail[] rails = StartEnemyAttack(
            attacker as Enemy,
            defender as PlayerCombatant,
            attackerPivot,
            defenderPivot);
        StartCoroutine(AttackCoroutine(rails));
    }

    public bool GetRunning()
    {
        return isRunning;
    }

    public void SetRunning(bool running)
    {
        isRunning = running;
    }
}
