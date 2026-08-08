using Godot;
using System;
using System.Collections.Generic;

public partial class StatDebug : Control
{
    [Export]
    public Player player;

    private PlayerStats stats;

    private Dictionary<string,Label> statValues;

    [Export]
    private VBoxContainer labelContainer;

    // Need to display stats and link to appropriate update signals
    public override void _Ready()
    {
        statValues = new Dictionary<string, Label>();
       
        InitTracker();


    }

    private void InitTracker()
    {
         stats = player.stats;
        statValues.Add("AttackDamage",new Label());
        statValues["AttackDamage"].Text = $"AttackDamage:{stats.AttackDamage.ToString("F2")}";
        labelContainer.AddChild(statValues["AttackDamage"]);

        statValues.Add("BaseAttackSpeed",new Label());
        statValues["BaseAttackSpeed"].Text = $"BaseAttackSpeed:{stats.BaseAttackSpeed.ToString("F2")}";
        labelContainer.AddChild(statValues["BaseAttackSpeed"]);

        statValues.Add("MaxHealth",new Label());
        statValues["MaxHealth"].Text = $"MaxHealth:{stats.MaxHealth}";
        labelContainer.AddChild(statValues["MaxHealth"]);


        statValues.Add("CurrentHealth",new Label());
        
        statValues["CurrentHealth"].Text = $"CurrentHealth:{stats.CurrentHealth.ToString("F2")}";
        labelContainer.AddChild(statValues["CurrentHealth"]);

        statValues.Add("CurrentXP",new Label());
        
        statValues["CurrentXP"].Text = $"CurrentXP:{stats.CurrentXP.ToString("F2")}";
        labelContainer.AddChild(statValues["CurrentXP"]);

        statValues.Add("MaxXP",new Label());
        
        statValues["MaxXP"].Text = $"MaxXP:{stats.MaxXP.ToString("F2")}";
        labelContainer.AddChild(statValues["MaxXP"]);

        statValues.Add("AttackSpeed",new Label());        
        statValues["AttackSpeed"].Text = $"AttackSpeed:{stats.AttackSpeed.ToString("F2")}";
        labelContainer.AddChild(statValues["AttackSpeed"]);

        statValues.Add("AttackCooldown",new Label());
        
        statValues["AttackCooldown"].Text = $"AttackCooldown:{stats.AttackCooldown.ToString("F2")}";
        labelContainer.AddChild(statValues["AttackCooldown"]);

        stats.StatChanged+=UpdateStatDisplay;
    }

    private void UpdateStatDisplay(string statName, double statChange)
    {
        statValues[statName].Text = $"{statName}:{statChange.ToString("F2")}";
        
    }
}
