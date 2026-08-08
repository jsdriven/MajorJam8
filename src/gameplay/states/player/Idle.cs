using Godot;
using System;

public partial class Idle : State
{
    private Player player;
    public override void _Ready()
    {
        player = GetParent().GetParent() as Player;
    }
    public override void PhysicsUpdate(double delta)
    {
        player.DecrementCooldown();
        player.HandleInput();
        if (Input.IsActionPressed("attack") && player.AttackReady)
        {
            //TODO - This is not going to be needed, cooldown should be driven
            //  by a specific flag,
            //  this would only be needed for animations but in our case shouldnt need it. 
            EmitSignal(SignalName.Transitioned, Name, "ATTACK");
        }

        
        // Disabling abilities for now to test out a game entirely driven by upgrading one attack. 

        // Will need one for  each ability and will also need to make 
        // it clear which key is for which slot.
        /*
        if (Input.IsActionPressed("skill1") && player.abilities[0].IsReady())
        {
            //EmitSignal(SignalName.Transitioned, Name, "ATTACK");
            player.abilities[0].ActivateSkill(player);
        }
        if(player.abilities.Count > 1 && Input.IsActionPressed("skill2") && player.abilities[1].IsReady())
        {
            player.abilities[1].ActivateSkill(player);
        }
        if(player.abilities.Count > 2 && Input.IsActionPressed("ultimate") && player.abilities[2].IsReady())
        {
            player.abilities[2].ActivateSkill(player);
        }
        */

    }
}
