using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class SpawnCoordinator : Node2D
{
    private List<Spawner> spawners;

    [Export]
    public Vector2 PlayerPos;

    [Export]
    public Curve EnemyStrengthCurve;

    public double SpawnRate = 240;

    public double SpawnAmount = 1.0;
    private double spawnStepCounter = 0;

    private bool spawnPaused = true;


    public override void _Ready()
    {
        spawners = new List<Spawner>();
        foreach(Node n in GetChildren())
        {
            if(n is Spawner)
            {
                var nextSpawner = n as Spawner;
                nextSpawner.PlayerPos = PlayerPos;
                spawners.Add(n as Spawner);

            }
        }
        GD.Print($"Found {spawners.Count} spawners");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!spawnPaused)
        {
            spawnStepCounter++;
            if(spawnStepCounter > SpawnRate)
            {
                Spawn();
                spawnStepCounter = 0;
            }            
        }
    }

    public void PauseSpawn(bool spawnState = true)
    {
        spawnPaused = spawnState;
    }

    public void Spawn()
    {
        for(int i=0; i<SpawnAmount; i++)
        {   
            double spawnvariance = GD.RandRange(0.0, 0.5);
            if(spawnvariance > 0.1)
            {                
                Timer t = new Timer();
                t.WaitTime = spawnvariance;
                t.OneShot= true;
                t.Timeout += SpawnEnemies;
                t.Timeout += t.QueueFree;
                AddChild(t);
                t.Start();
            }
            else
            {
                SpawnEnemies();
            }
        }
    }

    // Later this will specify enemy sources.
    public void SpawnEnemies()
    {               
        var random = (int)(GD.Randi() % spawners.Count);
        var spawnerSelection = spawners[(random)];
        double varianceChance = EnemyStrengthCurve.Sample(GameManager.Instance.Level);
        double randomDouble = GD.RandRange(0.0, 100.00);
        if(randomDouble <= varianceChance+5)
        {            
            spawnerSelection.Spawn(EnemyStrengthCurve.Sample(GameManager.Instance.Level));            
        }
        else
        {
            spawnerSelection.Spawn(0.0f);
        }
    }


}
