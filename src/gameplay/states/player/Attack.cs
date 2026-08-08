using Godot;
using System;

public partial class Attack : State
{
    private Player player;
    public override void _Ready()
    {
        player = GetParent().GetParent() as Player;
    }

    public override void Enter()
    {
        player.Attack();
        player.StartCooldownTimer();
        EmitSignal(SignalName.Transitioned, Name, "IDLE");

    }

    public override void PhysicsUpdate(double delta)
    {
        player.HandleInput();
    }
}
