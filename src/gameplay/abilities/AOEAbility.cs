using Godot;

public partial class AOEAbility: Ability
{
    [Export]
    public PackedScene AOEProjectile;
    public double AreaSize;

    [Export]
    public double Duration;

    //  Passing the Player in as an argument, will make it easier to apply affects to player in future
    public override void ActivateSkill(Player player)
    {
        // For AOE ability it should create an area 2D around a starting point (radius)
        // Then have an animation in that area.
        if (IsReady())
        {            
            BasicAOEAttack projectile = AOEProjectile.Instantiate<BasicAOEAttack>();
            
            projectile.Duration = Duration;
            player.ProjectileParent.AddChild(projectile);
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
                    CoooldownTime -= double.Parse(propertyUpdateValues[1]);                    
                    EmitSignal(SignalName.CooldownTimeChange);
                    break;
                case "duration":
                    Duration += double.Parse(propertyUpdateValues[1]);
                    break;
                case "areasize":
                    AreaSize += double.Parse(propertyUpdateValues[1]);
                    break;
                default:
                    GD.Print($"{propertyUpdateValues[0]} not found.");
                    break;
            }
        }
        return;
    }
}