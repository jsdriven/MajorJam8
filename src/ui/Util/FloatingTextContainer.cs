using Godot;
using System;

public partial class FloatingTextContainer : PanelContainer
{
    public Label ContentLabel;

    public string Content = "";
    
    private Tween textTween = null;
    
    public override void _Ready()
    {
        // This will get move to another Class in the future. 
        ContentLabel = GetNode<Label>("MarginContainer/Content");
        ContentLabel.Text = Content;
    }

    public void UpdateTextContent(string s)
    {
        Content = s;
        ContentLabel.Text = Content;
    }

    // FLoating Text box animation - should get move after.
    // This will move into a UI utility class later. 
    public void OpenTextBox()
    {
        //GD.Print(textTween);
        if(textTween != null)
        {
            textTween.Kill();
        }
        textTween = CreateTween();
        textTween.SetParallel(true);
        //textTween.TweenProperty(floatingTextBox, "offset_transform_position_ratio", new Vector2 (floatingTextBox.OffsetTransformPivotRatio.X, -5), 0.2f).SetEase(Tween.EaseType.Out);
        textTween.TweenProperty(this, "offset_transform_scale", new Vector2 (1, 1), 0.1f).SetEase(Tween.EaseType.InOut).SetTrans(Tween.TransitionType.Sine);
    }

    public void CloseTextBox()
    {
        //GD.Print(textTween);
        if(textTween != null)
        {
            textTween.Kill();
        }
        textTween = CreateTween();
        textTween.SetParallel(true);
        //textTween.TweenProperty(floatingTextBox, "offset_transform_position_ratio", Vector2.Zero, 0.2f).SetEase(Tween.EaseType.Out);
        textTween.TweenProperty(this, "offset_transform_scale", new Vector2 (0.001f, 1), 0.1f).SetEase(Tween.EaseType.InOut).SetTrans(Tween.TransitionType.Sine);
    }
}
