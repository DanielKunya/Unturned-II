using System.Numerics;
using Core.Sim;

namespace Core.Tests;

public class FakeWorldTests
{
    private static readonly CapsuleShape Shape = new(0.5f, 2f);

    [Fact]
    public void Move_capsule_in_open_space_moves_full_distance()
    {
        FakeWorld world = new();
        MoveResult result = world.MoveCapsule(Vector3.Zero, new Vector3(3f, 0f, 4f), Shape);
        Assert.Equal(new Vector3(3f, 0f, 4f), result.Position);
        Assert.False(result.Collided);
        Assert.Equal(Vector3.Zero, result.Normal);
    }

    [Fact]
    public void Move_capsule_falls_onto_ground()
    {
        FakeWorld world = new FakeWorld().AddGround();
        MoveResult result = world.MoveCapsule(new Vector3(0f, 2f, 0f), new Vector3(0f, -8f, 0f), Shape);
        Assert.Equal(new Vector3(0f, 0f, 0f), result.Position);
        Assert.True(result.Collided);
        Assert.Equal(Vector3.UnitY, result.Normal);
    }

    [Fact]
    public void Move_capsule_resting_on_ground_reports_collision()
    {
        FakeWorld world = new FakeWorld().AddGround();
        MoveResult result = world.MoveCapsule(Vector3.Zero, new Vector3(0f, -8f, 0f), Shape);
        Assert.Equal(Vector3.Zero, result.Position);
        Assert.True(result.Collided);
        Assert.Equal(Vector3.UnitY, result.Normal);
    }

    [Fact]
    public void Move_capsule_head_on_into_wall_stops_at_surface()
    {
        FakeWorld world = new FakeWorld()
            .AddGround()
            .AddBox(new Vector3(4.5f, 0f, -10f), new Vector3(5.5f, 3f, 10f));
        MoveResult result = world.MoveCapsule(Vector3.Zero, new Vector3(8f, 0f, 0f), Shape);
        Assert.Equal(new Vector3(4f, 0f, 0f), result.Position);
        Assert.True(result.Collided);
        Assert.Equal(new Vector3(-1f, 0f, 0f), result.Normal);
    }

    [Fact]
    public void Move_capsule_diagonal_into_wall_clamps_at_wall()
    {
        FakeWorld world = new FakeWorld()
            .AddGround()
            .AddBox(new Vector3(4.5f, 0f, -10f), new Vector3(5.5f, 3f, 10f));
        MoveResult result = world.MoveCapsule(Vector3.Zero, new Vector3(8f, 0f, 8f), Shape);
        Assert.Equal(new Vector3(4f, 0f, 4f), result.Position);
        Assert.True(result.Collided);
        Assert.Equal(new Vector3(-1f, 0f, 0f), result.Normal);
    }

    [Fact]
    public void Move_capsule_alongside_wall_does_not_collide()
    {
        FakeWorld world = new FakeWorld()
            .AddGround()
            .AddBox(new Vector3(4.5f, 0f, -10f), new Vector3(5.5f, 3f, 10f));
        MoveResult result = world.MoveCapsule(Vector3.Zero, new Vector3(0f, 0f, 8f), Shape);
        Assert.Equal(new Vector3(0f, 0f, 8f), result.Position);
        Assert.False(result.Collided);
    }

    [Fact]
    public void Raycast_hits_wall_with_position_normal_and_distance()
    {
        FakeWorld world = new FakeWorld().AddBox(new Vector3(4f, 0f, -10f), new Vector3(5f, 3f, 10f));
        bool hit = world.Raycast(new Vector3(0f, 1f, 0f), new Vector3(8f, 1f, 0f), RayMask.World, out RayHit result);
        Assert.True(hit);
        Assert.Equal(new Vector3(4f, 1f, 0f), result.Position);
        Assert.Equal(new Vector3(-1f, 0f, 0f), result.Normal);
        Assert.Equal(4f, result.Distance);
    }

    [Fact]
    public void Raycast_over_wall_misses()
    {
        FakeWorld world = new FakeWorld().AddBox(new Vector3(4f, 0f, -10f), new Vector3(5f, 3f, 10f));
        bool hit = world.Raycast(new Vector3(0f, 5f, 0f), new Vector3(8f, 5f, 0f), RayMask.World, out RayHit result);
        Assert.False(hit);
        Assert.Equal(default(RayHit), result);
    }

    [Fact]
    public void Raycast_with_none_mask_ignores_walls()
    {
        FakeWorld world = new FakeWorld().AddBox(new Vector3(4f, 0f, -10f), new Vector3(5f, 3f, 10f));
        bool hit = world.Raycast(new Vector3(0f, 1f, 0f), new Vector3(8f, 1f, 0f), RayMask.None, out _);
        Assert.False(hit);
    }
}