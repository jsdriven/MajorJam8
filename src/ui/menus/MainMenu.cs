using Godot;
using System;

public partial class MainMenu : Control
{
    private Button Start;
    private Button Quit;
    private AnimationPlayer animationPlayer;
    public override void _Ready()
    {
        Start = GetNode<Button>("%StartButton");
        Start.Pressed += StartGame;
        Quit = GetNode<Button>("%QuitButton");
        Quit.Pressed += QuitGame;
        animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        animationPlayer.CurrentAnimation = "TitleScreen";
        animationPlayer.Play();

    }

    public void StartGame()
    {
        //SceneController.Instance.Change2DScene("main_game");        
        //SceneController.Instance.RemoveGuiScene();
        SceneController.Instance.ChangeScene("main_game", RemoveOtherTypeScene: true);
    }

    public void QuitGame()
    {
        GetTree().Quit();
    }

}
