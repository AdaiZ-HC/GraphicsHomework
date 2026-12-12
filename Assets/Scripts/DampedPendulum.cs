using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class DampedPendulum : MonoBehaviour
{
    private const double InitialAngle = 55.0;
    private const double ArrowAcceleration = 8.0;

    private static readonly PendulumEquation Equation = new PendulumEquation(9.81, 0.48);

    [SerializeField] private Transform pivot;

    private Quaternion restRotation;
    private PendulumState state;
    private double time;
    private double remainder;

    private void Awake()
    {
        restRotation = pivot.localRotation;
        Release();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard?.spaceKey.wasPressedThisFrame == true)
            Release();

        int right = keyboard?.rightArrowKey.isPressed == true ? 1 : 0;
        int left = keyboard?.leftArrowKey.isPressed == true ? 1 : 0;
        double push = (right - left) * ArrowAcceleration;

        remainder += Math.Min(Time.deltaTime, 0.1);
        while (remainder >= PendulumEquation.StepSeconds)
        {
            Equation.Advance(ref state, time, push);
            time += PendulumEquation.StepSeconds;
            remainder -= PendulumEquation.StepSeconds;
        }

        UpdatePose();
    }

    private void Release()
    {
        state = new PendulumState(InitialAngle);
        time = 0.0;
        remainder = 0.0;
        UpdatePose();
    }

    private void UpdatePose()
    {
        pivot.localRotation = restRotation
            * Quaternion.AngleAxis((float)state.DisplayAngle, Vector3.forward);
    }
}
