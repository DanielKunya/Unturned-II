using System.Numerics;

namespace Core.Sim;

public static class Movement
{
    public static MovementState Step(MovementState state, MoveCommand cmd, IWorldQuery world, Tuning tuning)
    {
        float speed = cmd.Crouch ? tuning.CrouchSpeed : cmd.Run ? tuning.RunSpeed : tuning.WalkSpeed;
        float deltaTime = 1f / (float)tuning.TickRateHz;
        Vector3 direction = WorldDirection(ClampMagnitude(cmd.Input), cmd.Yaw);
        Vector3 motion = direction * (speed * deltaTime);
        float height = cmd.Crouch ? tuning.CrouchHeight : tuning.StandHeight;
        CapsuleShape shape = new(tuning.CapsuleRadius, height);
        MoveResult result = world.MoveCapsule(state.Position, motion, shape);
        if (!result.Collided)
        {
            return new MovementState(result.Position);
        }
        Vector3 slid = motion - result.Normal * Vector3.Dot(motion, result.Normal);
        MoveResult slidResult = world.MoveCapsule(result.Position, slid, shape);
        return new MovementState(slidResult.Position);
    }

    private static Vector2 ClampMagnitude(Vector2 input)
    {
        float magnitude = input.Length();
        return magnitude > 1f ? input / magnitude : input;
    }

    private static Vector3 WorldDirection(Vector2 input, float yaw)
    {
        float sin = MathF.Sin(yaw);
        float cos = MathF.Cos(yaw);
        Vector3 right = new(cos, 0f, -sin);
        Vector3 forward = new(sin, 0f, cos);
        return right * input.X + forward * input.Y;
    }
}