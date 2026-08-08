using Godot;
using System;

[GlobalClass]
public partial class EnemySlow : ProjectileModifierStrategy
{
    private float speedModification = 10;

    private float duration = 2.0f;

    public override void ApplyEffectOnEnemy(BasicEnemy enemy)
    {
        // Need to get the current speed from enemy here


        enemy.SetVelocity(-speedModification);

        // TBD May need to do a tween here to revert to normal speed
        // Rever to the initial speed at top.
        // Leverage durationif needed.
        Timer slowTimer = new Timer();        
        slowTimer.WaitTime = duration;
        slowTimer.Timeout+= () => RevertSpeedChange(enemy);
        slowTimer.OneShot = true;
        slowTimer.Autostart = true;
        enemy.AddChild(slowTimer);
        return;
    }

    public override void IncreaseEffect()
    {
        speedModification*=2;
    }

    private void RevertSpeedChange(BasicEnemy enemy)
    {
        enemy.SetVelocity(speedModification);
    }

    public override void ApplyShaderEffect(AttackPattern attack)
    {
        ShaderMaterial material = attack.GetShaderMaterial();
        material.SetShaderParameter("slow_strength", 1 - (speedModification/10 * .05));
    }
}
