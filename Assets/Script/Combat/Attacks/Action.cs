using System.Collections;
using UnityEngine;

public enum ActionState
{
    WAITING,
    EXECUTING,
    HANDLED,
    EXPIRED,
    FAILED
}

[System.Serializable]
public class Action
{
    public const float MaxTimelineTime = 30f;
    public const float MinTravelDuration = 0.3f;

    [SerializeField, Range(0f, MaxTimelineTime - MinTravelDuration)] private float timeToShot;
    [SerializeField, Range(0f, MaxTimelineTime)] private float arrivalTime;
    private float windowDuration = 0.12f;
    private float lateWindowDuration = 0.05f;
    [SerializeField] private ProjectileType projectileType;
    [SerializeField] private int railIndex;

    [System.NonSerialized] private ActionState state = ActionState.WAITING;
    [System.NonSerialized] private ProjectileType effectiveProjectileType;

    public float TimeToShot => timeToShot;
    public float ArrivalTime => arrivalTime;
    public float Duration => arrivalTime - timeToShot;
    public float LateWindowDuration => lateWindowDuration;
    public float WindowDuration => windowDuration;
    public ProjectileType ProjectileType => effectiveProjectileType;
    public ProjectileType ConfiguredProjectileType => projectileType;
    public int RailIndex => railIndex;

    public ActionState State => state;
    public bool IsWindowOpen => WindowIsOpen;

    private bool WindowIsOpen = false;

    public void ResetState()
    {
        state = ActionState.WAITING;
        WindowIsOpen = false;
        effectiveProjectileType = projectileType;
    }

    public void MakeItCross()
    {
        effectiveProjectileType = global::ProjectileType.CROSS;
    }

    public void MarkFailed()
    {
        state = ActionState.FAILED;
        WindowIsOpen = false;
    }

    public void MarkHandled()
    {
        state = ActionState.HANDLED;
        WindowIsOpen = false;
    }

    public IEnumerator Execute(Projectile projectile, ProjectileRail rail)
    {
        if (state != ActionState.WAITING)
        {
            yield break;
        }

        state = ActionState.EXECUTING;

        float travelDuration = Duration;
        if (travelDuration < MinTravelDuration)
        {
            Debug.LogWarning($"La durata del viaggio deve essere almeno {MinTravelDuration:0.0} secondi.");
            state = ActionState.FAILED;
            WindowIsOpen = false;
            yield break;
        }

        GameObject projectilePrefab = GetProjectilePrefab(projectile);
        if (projectilePrefab == null)
        {
            Debug.LogWarning($"Nessun prefab assegnato per il tipo di proiettile {effectiveProjectileType}.");
            state = ActionState.FAILED;
            yield break;
        }

        GameObject projectileInstance = Object.Instantiate(
            projectilePrefab,
            rail.Evaluate(0f),
            Quaternion.identity);
        float elapsed = 0f;

        while (elapsed < travelDuration &&
               projectileInstance != null &&
               state == ActionState.EXECUTING)
        {
            elapsed += Time.deltaTime;
            projectileInstance.transform.position = rail.Evaluate(elapsed / travelDuration);
            float windowOpenTime = Mathf.Max(0f, travelDuration - windowDuration);
            if (elapsed >= windowOpenTime && !WindowIsOpen)
            {
                WindowIsOpen = true;
            }
            yield return null;
        }

        if (state == ActionState.HANDLED || state == ActionState.FAILED)
        {
            if (projectileInstance != null)
            {
                Object.Destroy(projectileInstance);
            }

            yield break;
        }

        if (projectileInstance != null)
        {
            projectileInstance.transform.position = rail.Evaluate(1f);
        }

        yield return new WaitForSeconds(Mathf.Max(0f, lateWindowDuration));
        WindowIsOpen = false;

        if (projectileInstance != null)
        {
            Object.Destroy(projectileInstance);
        }

        if (state == ActionState.EXECUTING)
        {
            state = ActionState.EXPIRED;
            if (effectiveProjectileType != ProjectileType.BAIT)
            {
                EventManager.Instance.battleEvent.InvokeActionInsuccessfulEvent();
            }
        }
    }

    private GameObject GetProjectilePrefab(Projectile projectile)
    {
        if (projectile == null)
        {
            return null;
        }

        switch (effectiveProjectileType)
        {
            case ProjectileType.DODGE:
                return projectile.DodgeProjectilePrefab;
            case ProjectileType.PARRY:
                return projectile.ParryProjectilePrefab;
            case ProjectileType.BAIT:
                return projectile.NoneProjectilePrefab;
            case ProjectileType.CROSS:
                return projectile.CrossProjectilePrefab;
            default:
                return null;
        }
    }
}
