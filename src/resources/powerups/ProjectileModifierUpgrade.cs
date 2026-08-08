using Godot;
using System;

[GlobalClass]
public partial class ProjectileModifierUpgrade : PowerUpResource
{
    // Can be ability or attack
    [Export]
    public string AbilityName;

    [Export]
    public ProjectileModifierStrategy projectileModifier;

    public override void TriggerEffectChange()
    {
        EventManager.Instance.EmitSignal(EventManager.SignalName.ProjectileStrategyAddition, AbilityName, projectileModifier);
        return;
    }
}