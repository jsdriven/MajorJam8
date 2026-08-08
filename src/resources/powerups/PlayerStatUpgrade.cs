using Godot;
using System;

[GlobalClass]
public partial class PlayerStatUpgrade : PowerUpResource
{
    [Export]
    public string StatName;

    [Export]
    public double ChangeAmount;

    public override void TriggerEffectChange()
    {
        EventManager.Instance.EmitSignal(EventManager.SignalName.PlayerStatChange, StatName, ChangeAmount);
        return;
    }
}