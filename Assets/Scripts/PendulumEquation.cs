using System;

internal readonly struct PendulumEquation
{
    public const double StepSeconds = 1.0 / 240.0;
    public const double RadiansPerDegree = Math.PI / 180.0;

    private readonly double gravityCoefficient;
    private readonly double damping;
    private readonly double driveAmplitude;
    private readonly double driveFrequency;

    public PendulumEquation(double gravityCoefficient, double damping,
        double driveAmplitude = 0.0, double driveFrequency = 0.0)
    {
        this.gravityCoefficient = gravityCoefficient;
        this.damping = damping;
        this.driveAmplitude = driveAmplitude;
        this.driveFrequency = driveFrequency;
    }

    // Fourth-order Runge-Kutta, with a fixed step independent of the render frame rate.
    public void Advance(ref PendulumState state, double time, double inputAcceleration = 0.0)
    {
        double h = StepSeconds;
        double angle = state.Angle;
        double speed = state.AngularVelocity;

        double angle1 = speed;
        double speed1 = Acceleration(time, angle, speed, inputAcceleration);
        double angle2 = speed + h * speed1 / 2.0;
        double speed2 = Acceleration(time + h / 2.0, angle + h * angle1 / 2.0, angle2, inputAcceleration);
        double angle3 = speed + h * speed2 / 2.0;
        double speed3 = Acceleration(time + h / 2.0, angle + h * angle2 / 2.0, angle3, inputAcceleration);
        double angle4 = speed + h * speed3;
        double speed4 = Acceleration(time + h, angle + h * angle3, angle4, inputAcceleration);

        state.Angle += h * (angle1 + 2.0 * angle2 + 2.0 * angle3 + angle4) / 6.0;
        state.AngularVelocity += h * (speed1 + 2.0 * speed2 + 2.0 * speed3 + speed4) / 6.0;
    }

    private double Acceleration(double time, double angle, double speed, double inputAcceleration)
    {
        return -gravityCoefficient * Math.Sin(angle) - damping * speed
            + driveAmplitude * Math.Cos(driveFrequency * time) + inputAcceleration;
    }
}

internal struct PendulumState
{
    public double Angle;
    public double AngularVelocity;

    public PendulumState(double angleDegrees)
    {
        Angle = angleDegrees * PendulumEquation.RadiansPerDegree;
        AngularVelocity = 0.0;
    }

    public double DisplayAngle => Math.IEEERemainder(Angle, 2.0 * Math.PI)
        / PendulumEquation.RadiansPerDegree;
}

