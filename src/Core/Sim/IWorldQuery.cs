using System.Numerics;

namespace Core.Sim;

public interface IWorldQuery
{
    MoveResult MoveCapsule(Vector3 from, Vector3 motion, CapsuleShape shape);

    bool Raycast(Vector3 from, Vector3 to, RayMask mask, out RayHit hit);
}