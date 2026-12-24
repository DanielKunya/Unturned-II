using System;
using System.Threading.Tasks;
using Godot;
using Rescaldo.Client;
using Rescaldo.Scenarios;
using Rescaldo.Server;

namespace Rescaldo.Boot;

public partial class Boot : Node
{
    private const string ScenarioArgPrefix = "--scenario=";
    private const double ScenarioTimeoutSeconds = 60.0;

    public override void _Ready()
    {
        string[] args = OS.GetCmdlineUserArgs();
        string? scenarioName = FindScenarioName(args);
        if (scenarioName is not null)
        {
            RunScenario(scenarioName);
            return;
        }
        if (args.Contains("--server"))
        {
            AddChild(new GameServer());
            return;
        }
        if (args.Contains("--client"))
        {
            AddChild(new GameClient());
            return;
        }
        GetTree().Quit(0);
    }

    private static string? FindScenarioName(string[] args)
    {
        foreach (string arg in args)
        {
            if (arg.StartsWith(ScenarioArgPrefix, StringComparison.Ordinal))
            {
                return arg[ScenarioArgPrefix.Length..];
            }
        }
        return null;
    }

    private async void RunScenario(string name)
    {
        Scenario[] scenarios = ScenarioCatalog.Resolve(name);
        if (scenarios.Length == 0)
        {
            GD.PrintErr($"Unknown scenario: {name}");
            GetTree().Quit(1);
            return;
        }
        foreach (Scenario scenario in scenarios)
        {
            bool success = await RunOneScenario(scenario);
            GD.Print($"Scenario {scenario.GetType().Name}: {(success ? "passed" : "failed")}");
            if (!success)
            {
                GetTree().Quit(1);
                return;
            }
        }
        GetTree().Quit(0);
    }

    private async Task<bool> RunOneScenario(Scenario scenario)
    {
        bool completed = false;
        bool success = false;
        scenario.Completed += result =>
        {
            completed = true;
            success = result;
        };
        try
        {
            AddChild(scenario);
        }
        catch (Exception exception)
        {
            GD.PrintErr($"Scenario {scenario.GetType().Name} threw: {exception.Message}");
            return false;
        }
        if (completed)
        {
            return success;
        }
        bool timedOut = false;
        GetTree().CreateTimer(ScenarioTimeoutSeconds).Timeout += () => timedOut = true;
        while (!completed && !timedOut)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        return completed && success;
    }
}