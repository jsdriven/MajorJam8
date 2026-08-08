using Godot;
using System;
using System.Numerics;

public partial class StatBar : ProgressBar
{
    [Export]
    public Player player;

    [Export]
    public string CurrentStatName;
    [Export]
    public string MaxStatName;

    // Makes bar start at 0 when max value resets
    [Export]
    private bool ResetValueOnIncrease = false;

    [Export]
    private float updateSpeed = 0.5f;

    //Remove these for now - want to see if We can await a signal.

    /*
    [Export]
    private bool TriggerOnEmpty = false;

    [Export]
    private bool TriggerOnFull = false;
    */

    public override void _Ready()
    {
        player.stats.StatChanged += OnStatChange;
    }

    public void OnStatChange(string statName, double statChange)
    {
        if(statName.ToLower() == CurrentStatName)
        {
            if(updateSpeed > 0.0f)
            {                
                Tween t = GetTree().CreateTween();
                t.TweenProperty(this, "value", statChange, updateSpeed).SetTrans(Tween.TransitionType.Sine);
                t.Finished+=FinishedUIUpdate;
            }
            else
            {
                Value = statChange;
            }
            
                
            //Value = statChange;
        }
        if(statName.ToLower() == MaxStatName)
        {
            if (ResetValueOnIncrease && Value!= 0)
            {
                MinValue = MaxValue;                
            }
            MaxValue = statChange;
        }
    }

    public void FinishedUIUpdate()
    {
        EventManager.Instance.EmitSignal(EventManager.SignalName.StatBarUpdateFinished);
    }

    

}
