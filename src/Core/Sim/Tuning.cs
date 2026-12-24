namespace Core.Sim;

public sealed record Tuning(
    uint TickRateHz,
    float CrouchSpeed,
    float WalkSpeed,
    float RunSpeed,
    float CapsuleRadius,
    float StandHeight,
    float CrouchHeight);