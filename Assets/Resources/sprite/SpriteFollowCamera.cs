using UnityEngine;

public class SpriteFollowCamera : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning("SpriteFollowCamera requires a camera or a camera tagged MainCamera.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        transform.LookAt(targetCamera.transform.position, Vector3.up);
    }
}
