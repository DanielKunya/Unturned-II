using System.Numerics;
using Core.Sim;

namespace Core.Tests;

public sealed class FakeWorld : IWorldQuery
{
    private const float Epsilon = 1e-6f;
    private static readonly Vector3[] Axes = [Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ];
    private readonly List<Box> _boxes = [];

    public CapsuleShape LastShape { get; private set; }

    public FakeWorld AddGround(float height = 0f)
    {
        _boxes.Add(new Box(
            new Vector3(-1_000_000f, height - 1f, -1_000_000f),
            new Vector3(1_000_000f, height, 1_000_000f)));
        return this;
    }

    public FakeWorld AddBox(Vector3 min, Vector3 max)
    {
        _boxes.Add(new Box(min, max));
        return this;
    }

    public MoveResult MoveCapsule(Vector3 from, Vector3 motion, CapsuleShape shape)
    {
        LastShape = shape;
        Vector3 segmentStart = from + Vector3.UnitY * shape.Radius;
        Vector3 segmentEnd = segmentStart + motion;
        float earliest = 1f;
        Vector3 normal = Vector3.Zero;
        bool collided = false;
        foreach (Box box in _boxes)
        {
            Vector3 bmin = box.Min - Vector3.One * shape.Radius;
            Vector3 bmax = box.Max + Vector3.One * shape.Radius;
            if (SweepSegmentAabb(segmentStart, segmentEnd, bmin, bmax, out float time, out Vector3 hitNormal) && time <= earliest)
            {
                earliest = time;
                normal = hitNormal;
                collided = true;
            }
        }
        return new MoveResult(from + motion * earliest, collided, normal);
    }

    public bool Raycast(Vector3 from, Vector3 to, RayMask mask, out RayHit hit)
    {
        hit = default;
        if ((mask & RayMask.World) == 0)
        {
            return false;
        }
        float earliest = 1f;
        Vector3 normal = Vector3.Zero;
        bool found = false;
        foreach (Box box in _boxes)
        {
            if (SweepSegmentAabb(from, to, box.Min, box.Max, out float time, out Vector3 hitNormal) && time <= earliest)
            {
                earliest = time;
                normal = hitNormal;
                found = true;
            }
        }
        if (!found)
        {
            return false;
        }
        hit = new RayHit(from + (to - from) * earliest, normal, Vector3.Distance(from, to) * earliest);
        return true;
    }

    private static bool SweepSegmentAabb(Vector3 start, Vector3 end, Vector3 bmin, Vector3 bmax, out float time, out Vector3 normal)
    {
        time = 0f;
        normal = Vector3.Zero;
        Vector3 direction = end - start;
        float tMin = float.NegativeInfinity;
        float tMax = float.PositiveInfinity;
        for (int axis = 0; axis < 3; axis++)
        {
            float component = direction[axis];
            if (MathF.Abs(component) < Epsilon)
            {
                float startComponent = start[axis];
                if (startComponent < bmin[axis] || startComponent > bmax[axis])
                {
                    return false;
                }
                continue;
            }
            float inverse = 1f / component;
            float t0 = (bmin[axis] - start[axis]) * inverse;
            float t1 = (bmax[axis] - start[axis]) * inverse;
            if (t0 > t1)
            {
                (t0, t1) = (t1, t0);
            }
            if (t0 > tMin)
            {
                tMin = t0;
                normal = component > 0 ? -Axes[axis] : Axes[axis];
            }
            tMax = MathF.Min(tMax, t1);
            if (tMin > tMax)
            {
                return false;
            }
        }
        if (tMin < 0f || tMin > 1f)
        {
            return false;
        }
        time = tMin;
        return true;
    }

    private readonly record struct Box(Vector3 Min, Vector3 Max);
}