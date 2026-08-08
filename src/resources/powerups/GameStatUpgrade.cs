using Godot;
using System;

[GlobalClass]
public partial class GameStatUpgrade : PowerUpResource
{
    [Export]
    public string StatName;

    [Export]
    public double ChangeAmount;

    public override void TriggerEffectChange()
    {
        EventManager.Instance.EmitSignal(EventManager.SignalName.GameStatChange, StatName, ChangeAmount);
        return;
    }
}