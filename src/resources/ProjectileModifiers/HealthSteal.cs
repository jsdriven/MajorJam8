using Godot;
using System;

[GlobalClass]
public partial class HealthSteal : ProjectileModifierStrategy
{
    private float healthPercentToSteal = 10;

    // Need to think about the best way to apply this
    // should it update a property on projectile or should it try to apply on hit.
    // IF apply on hit, how would it get the health difference.



    public override void ApplyEffectOnEnemy(BasicEnemy enemy)
    {
        return;
    }

    public void UpdateHealthStealPercentage(float healthStealPercentageChange)
    {
        healthPercentToSteal += healthStealPercentageChange;
    }

}
