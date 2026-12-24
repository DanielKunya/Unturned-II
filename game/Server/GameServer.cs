using Godot;

namespace Rescaldo.Server;

public sealed partial class GameServer : Node
{
    public override void _Ready()
    {
        GD.Print("Rescaldo server started.");
    }
}