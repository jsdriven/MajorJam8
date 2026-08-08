using Godot;
using System;

public partial class Spawner : Node2D
{
    [Export]
    public PackedScene enemyScene;

    [Export]
    public Marker2D SpawnPos;

    [Export]
    public Vector2 PlayerPos;

    public override void _Ready()
    {
        base._Ready();
    }

    public void Spawn(double strengthModifier = 0.0)
    {
        double healthModifier = 0.0;
        double attackModifier = 0.0;
        double speedModifier = 0.0;

        if(strengthModifier > 1.0)
        {
            healthModifier = GD.RandRange(0.0,strengthModifier);
            attackModifier = GD.RandRange(0.0,strengthModifier);
            speedModifier = GD.RandRange(0.0,strengthModifier);
        }
        var enemy = enemyScene.Instantiate() as BasicEnemy;
        enemy.TargetLocation = PlayerPos;
        var XVariance = GD.RandRange(-1 * GetViewport().GetVisibleRect().Size.X/2, GetViewport().GetVisibleRect().Size.X/2);
        var YVariance = GD.RandRange(-1 * GetViewport().GetVisibleRect().Size.Y/2, GetViewport().GetVisibleRect().Size.Y/2);
        var xVal = (float)(SpawnPos.GlobalPosition.X > GetViewport().GetVisibleRect().Size.X || SpawnPos.GlobalPosition.X < 0 ? SpawnPos.GlobalPosition.X : SpawnPos.GlobalPosition.X + XVariance);
        var yVal = (float)(SpawnPos.GlobalPosition.Y > GetViewport().GetVisibleRect().Size.Y || SpawnPos.GlobalPosition.Y < 0 ? SpawnPos.GlobalPosition.Y : SpawnPos.GlobalPosition.Y + YVariance);
        Vector2 randomizedSpawnPosition = new Vector2(xVal,yVal);
        //enemy.Position = SpawnPos.GlobalPosition;
        enemy.Position = randomizedSpawnPosition;
        enemy.enemyResource.AttackDamage += attackModifier;
        enemy.enemyResource.Health += healthModifier;
        enemy.enemyResource.Speed += (float)speedModifier;
        // Need to change this adjust to local
        GetTree().Root.AddChild(enemy);
        enemy.Reparent(this,true);
    }

}
