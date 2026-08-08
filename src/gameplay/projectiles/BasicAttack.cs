using Godot;
using System;
using System.Runtime.InteropServices.Marshalling;


public partial class BasicAttack : AttackPattern
{
    public override void _Ready()
    {
        base._Ready();
        GetNode<AnimationPlayer>("AnimationPlayer").Play("IDLE");
        if (projectileModifierStrategies != null)
        {
            foreach(ProjectileModifierStrategy strategy in projectileModifierStrategies)
            {
                strategy.ApplyShaderEffect(this);
            }                
        }
        
    }

    public override void OnBodyEntered2D(Node2D body)
    {
        if(body is BasicEnemy)
        {
            if (projectileModifierStrategies != null)
            {
                foreach(ProjectileModifierStrategy strategy in projectileModifierStrategies)
                {
                    //GD.Print($"Apply effect: { strategy.ProjModifierName}");
                    strategy.ApplyEffectOnEnemy((BasicEnemy)body);
                }                
            }
            ((BasicEnemy)body).TakeDamage(AttackDamage);
            // This should by default only attack one enemy - other power ups can change this.
            QueueFree();
        }
    }

}
