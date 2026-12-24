using Rescaldo.Client;
using Rescaldo.Server;

namespace Rescaldo.Scenarios;

public sealed partial class BootScenario : Scenario
{
    public override void _Ready()
    {
        GameServer server = new GameServer();
        AddChild(server);
        GameClient client = new GameClient();
        AddChild(client);
        Finish(server.IsInsideTree() && client.IsInsideTree());
    }
}