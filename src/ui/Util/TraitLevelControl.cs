using Godot;
using System;

public partial class TraitLevelControl : PanelContainer
{
    [Export]
    public string Trait = "AttackDamage";

    [Export]
    public string Description = "";

    [Export]
    public int Level = 1;

    public int Cost = 5;

    // TODO Add Level Unlocks

    // going to start with label but this should eventually be its own UI object.
    private FloatingTextContainer floatingTextBox;
    //private Tween openTween = null;
    
    private Tween textTween = null;


    private Label traitLabel;
    private Label levelLabel;
    private Button button;

    private Tween hoverTween;

    public override void _Ready()
    {
        traitLabel = GetNode<Label>("VBoxContainer/Trait");
        levelLabel = GetNode<Label>("VBoxContainer/Level");

        button = GetNode<Button>("VBoxContainer/Buy");
        button.Pressed+=UpdateLevel;

        
        button.Text = $"Buy - {Cost}";

        // Floating Text box with description of ability.
        floatingTextBox = GetNode<FloatingTextContainer>("Description");
        MouseEntered+=floatingTextBox.OpenTextBox;        
        MouseExited+=floatingTextBox.CloseTextBox;
        MouseEntered+=HoverAnimation;
        MouseExited+=HoverAnimationOff;
    }

    public void HoverAnimation()
    {
        if(hoverTween != null)
        {
            hoverTween.Kill();
        }
        hoverTween = CreateTween();
        hoverTween.TweenProperty(this,"offset_transform_scale", Vector2.One * 1.2f, .1f);
    }

    public void HoverAnimationOff()
    {
        if(hoverTween != null)
        {
            hoverTween.Kill();
        }
        hoverTween = CreateTween();
        hoverTween.TweenProperty(this,"offset_transform_scale", Vector2.One, .05f);
    }



    public void UpdateLevel()
    {
        // Send a signal here to increase we need to track max level information somehwere

        // TODO Need to track max Values somehwere.
        TraitsEnum traitAsEnum = ConvertToTraitEnum(Trait);
        if(GameManager.Instance.ScrapTotal < Cost)
        {
            // Floating text for not enough money.
            GD.Print("TOO POOR");
            FloatingText floatingText = new FloatingText();
            floatingText.Text = "Not Enough Scrap!";
            floatingText.Position = new Vector2(0,0);
            AddChild(floatingText);
            return;

        }
        ProjectileModifierUpgrade powerUp = null;
        switch (traitAsEnum)
        {
            case TraitsEnum.AttackDamage:
                EventManager.Instance.EmitSignal(EventManager.SignalName.PlayerStatChange, traitAsEnum.ToString(), 1.0);
                break;
            case TraitsEnum.EnemySlow:
                powerUp = GD.Load<ProjectileModifierUpgrade>("res://src/resources/powerups/ProjectileUpgrades/SlowUpgrade.tres");
                EventManager.Instance.EmitSignal(EventManager.SignalName.ProjectileStrategyAddition, powerUp.AbilityName, powerUp.projectileModifier);
                break;
            case TraitsEnum.Poison:
                powerUp = GD.Load<ProjectileModifierUpgrade>("res://src/resources/powerups/ProjectileUpgrades/PoisonUpgrade.tres");
                EventManager.Instance.EmitSignal(EventManager.SignalName.ProjectileStrategyAddition, powerUp.AbilityName, powerUp.projectileModifier);
                break;
            case TraitsEnum.MaxHealth:
                EventManager.Instance.EmitSignal(EventManager.SignalName.PlayerStatChange, traitAsEnum.ToString(), 10.0);
                break;
            case TraitsEnum.AttackSpeed:
                EventManager.Instance.EmitSignal(EventManager.SignalName.PlayerStatChange, traitAsEnum.ToString(), 0.1);
                break;
            case TraitsEnum.Health:
                EventManager.Instance.EmitSignal(EventManager.SignalName.PlayerStatChange, traitAsEnum.ToString(), 10);
                break;
            case TraitsEnum.XPGain:
                EventManager.Instance.EmitSignal(EventManager.SignalName.GameStatChange, traitAsEnum.ToString(), 1.0);
                break;
            case TraitsEnum.ScrapGain:
                EventManager.Instance.EmitSignal(EventManager.SignalName.GameStatChange, traitAsEnum.ToString(), 1.0);
                break;
            default:
                return;
        }

        
        EventManager.Instance.EmitSignal(EventManager.SignalName.ScrapChange, -Cost);
        if(traitAsEnum != TraitsEnum.Health)
        {            
            Cost*=2;
            button.Text = $"Buy - {Cost}";
        }
        Level++;
        levelLabel.Text =$"Lvl.{Level}";



        // Add Tween /animations here if needed.      
        // POLISH  
    }

    public void Init()
    {        
        traitLabel.Text = Trait;
        levelLabel.Text =$"Lvl.{Level}";
        floatingTextBox.UpdateTextContent(Description);
    }

    public Godot.Collections.Dictionary<string,Variant> Save()
    {
        return new Godot.Collections.Dictionary<string,Variant>()
        {
            {"Trait", Trait},
            {"Level", Level},
            {"Cost", Cost},
            {"Parent", GetParent().GetPath()},
            {"Description", Description},
            //{"ScenePath", SceneFilePath}
        };
    }

    private class TraitLevelInfo
    {
        // Use this or Curve 
        // Or Static Update each time.
        // Increase by Static number prbably
        public TraitLevelInfo()
        {
            
        }
    }

    private enum TraitsEnum
    {
        AttackDamage,
        MaxHealth,
        AttackSpeed,
        Poison,
        EnemySlow,
        Health,
        XPGain,
        ScrapGain,
        DEFAULT
    }

    private TraitsEnum ConvertToTraitEnum(string s)
    {
        return Enum.Parse<TraitsEnum>(s);
    }

    // Todo - Make look prettier in ui
    // Seperate by Capitalization?


}
