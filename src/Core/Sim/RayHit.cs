using System.Numerics;

namespace Core.Sim;

public readonly record struct RayHit(Vector3 Position, Vector3 Normal, float Distance);