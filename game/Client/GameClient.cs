using Godot;

namespace Rescaldo.Client;

public sealed partial class GameClient : Node
{
    public override void _Ready()
    {
        GD.Print("Rescaldo client started.");
    }
}