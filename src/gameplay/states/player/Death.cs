using Godot;
using System;

public partial class Death : State
{
    private Player player;
    public override void _Ready()
    {
        player = GetParent().GetParent() as Player;
    }

    public override void Enter()
    {
        GD.Print("GAME OVER");
        player.Visible = false;
        // Play Death Animation here;
        EventManager.Instance.EmitSignal(EventManager.SignalName.GameOver);
    }

}
