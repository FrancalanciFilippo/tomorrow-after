using UnityEngine;

public readonly struct ProjectileRail
{
    public readonly Vector3 startPoint;
    public readonly Vector3 endPoint;
    public readonly float amplitude;
    public readonly float zRotationAngle;
    private readonly Vector3 _curveAxis;

    public ProjectileRail(
        Vector3 startPoint,
        Vector3 endPoint,
        float amplitude,
        float zRotationAngle = 0f,
        bool horizontalCurve = false)
    {
        this.startPoint = startPoint;
        this.endPoint = endPoint;
        this.amplitude = amplitude;
        this.zRotationAngle = zRotationAngle;

        Vector3 direction = endPoint - startPoint;
        if (direction.sqrMagnitude < 0.000001f)
        {
            _curveAxis = Quaternion.AngleAxis(zRotationAngle, Vector3.forward) * Vector3.up;
            return;
        }

        Vector3 forward = direction.normalized;
        Vector3 worldUp = Mathf.Abs(Vector3.Dot(forward, Vector3.up)) > 0.999f
            ? Vector3.forward
            : Vector3.up;

        Vector3 right = Vector3.Cross(worldUp, forward).normalized;
        Vector3 up = Vector3.Cross(forward, right).normalized;

        Vector3 baseAxis = horizontalCurve ? right : up;
        _curveAxis = (Quaternion.AngleAxis(zRotationAngle, Vector3.forward) * baseAxis).normalized;
    }

    public Vector3 Evaluate(float t)
    {
        t = Mathf.Clamp01(t);

        Vector3 linearPoint = Vector3.LerpUnclamped(startPoint, endPoint, t);
        float parabola = 4f * t * (1f - t);

        return linearPoint + _curveAxis * (amplitude * parabola);
    }
}