using System.Numerics;

namespace Core.Sim;

public readonly record struct MoveResult(Vector3 Position, bool Collided, Vector3 Normal);