using Godot;
using Godot.NativeInterop;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

public partial class Player : CharacterBody2D
{
    [Export]
    public Marker2D aimPoint;

    [Export]
    public PlayerStats stats;
    [Export]
    public Node ProjectileParent;

    private float aimPointStart;

    private double cooldownCounter = 0;

    public bool AttackReady = true;

    // Is this the best place for this ?
    // Todo change to dictionary for each ability.
    private Godot.Collections.Array<ProjectileModifierStrategy> projStrats = [];


    private StateMachine stateMachine;

    public List<Ability> abilities;

    public override void _Ready()
    {
        //Temporrary for testing.
        //ProjectileModifierStrategy tempProjStrat= GD.Load<ProjectileModifierStrategy>("res://src/resources/ProjectileModifiers/enemy_slow_basic.tres");
        
        /*ProjectileModifierStrategy tempProjStrat= GD.Load<ProjectileModifierStrategy>("res://src/resources/ProjectileModifiers/poison_basic.tres");
        projStrats.Add(tempProjStrat);
        GD.Print($"ProjStats {projStrats.Count}");*/


        aimPointStart = aimPoint.Position.X;
        stateMachine = GetNode<StateMachine>("StateMachine");
        stats.HealthDepleted+=HandleHealthDepleted;

        // Event Manager Signals
        EventManager.Instance.EnemyDeath+=EnemyDeathListener;
        EventManager.Instance.StartNextLevel+=OnNewLevel;
        EventManager.Instance.PlayerStatChange+=PlayerStatChanged;
        EventManager.Instance.ProjectileStrategyAddition+=AddProjectileStrat;

        Node skillParent = GetNode<Node>("Abilities");
        abilities = skillParent.GetChildren().OfType<Ability>().ToList();


        
        //stats.InitStats();
        
        Timer t = new Timer();
        t.WaitTime = 1.0;
        t.OneShot= true;
        t.Timeout += stats.InitStats;
        t.Timeout += t.QueueFree;
        AddChild(t);
        t.Start();
    }

    public override void _PhysicsProcess(double delta)
    {
    }

    // SIGNAL LISTENERS
    public void EnemyDeathListener(double XP)
    {
        stats.UpdateXP(XP);
    }

    public void HandleHealthDepleted()
    {
        stateMachine.ChangeState("DEATH");
    }

    public void OnNewLevel()
    {
        stats.IncreaseMaxXP();
    }

    public void AddProjectileStrat(string target, ProjectileModifierStrategy strat)
    {
        // Todo  - will need to filter abilities based on ability or attack on which to add.
        if(target == "basicattack")
        {
            //projStrats.Add(strat);  
            ProjectileModifierStrategy foundStrat = projStrats.FirstOrDefault(listItem => listItem.ProjModifierName == strat.ProjModifierName);
            if(foundStrat == null)
            {
                projStrats.Add(strat);

                // Want to look this up by Modifier Name Instead
            }
            else
            {
                foundStrat.IncreaseEffect();
            } 
        }
    }

    // Use this with Scrap System for now.
    public void AddProjectileStrat(string target, string strat)
    {
        // Todo  - will need to filter abilities based on ability or attack on which to add.
        if(target == "basicattack")
        {
            //projStrats.Add(strat);  
            ProjectileModifierStrategy foundStrat = projStrats.FirstOrDefault(listItem => listItem.ProjModifierName == strat);
            if(foundStrat == null)
            {
                CSharpScript cScript = GD.Load<CSharpScript>($"res://src/resources/ProjectileModifiers/{strat}.cs");
                ProjectileModifierStrategy projMod = (ProjectileModifierStrategy)cScript.New();
                projStrats.Add(projMod);
            }
            else
            {
                foundStrat.IncreaseEffect();
            } 
        }
    }

    public void PlayerStatChanged(string statName, double changeAmount)
    {
        //GD.Print($"StatSelection {statName}:{changeAmount}");
        switch (statName.ToLower())
        {
            case "health":
                stats.UpdateHealth(changeAmount);
                break;
            case "attackdamage":
                stats.AttackDamage+=changeAmount;
                break;
            case "attackspeed":
                stats.AttackSpeed-= stats.AttackSpeed * changeAmount;
                break;
            case "maxhealth":
                stats.MaxHealth+= changeAmount;
                break;
            case "currenthealth":
                stats.CurrentHealth+= changeAmount;
                break;
            default:
                break;
        }
    }




    // Functins

    public void StartCooldownTimer()
    {        
        AttackReady = false;
        cooldownCounter = stats.AttackCooldown;
    }

    public void DecrementCooldown()
    {
        if(cooldownCounter > 0)
        {
            cooldownCounter--;
        }
        if(cooldownCounter <= 0 && !AttackReady)
        {
            AttackReady = true;
        }
    }

    public void HandleInput()
    {
        Vector2 mouseLocation = ToLocal(GetViewport().GetMousePosition());
        //aimPoint.Position = mouseLocation.Normalized() * aimPointStart;

        // Instead we want to rotate the Player object with the mouse first lets fix the Attack issue.
        //LookAt(GetGlobalMousePosition());
        // Above would have worked but needed to adjust manually for rotation
        Rotation = GetGlobalMousePosition().AngleToPoint(Position) + Mathf.DegToRad(180);
    }

    public void Attack()
    {
        PackedScene packedScene = ResourceLoader.Load<PackedScene>("res://src/gameplay/projectiles/basic_attack.tscn");
        var projectile = packedScene.Instantiate<AttackPattern>();
        projectile.AddStrategies(projStrats.ToArray());
        projectile.AttackDamage = stats.AttackDamage;

        // This works now but I feel like this should be able to be done easier.
        // Maybe able to instantiate this using to local ? Then the global position would be updated properly.
        // This also broke the ultimate ability

        ProjectileParent.AddChild(projectile);
        projectile.GlobalPosition = aimPoint.GlobalPosition;
        projectile.GlobalRotation = GlobalRotation;

        AudioManagerSimple.Instance.PlayRandomPitchSound(AudioManagerSimple.SOUNDS.BasicAttack);
    }

    public void TakeDamage(double damage)
    {
        stats.UpdateHealth(-damage);
    }

    

}
