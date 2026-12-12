using UnityEngine;
using UnityEngine.InputSystem;

public class PendulumMotion : MonoBehaviour
{
    private const float FullTurn = 2f * Mathf.PI;

    [SerializeField, Range(0f, 80f)]
    private float amplitudeDegrees = 35f;

    [SerializeField, Min(0.1f)]
    private float periodSeconds = 2f;

    [SerializeField, Min(1f)]
    private float keyboardDegreesPerSecond = 105f;

    private Quaternion restRotation;
    private float phase;
    private float angle;
    private bool automatic = true;

    private void Awake()
    {
        restRotation = transform.localRotation;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard?.spaceKey.wasPressedThisFrame == true)
            automatic = !automatic;

        int left = keyboard?.leftArrowKey.isPressed == true ? 1 : 0;
        int right = keyboard?.rightArrowKey.isPressed == true ? 1 : 0;
        int direction = right - left;

        if (direction != 0)
        {
            MoveManually(direction);
        }
        else if (automatic)
        {
            float phaseStep = FullTurn * Time.deltaTime / periodSeconds;
            phase = Mathf.Repeat(phase + phaseStep, FullTurn);
            angle = amplitudeDegrees * Mathf.Sin(phase);
        }

        transform.localRotation =
            restRotation * Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void MoveManually(int direction)
    {
        float targetAngle = direction * amplitudeDegrees;
        angle = Mathf.MoveTowards(angle, targetAngle, keyboardDegreesPerSecond * Time.deltaTime);

        // Match the oscillation to the current angle and direction before handing control back.
        float normalizedAngle = amplitudeDegrees > 0f ? angle / amplitudeDegrees : 0f;
        float risingPhase = Mathf.Asin(Mathf.Clamp(normalizedAngle, -1f, 1f));
        phase = direction > 0 ? risingPhase : Mathf.PI - risingPhase;
    }
}

