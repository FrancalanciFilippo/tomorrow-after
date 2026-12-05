using UnityEngine;

public class EnemyRailFactory : MonoBehaviour
{
    [System.Serializable]
    private struct RailSettings
    {
        [SerializeField] private float amplitude;
        [SerializeField] private float zRotationAngle;

        public float Amplitude => amplitude;
        public float ZRotationAngle => zRotationAngle;

        public RailSettings(float amplitude, float zRotationAngle)
        {
            this.amplitude = amplitude;
            this.zRotationAngle = zRotationAngle;
        }
    }
    public void Start()
    {
        x0 = null;
        x1 = null;
    }

    [SerializeField] private Transform x0;
    [SerializeField] private Transform x1;
    [SerializeField] private bool horizontalCurve = false;
    [SerializeField] private Color gizmoColor = Color.green;

    [SerializeField] private RailSettings[] railSettings =
    {
        new RailSettings(-6f, 0f),
        new RailSettings(-2.5f, 0f),
        new RailSettings(3.5f, 0f),
        new RailSettings(0f, 0f)
    };

    public void setX(Transform x0, Transform x1)
    {
        this.x0 = x0;
        this.x1 = x1;
    }

    public ProjectileRail[] BuildRails()
    {
        if (x0 == null || x1 == null)
        {
            Debug.LogWarning("Assegna x0 e x1 all'EnemyRailFactory.", this);
            return new ProjectileRail[0];
        }

        Vector3 p0 = this.x0.position;
        Vector3 p1 = this.x1.position;
        if (railSettings == null || railSettings.Length == 0)
        {
            return new ProjectileRail[0];
        }

        ProjectileRail[] builtRails = new ProjectileRail[railSettings.Length];

        for (int i = 0; i < railSettings.Length; i++)
        {
            RailSettings settings = railSettings[i];
            builtRails[i] = new ProjectileRail(
                p0,
                p1,
                settings.Amplitude,
                settings.ZRotationAngle,
                horizontalCurve);
        }

        return builtRails;
    }

/*--------------DEBUG GIZMOS---------------*/

    private void OnDrawGizmos()
    {
        x0=GetComponentInParent<Transform>();
        x1 = GameObject.FindWithTag("Player").transform;
        if (x0 == null || x1 == null) return;

        ProjectileRail[] rails = BuildRails();
        const int segments = 24;
        Color previousColor = Gizmos.color;
        Gizmos.color = gizmoColor;

        foreach (ProjectileRail rail in rails)
        {
            Vector3 previousPoint = rail.Evaluate(0f);
            for (int i = 1; i <= segments; i++)
            {
                float t = i / (float)segments;
                Vector3 nextPoint = rail.Evaluate(t);
                Gizmos.DrawLine(previousPoint, nextPoint);
                previousPoint = nextPoint;
            }
        }

        Gizmos.color = previousColor;
    }
}