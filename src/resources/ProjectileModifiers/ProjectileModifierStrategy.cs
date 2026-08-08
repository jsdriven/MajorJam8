using Godot;
using System;

[GlobalClass]
public partial class ProjectileModifierStrategy : Resource
{
    [Export]
    public string ProjModifierName;

    public virtual void ApplyEffect(AttackPattern attackPattern)
    {
        return;
    }

    public virtual void ApplyEffectOnFree(AttackPattern attackPattern)
    {
        return;
    }

    public virtual void ApplyEffectOnEnemy(BasicEnemy enemy)
    {
        return;
    }

    public virtual void IncreaseEffect()
    {
        return;
    }

    public virtual void ApplyShaderEffect(AttackPattern attack)
    {
        return;
    }

    public override string ToString()
    {
        return base.ToString();
    }
}
