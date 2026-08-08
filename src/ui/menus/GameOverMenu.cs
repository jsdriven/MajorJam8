using Godot;
using System;

public partial class GameOverMenu : Control
{
    private RichTextLabel richTextLabel;
    public override void _Ready()
    {
        GetNode<Button>("%ReturnToMain").Pressed+=ReturnToMain;
        // Tween to fill out Game information
        string s = $"""
            Game Over 
            Level Reached {GameManager.Instance.Level}
            Enemies Destroyed {GameManager.Instance.EnemiesDestroyed}
        """;
        richTextLabel = GetNode<RichTextLabel>("VBoxContainer/Label");
        richTextLabel.VisibleRatio = 0;
        richTextLabel.Text = s;
        Tween t = CreateTween();
        t.TweenProperty(richTextLabel, "visible_ratio",1.0, 3.0).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);

    }

    
    public void ReturnToMain()
    {        
        SceneController.Instance.Remove2DScene();
        GameManager.Instance.Reset();
        //SceneController.Instance.ChangeGuiScene("main_menu");
        SceneController.Instance.ChangeScene("main_menu", GUIScene: true);
    }
}
