using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class PendulumFraming : MonoBehaviour
{
    private const float ViewHalfHeight = 2.55f;
    private const float MinimumViewWidth = 4.65f;

    private Camera sceneCamera;

    private void Awake()
    {
        sceneCamera = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        sceneCamera.orthographicSize = Mathf.Max(ViewHalfHeight, MinimumViewWidth / (2f * sceneCamera.aspect));
    }
}
