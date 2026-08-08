using Godot;
using System;

[GlobalClass]
public partial class ProjectileExplosion : ProjectileModifierStrategy
{
    private double explodeRadius = 5.0;
    
    private double explodeDuration = 5.0;
    
    private double explodeDamage = 5.0;

    // This should create an AOE attack when a bullet is destroyed.

    public override void ApplyEffectOnFree(AttackPattern attackPattern)
    {
        return;
    }

}
