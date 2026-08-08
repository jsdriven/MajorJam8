using Godot;
using System;
using System.Numerics;

public partial class AbilityUi : Control
{
    [Export]
    public Ability skillNode;
    private ProgressBar progressBar;

    public override void _Ready()
    {
        progressBar = GetNode<ProgressBar>("ProgressBar");
        progressBar.MaxValue = skillNode.CoooldownTime;
        GetNode<Label>("Label").Text = skillNode.AbilityName;
        skillNode.CooldownTimeChange+=UpdateMaxValue;

    }


    // TBD may need to leverage signals.
    public override void _Process(double delta)
    {
        progressBar.Value = skillNode.CurrentCooldownTime();
        if(progressBar.Value >= progressBar.MaxValue)
        {
            Modulate = new Color(0.5f,1f,0.5f);
        }
        else
        {
            Modulate = new Color(255,255,255);
        }
    }

    private void UpdateMaxValue()
    {
        progressBar.MaxValue = skillNode.CoooldownTime;
        GD.Print($"New cooldown time: {skillNode.CoooldownTime} for {skillNode.AbilityName} ");
    }


}
