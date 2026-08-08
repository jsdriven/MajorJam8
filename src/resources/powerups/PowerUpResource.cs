using Godot;
using System;

[GlobalClass]
public partial class PowerUpResource : Resource
{
    [Export] 
    public string Description;
    [Export]
    public string Title;

    [Export]
    public Texture2D Sprite;

    [Export]
    public Color Color = Colors.MistyRose;

    // Emits Signal when card selected to increase stat.
    public virtual void TriggerEffectChange()
    {
        return;
    }

}
