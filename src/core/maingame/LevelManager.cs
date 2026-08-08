using Godot;
using System;

public partial class LevelManager : Node2D
{
    [Export]
    public SpawnCoordinator SpawnManager;

    // TODO
    // SpawnRate
    // Spawn Enemy from Random or rate

    // TODO - Create a curve for increase of Spawn rate.
    // TODO - Create a curve for increase of Spawn numbers
    [Export]
    public Curve SpawnRateCurve;
    [Export]
    public Curve SpawnAmountCurve;

    // Spawn Multiplier rate will be handled by game manager.

    public override void _Ready()
    {
        EventManager.Instance.PauseGameplay+=Pause;
        EventManager.Instance.ResumeGameplay+=Resume;
        EventManager.Instance.GameStatChange+=ListenForSpawnRateChange;
        SpawnManager.SpawnAmount = 2;
        SpawnManager.PauseSpawn(false);
    }

    public void Pause()
    {
        GetTree().Paused = true;
    }

    public void Resume()
    {        
        // On Resume - Check against Current level and set spawn rate accordingly. 

        // For now we are going to drive this entirely through the curve, can work on formulas later.
        /*
        double SpawnRateModifier = 1.0;
        double levelChangeModifier = 1.0 - SpawnRateCurve.Sample(((float)GameManager.Instance.Level)/100);
        SpawnManager.SpawnRate *= (levelChangeModifier *SpawnRateModifier);

        
        double spawnAmountModifier = 1.0 + SpawnAmountCurve.Sample((float)GameManager.Instance.Level/100) * 5;
        SpawnManager.SpawnAmount *= spawnAmountModifier;
        */

        if(GameManager.Instance.Level <= 100)
        {
            SpawnManager.SpawnRate = 240 - SpawnRateCurve.Sample((float)GameManager.Instance.Level);
            SpawnManager.SpawnAmount = 3 + SpawnAmountCurve.Sample((float)GameManager.Instance.Level);          
        }

        


        GD.Print($"SpawnRate is {SpawnManager.SpawnRate}");
        GetTree().Paused = false;
    }

    public void ListenForSpawnRateChange(string statName, double valueChange)
    {
        if(statName == "spawnrate")
        {
            SpawnManager.SpawnRate -= SpawnManager.SpawnRate * valueChange;
        }
    }
    

}
