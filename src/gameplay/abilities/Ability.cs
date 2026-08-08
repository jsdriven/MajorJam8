using Godot;
using System;

// This works as primary skill class for now - should leverage skill resource
// But skill would need to be adjusted for any skill that does not create a projectile.
public partial class Ability : Node
{
    [Export]
    public string AbilityName;
    [Export]
    public double CoooldownTime;

    protected double cooldownCounter = 0;
    protected bool ready = false;

    [Signal]
    public delegate void CooldownTimeChangeEventHandler();

    // This should have a field that can be used to set the input control.
    public override void _Ready()
    {
        EventManager.Instance.AbilityUpgrade+=HandleAbilityUpdate;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!ready)
        {            
            if(cooldownCounter >= CoooldownTime)
            {
                ready = true;
            }
            else
            {
                cooldownCounter++;
            }
        }
    }

    //  Passing the Player in as an argument, will make it easier to apply affects to player in future
    public virtual void ActivateSkill(Player player)
    {
        return;
    }

    public bool IsReady()
    {
        return ready;
    }

    public double CurrentCooldownTime()
    {
        return cooldownCounter;
    }

    public virtual void HandleAbilityUpdate(string abilityName, string propertyUpdate)
    {
        return;
    }


}