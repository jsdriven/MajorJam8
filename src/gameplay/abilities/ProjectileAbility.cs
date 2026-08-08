using System;
using Godot;

public partial class ProjectileAbility: Ability
{
    [Export]
    public PackedScene Projectile;

    //  Passing the Player in as an argument, will make it easier to apply affects to player in future
    public override void ActivateSkill(Player player)
    {
        if (IsReady())
        {            
            AttackPattern projectile = Projectile.Instantiate<AttackPattern>();
            //projectile.Position = player.aimPoint.Position;
            player.ProjectileParent.AddChild(projectile);

            //Set Global Position after instantiation            
            projectile.GlobalPosition = player.aimPoint.GlobalPosition;
            projectile.GlobalRotation = player.GlobalRotation;

            //AudioManagerSimple.Instance.PlayRandomPitchSound(AudioManagerSimple.SOUNDS.BasicAttack);

            cooldownCounter = 0; 
            ready = false;

        }
        return;
    }

    public override void HandleAbilityUpdate(string abilityName, string propertyUpdate)
    {
        if(AbilityName == abilityName)
        {
            string[] propertyUpdateValues = propertyUpdate.Split(":");
            switch (propertyUpdateValues[0].ToLower())
            {
                case "cooldowntime":
                    CoooldownTime -= Double.Parse(propertyUpdateValues[1]);                    
                    EmitSignal(SignalName.CooldownTimeChange);
                    break;
                default:
                    GD.Print($"{propertyUpdateValues[0]} not found.");
                    break;
            }
        }
        return;
    }
}