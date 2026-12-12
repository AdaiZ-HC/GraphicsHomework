using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ChaoticPendulum : MonoBehaviour
{
    private const double NaturalFrequencySquared = 2.25;
    private const double Damping = 0.75;
    private const double DrivingFrequency = 1.0;
    private const double DrivingStrength = 1.21;
    private const double InitialAngle = 55.0;
    private const double PlaybackRate = 2.0;

    private static readonly PendulumEquation Equation = new PendulumEquation(
        NaturalFrequencySquared, Damping, NaturalFrequencySquared * DrivingStrength, DrivingFrequency);

    [SerializeField] private Transform pivot;

    private Quaternion restRotation;
    private PendulumState state;
    private double time;
    private double remainder;
    private bool paused;

    private void Awake()
    {
        restRotation = pivot.localRotation;
        Restart();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard?.spaceKey.wasPressedThisFrame == true)
            Restart();
        if (keyboard?.pKey.wasPressedThisFrame == true)
            paused = !paused;

        if (paused)
            return;

        remainder += Math.Min(Time.deltaTime, 0.1) * PlaybackRate;
        while (remainder >= PendulumEquation.StepSeconds)
        {
            Equation.Advance(ref state, time);
            time += PendulumEquation.StepSeconds;
            remainder -= PendulumEquation.StepSeconds;
        }

        UpdatePose();
    }

    private void Restart()
    {
        state = new PendulumState(InitialAngle);
        time = 0.0;
        remainder = 0.0;
        paused = false;
        UpdatePose();
    }

    private void UpdatePose()
    {
        pivot.localRotation = restRotation
            * Quaternion.AngleAxis((float)state.DisplayAngle, Vector3.forward);
    }
}
