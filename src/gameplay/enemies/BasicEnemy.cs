using Godot;
using System;

public partial class BasicEnemy : CharacterBody2D
{

    // Might be better to do Area2d here TBD
    // These should eventally use custom resource to define.
    public double health;

    public Vector2 TargetLocation;

    private Area2D attackArea;

    [Export]
    public EnemyResource enemyResource;

    [Export]
    private ProgressBar healthBar;

    private float currentSpeed;

    private AnimationPlayer animationPlayer;

    public override void _Ready()
    {
        currentSpeed = enemyResource.Speed;
        animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        animationPlayer.AnimationFinished+=HandleAnimationFinished;
        Velocity = Position.DirectionTo(TargetLocation).Normalized() * currentSpeed;
        attackArea = GetNode<Area2D>("AttackArea");
        attackArea.BodyEntered+=OnBodyEnteredAttackArea;
        healthBar.MaxValue = enemyResource.Health;
        health = enemyResource.Health;
        healthBar.Value = health;

        ModifyBasedOnStats();
        
    }

    public void SetVelocity(float speedChange = 0)
    {        
        var baseMovement = Velocity/currentSpeed;
        currentSpeed += speedChange;
        currentSpeed = Mathf.Clamp(currentSpeed, -10f, 200f);
        Velocity = baseMovement * (currentSpeed);
    }

    public override void _PhysicsProcess(double delta)
    {
        // Will need to update this to use AREA 2d defaults.
        MoveAndSlide();
    }

    private void UpdateHealthBar()
    {
        healthBar.Value = health;
    }

    // This Should return XP when enemy is destroyed.
    public void TakeDamage(double damage, bool XPGain = true)
    {
        health -= damage;
        UpdateHealthBar();
        if(health <= 0)
        {            
            Velocity = Vector2.Zero;
            CollisionPolygon2D collisionShape = GetNode<CollisionPolygon2D>("CollisionShape2D");    
            collisionShape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
            if(XPGain){
                EventManager.Instance.EmitSignal(EventManager.SignalName.EnemyDeath, enemyResource.XP * GameManager.Instance.XPModifier);
                EventManager.Instance.EmitSignal(EventManager.SignalName.ScrapChange, enemyResource.ScrapAmount * GameManager.Instance.ScrapModifier);
                // Create floating text here - Maybe?? 
            }
                        
            AudioManagerSimple.Instance.PlayRandomPitchSound(AudioManagerSimple.SOUNDS.BasicEnemyDeath, simulPlay: true);
            
            
            animationPlayer.Play("Destroy");

            //QueueFree();
        }
        else
        {            
            AudioManagerSimple.Instance.PlayRandomPitchSound(AudioManagerSimple.SOUNDS.EnemyHurt, simulPlay: true);
        }
    }

    public void OnBodyEnteredAttackArea(Node2D body)
    {
        if(body is Player)
        {
            (body as Player).TakeDamage(enemyResource.AttackDamage);
            TakeDamage(100000, false);
        }
    }

    public void HandleAnimationFinished(StringName animName)
    {
        if(animName == "Destroy")
        {
            QueueFree();
        }
    }

    private void ModifyBasedOnStats()
    {
        // This calculates the diffrence of resource values to their original.
        double healthValue = enemyResource.Health / 1;
        double speedValue = enemyResource.Speed / 50;
        double attackValue = enemyResource.AttackDamage / 1;

        // This is dumb but its how Im doing it for now
        if(healthValue > speedValue && healthValue > attackValue)
        {
            // Change Green level Modulate
            double modulatorValue = healthValue/(healthValue+speedValue+attackValue);
            Modulate = new Color(Modulate.R * (float)(1.0 - modulatorValue), Modulate.G, Modulate.B * (float)(1.0 - modulatorValue));
        }

        if(attackValue > speedValue && attackValue > healthValue)
        {
            // Change Red level Modulate
            double modulatorValue = attackValue/(healthValue+speedValue+attackValue);
            Modulate = new Color(Modulate.R , Modulate.G * (float)(1.0 - modulatorValue), Modulate.B * (float)(1.0 - modulatorValue));
        }

        if(speedValue > healthValue && speedValue > attackValue)
        {
            // Change Blue level Modulate
            double modulatorValue = speedValue/(healthValue+speedValue+attackValue);
            Modulate = new Color(Modulate.R * (float)(1.0 - modulatorValue), Modulate.G * (float)(1.0 - modulatorValue), Modulate.B );
        }
    }

    
}
