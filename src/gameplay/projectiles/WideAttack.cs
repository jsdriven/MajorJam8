using Godot;
using System;


public partial class WideAttack : AttackPattern
{

    public override void OnBodyEntered2D(Node2D body)
    {
        if(body is BasicEnemy)
        {
            ((BasicEnemy)body).TakeDamage(AttackDamage);
            // This should by default only attack one enemy - other power ups can change this.
            //QueueFree();
        }
    }

}
