using Godot;
using System;

public partial class FloatingText : Node2D
{
    public string Text;

    public float duration = 1.0f;

    public override void _Ready()
    {
        Label label = new Label();
        label.Text = Text;
        label.Set("theme_override_colors/font_color",Colors.Red);
        AddChild(label);
        CreateAnimationTween();
        
    }

    private void CreateAnimationTween()
    {
        Tween tween = CreateTween();
        tween.TweenProperty(this,"position", new Vector2(Position.X+5, Position.Y-40), duration).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
        tween.Finished+=QueueFree;
    }

}
