using Godot;
using System;

// Needs to be converted to custom card resource.
public partial class Card : Control
{
    [Export]
    public PowerUpResource powerUpResource;


    public override void _Ready()
    {
        GetNode<Label>("Label").Text = powerUpResource.Description;
        GetNode<ColorRect>("ColorRect").Color = powerUpResource.Color;
    }

    public void SelectCard()
    {
        powerUpResource.TriggerEffectChange();
    }

    

}
