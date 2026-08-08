using System;
using Godot;

public partial class UltimateAbility : Ability
{
    [Export]
    public PackedScene Projectile;

    // Max Level is 5
    public int ProjectileAmountLevel = 1; 
    //  Passing the Player in as an argument, will make it easier to apply affects to player in future
    public override void ActivateSkill(Player player)
    {
        // Min 12 - MAx 60
        if (IsReady())
        {            
            SpecialAttack(12*ProjectileAmountLevel,player);
            cooldownCounter = 0; 
            ready = false;
        }
        return;
    }

    // For now we are going to just fire in x directions from the center. 
    private void SpecialAttack(int projTotal ,Player player)
    {
        int degreeSections = 360/projTotal;
        for(int i = 0; i < projTotal; i++)
        {
            Vector2 projAngleVector = new Vector2(Mathf.Cos(Mathf.DegToRad(i*degreeSections)), Mathf.Sin(Mathf.DegToRad(i*degreeSections)));
            AttackPattern projectile = Projectile.Instantiate<AttackPattern>();
            //projectile.Position = projAngleVector.Normalized() * player.aimPoint.Position.Length();

            


            // This needs to get adjusted going forward. 
            player.ProjectileParent.AddChild(projectile);
            //GetTree().Root.AddChild(projectile);
            //AudioManagerSimple.Instance.PlayRandomPitchSound(AudioManagerSimple.SOUNDS.BasicAttack);

            // Need to calculate the global position after.

            projectile.GlobalPosition = player.aimPoint.GlobalPosition;
            // Unecessarry to do this calculation back, can remove the initional vector calculation once confirmed this works.
            projectile.GlobalRotation = projAngleVector.Angle();
        }
    }

    public override void HandleAbilityUpdate(string abilityName, string propertyUpdate)
    {
        if(AbilityName == abilityName)
        {
            string[] propertyUpdateValues = propertyUpdate.Split(":");
            switch (propertyUpdateValues[0].ToLower())
            {
                case "cooldowntime":
                    CoooldownTime -= double.Parse(propertyUpdateValues[1]);
                    EmitSignal(SignalName.CooldownTimeChange);
                    break;
                case "projectileamountlevel":
                    ProjectileAmountLevel += int.Parse(propertyUpdateValues[1]);
                    break;
                default:
                    GD.Print($"{propertyUpdateValues[0]} not found.");
                    break;
            }
        }
        return;
    }
}