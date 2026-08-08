using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

[GlobalClass]
public partial class Poison : ProjectileModifierStrategy
{
    [Export]
    private float poisonDamage = 1;
    
    [Export]
    // Applies poison Damage for x seconds
    private float poisonDuration = 5;    


    public override void ApplyEffectOnEnemy(BasicEnemy enemy)
    {
        PoisonTimer poisonTimer = new PoisonTimer(enemy, poisonDamage, poisonDuration);
        enemy.AddChild(poisonTimer);
        // TODO - FLOATINGTEXT
        return;
    }

    public override void ApplyShaderEffect(AttackPattern attack)
    {
        ShaderMaterial material = attack.GetShaderMaterial();
        material.SetShaderParameter("poison_strength", 1 - (poisonDamage/2 * .05));
    }

    // May need some tweaking
    public override void IncreaseEffect()
    {
        poisonDamage*=2;
    }

}
