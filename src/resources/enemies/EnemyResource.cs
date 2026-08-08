using Godot;
using System;

[GlobalClass]
public partial class EnemyResource : Resource
{
    [Export]
    public float Speed;

    [Export]
    public double XP;

    [Export]
    public double Health;

    [Export]
    public double AttackRange;

    [Export]
    public double AttackDamage;

    [Export]
    public int ScrapAmount = 1;

    // TBD - Droppables, on death effects


    [Export]
    public Texture2D Sprite;

    
}