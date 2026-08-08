using Godot;
using System;

[GlobalClass]
public partial class PlayerStats : Resource
{
    [Export]
    public Curve NextLevelCurve;
    
    [Export]
    public double BaseAttackSpeed 
    {
        get
        {
            return baseAttackSpeed;
        }

        set
        {
            baseAttackSpeed = value;        
            EmitSignal(SignalName.StatChanged, nameof(BaseAttackSpeed), baseAttackSpeed);
            EmitSignal(SignalName.StatChanged, nameof(AttackCooldown), AttackCooldown);
        }
    }
    [Export]
    public double AttackDamage
    {
        get
        {
            return attackDamage;
        }

        set
        {
            attackDamage = value;        
            EmitSignal(SignalName.StatChanged, nameof(AttackDamage), attackDamage);
        }
    }
    [Export]
    public double MaxHealth
    {
        get
        {
            return maxHealth;
        }

        set
        {
            double maxHealthChange = value - maxHealth;
            maxHealth = value;        
            EmitSignal(SignalName.StatChanged, nameof(MaxHealth), maxHealth);
            CurrentHealth += maxHealthChange;
        }
    }
    
    
    public double CurrentHealth
    {
        get
        {
            return currentHealth;
        }

        set
        {
            currentHealth = value;        
            EmitSignal(SignalName.StatChanged, nameof(CurrentHealth), currentHealth);
        }
    }

    public double CurrentXP
    {
        get
        {
            return currentXP;
        }

        set
        {
            currentXP = value;        
            EmitSignal(SignalName.StatChanged, nameof(CurrentXP), currentXP);
        }
    }
    
    public double MaxXP
    {
        get
        {
            return maxXP;
        }

        // TODO - Convert this to a private set that does Level lookup before sampling XP Curve.
        set
        {
            maxXP = value;        
            EmitSignal(SignalName.StatChanged, nameof(MaxXP), maxXP);
        }
    }
    public double AttackSpeed
    {
        get
        {
            return attackSpeedModifier;
        }

        set
        {
            attackSpeedModifier = value;        
            EmitSignal(SignalName.StatChanged, nameof(AttackSpeed), attackSpeedModifier);
            EmitSignal(SignalName.StatChanged, nameof(AttackCooldown), AttackCooldown);
        }
    }

    // This Math may need to be re adjusted for the best way to adjust the 60 value without going to low.
    // Or potentially we keep the 60 locked and we start changing the increase amount. TBD
    public double AttackCooldown
    {
        // Note - Attack speed needs to be < 1.0  to start increasing. 
        get{ return BaseAttackSpeed * AttackSpeed;}
    } 

    private double attackDamage;
    
    private double baseAttackSpeed;
    private double maxHealth;
    private double currentHealth;
    private double currentXP = 0;
    private double maxXP = 5;
    private double attackSpeedModifier = 1.0;
    
    [Signal]
    public delegate void HealthDepletedEventHandler();

    [Signal]
    public delegate void StatChangedEventHandler(string statName, double statChange);

    [Signal]
    public delegate void HandleUILimitEventHandler(string statName);

    public void UpdateHealth(double healthChange)
    {
        CurrentHealth+=healthChange;
        if(CurrentHealth <= 0)
        {            
            EmitSignal(SignalName.HealthDepleted);
        }
    }

    public void UpdateXP(double xpChange)
    {
        CurrentXP+=xpChange;
        if(CurrentXP >= MaxXP)
        {
            EventManager.Instance.EmitSignal(EventManager.SignalName.LevelUp);
        }
    }

    public void IncreaseMaxXP()
    {
        MaxXP += NextLevelCurve.Sample(GameManager.Instance.Level);
        // This should get tied to a Curve, but I think this should be controlled in game manager instead of here
        // So this should be updated to take an argument and set to the value based on the curve.
    }

    public void InitStats()
    {
        EmitSignal(SignalName.StatChanged, nameof(MaxXP), MaxXP);
        EmitSignal(SignalName.StatChanged, nameof(MaxHealth), MaxHealth);
        CurrentXP = 0;
        CurrentHealth = MaxHealth;
    }

}