using Godot;
using System;

[GlobalClass]
public partial class AbilityUpgrade : PowerUpResource
{
    [Export]
    public string AbilityName;

    [Export]
    public string PropertyChangeString;

    public override void TriggerEffectChange()
    {
        EventManager.Instance.EmitSignal(EventManager.SignalName.AbilityUpgrade, AbilityName, PropertyChangeString);
        return;
    }
}