using System;
using Godot;

namespace Rescaldo.Scenarios;

public abstract partial class Scenario : Node
{
    public event Action<bool>? Completed;

    protected void Finish(bool success)
    {
        Completed?.Invoke(success);
    }
}