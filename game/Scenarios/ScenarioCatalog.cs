using System;

namespace Rescaldo.Scenarios;

public static class ScenarioCatalog
{
    private static readonly (string Name, Func<Scenario> Create)[] Scenarios =
    [
        ("boot", () => new BootScenario()),
    ];

    public static Scenario[] Resolve(string name)
    {
        if (name == "all")
        {
            Scenario[] all = new Scenario[Scenarios.Length];
            for (int i = 0; i < Scenarios.Length; i++)
            {
                all[i] = Scenarios[i].Create();
            }
            return all;
        }
        foreach ((string scenarioName, Func<Scenario> create) in Scenarios)
        {
            if (scenarioName == name)
            {
                return [create()];
            }
        }
        return [];
    }
}