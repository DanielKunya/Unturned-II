using System.Numerics;
using Core.Sim;

namespace Core.Tests;

public class MovementTests
{
    private static readonly Tuning TestTuning = new(30u, 2.0f, 3.5f, 6.0f, 0.35f, 1.8f, 1.2f);
    private static readonly MoveCommand WalkForward = new(new Vector2(0f, 1f), 0f, false, false);
    private static readonly MoveCommand CrouchForward = new(new Vector2(0f, 1f), 0f, false, true);

    [Fact]
    public void Walk_moves_3_5_m_per_second()
    {
        FakeWorld world = new FakeWorld().AddGround();
        MovementState result = Movement.Step(new MovementState(Vector3.Zero), WalkForward, world, TestTuning);
        Assert.Equal(0f, result.Position.X);
        Assert.Equal(0f, result.Position.Y);
        Assert.Equal(3.5 / 30, (double)result.Position.Z, 5);
    }

    [Fact]
    public void Run_moves_6_m_per_second()
    {
        FakeWorld world = new FakeWorld().AddGround();
        MoveCommand cmd = new(new Vector2(0f, 1f), 0f, true, false);
        MovementState result = Movement.Step(new MovementState(Vector3.Zero), cmd, world, TestTuning);
        Assert.Equal(6.0 / 30, (double)result.Position.Z, 5);
    }

    [Fact]
    public void Crouch_moves_2_m_per_second()
    {
        FakeWorld world = new FakeWorld().AddGround();
        MovementState result = Movement.Step(new MovementState(Vector3.Zero), CrouchForward, world, TestTuning);
        Assert.Equal(2.0 / 30, (double)result.Position.Z, 5);
    }

    [Fact]
    public void Crouch_wins_over_run()
    {
        FakeWorld world = new FakeWorld().AddGround();
        MoveCommand cmd = new(new Vector2(0f, 1f), 0f, true, true);
        MovementState result = Movement.Step(new MovementState(Vector3.Zero), cmd, world, TestTuning);
        Assert.Equal(2.0 / 30, (double)result.Position.Z, 5);
    }

    [Fact]
    public void Diagonal_input_is_normalized()
    {
        FakeWorld world = new FakeWorld().AddGround();
        MoveCommand cmd = new(new Vector2(1f, 1f), 0f, false, false);
        MovementState result = Movement.Step(new MovementState(Vector3.Zero), cmd, world, TestTuning);
        float expected = (float)(3.5 / 30) * MathF.Sqrt(0.5f);
        Assert.Equal((double)expected, (double)result.Position.X, 5);
        Assert.Equal((double)expected, (double)result.Position.Z, 5);
    }

    [Fact]
    public void Yaw_rotates_direction()
    {
        FakeWorld world = new FakeWorld().AddGround();
        MoveCommand cmd = new(new Vector2(0f, 1f), MathF.PI / 2, false, false);
        MovementState result = Movement.Step(new MovementState(Vector3.Zero), cmd, world, TestTuning);
        Assert.Equal(3.5 / 30, (double)result.Position.X, 5);
        Assert.Equal(0, (double)result.Position.Z, 5);
    }

    [Fact]
    public void Zero_input_does_not_move()
    {
        FakeWorld world = new FakeWorld().AddGround();
        MoveCommand cmd = new(Vector2.Zero, 0f, true, false);
        MovementState result = Movement.Step(new MovementState(Vector3.Zero), cmd, world, TestTuning);
        Assert.Equal(Vector3.Zero, result.Position);
    }

    [Fact]
    public void Stance_selects_capsule_height()
    {
        FakeWorld world = new FakeWorld().AddGround();
        Movement.Step(new MovementState(Vector3.Zero), WalkForward, world, TestTuning);
        Assert.Equal(0.35f, world.LastShape.Radius);
        Assert.Equal(1.8f, world.LastShape.Height);
        Movement.Step(new MovementState(Vector3.Zero), CrouchForward, world, TestTuning);
        Assert.Equal(1.2f, world.LastShape.Height);
    }

    [Fact]
    public void Slide_moves_along_wall()
    {
        FakeWorld world = new FakeWorld().AddGround()
            .AddBox(new Vector3(0.45f, 0f, -10f), new Vector3(1.45f, 3f, 10f));
        MoveCommand cmd = new(new Vector2(1f, 1f), 0f, true, false);
        MovementState result = Movement.Step(new MovementState(Vector3.Zero), cmd, world, TestTuning);
        float diagonal = (float)(6.0 / 30) * MathF.Sqrt(0.5f);
        Assert.Equal(0.1, (double)result.Position.X, 4);
        Assert.Equal(0.1 + diagonal, (double)result.Position.Z, 4);
    }

    [Fact]
    public void Head_on_into_wall_stops_at_surface()
    {
        FakeWorld world = new FakeWorld().AddGround()
            .AddBox(new Vector3(-10f, 0f, 0.45f), new Vector3(10f, 3f, 1.45f));
        MoveCommand cmd = new(new Vector2(0f, 1f), 0f, true, false);
        MovementState result = Movement.Step(new MovementState(Vector3.Zero), cmd, world, TestTuning);
        Assert.Equal(0f, result.Position.X);
        Assert.Equal(0.1, (double)result.Position.Z, 4);
    }
}