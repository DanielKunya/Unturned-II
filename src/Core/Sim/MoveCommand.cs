using System.Numerics;

namespace Core.Sim;

public readonly record struct MoveCommand(Vector2 Input, float Yaw, bool Run, bool Crouch);