using Godot;
using System;

public partial class SceneController : Node
{
    public static SceneController Instance { get; private set; }

    // For Now this will be normal node since there is only one scene mainly - can give it a parent later.
    [Export]
    public Node2D World2D;

    [Export]
    public Control GUI;

    [Export]
    private Control currentGuiScene;
    [Export]
    private Node2D current2DScene;

    //[Export]
    //private PauseMenu PauseMenu;

    private Control LastFocusedNode;
    private bool PauseSignalSet = false;

    private ColorRect sceneTransitionRect;


    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Instance = this;          
        //PauseMenu.TreeEntered+=HandleClosePauseMenu;
    }

    /*
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionReleased("pause"))
        {
            // For now I am going to handle this in Pause Menu only, but this should eventually move here.
            // This will Require Running the Scene Controller in Always mode - Probably good idea.
            
            // Running into focus issues this is another reason to handle this primarily through SCene Manager.
            // Need to run scene manager in Always process mode. 

            bool checkMainMenuClosed = currentGuiScene != null ? currentGuiScene.Name != "MainMenu" : true;

            if (!PauseMenu.Visible && checkMainMenuClosed)
            {
                // Check here if node has been connect 
                if (!PauseSignalSet)
                {
                    ConnectToPauseSignal();
                    PauseSignalSet = true;
                }
                LastFocusedNode = GetViewport().GuiGetFocusOwner();
                PauseMenu.Visible = true;      
            }
            else
            {
                PauseMenu.Visible = false;                   
            }            
            GetViewport().SetInputAsHandled();
        }
    }

    private void ConnectToPauseSignal()
    {        
        PauseMenu.VisibilityChanged+=HandleClosePauseMenu;
    }

    public void HandleClosePauseMenu()
    {
        if (!PauseMenu.Visible)
        {
            if(LastFocusedNode != null)
            {
                LastFocusedNode.GrabFocus();
                LastFocusedNode = null;
            }
        }
    }*/

    public void ChangeGuiScene(string newScene, bool delete = true, bool keepRunning = false)
    {
        if(currentGuiScene != null)
        {
            if (delete)
            {
                currentGuiScene.QueueFree();
            }
            else if (keepRunning)
            {
                currentGuiScene.Visible = false;
            }
            else
            {
                GUI.RemoveChild(currentGuiScene);
            }
        }
        //PackedScene newSceneInst = GD.Load<PackedScene>(this.GetSceneUID(newScene));
        PackedScene newSceneInst = GD.Load<PackedScene>(this.GetScenePath(newScene));
        Control sceneNode = newSceneInst.Instantiate() as Control;      
        GUI.AddChild(sceneNode,true);
        currentGuiScene = sceneNode;
    }

    public void RemoveGuiScene(bool delete = true, bool keepRunning = false)
    {
        if(currentGuiScene != null)
        {
            if (delete)
            {
                currentGuiScene.QueueFree();
            }
            else if (keepRunning)
            {
                currentGuiScene.Visible = false;
            }
            else
            {
                GUI.RemoveChild(currentGuiScene);
            }
        }
        currentGuiScene = null;
    }

    public void Remove2DScene(bool delete = true, bool keepRunning = false)
    {
        if(current2DScene != null)
        {
            if (delete)
            {
                current2DScene.QueueFree();
            }
            else if (keepRunning)
            {
                current2DScene.Visible = false;
            }
            else
            {
                World2D.RemoveChild(current2DScene);
            }
        }
        current2DScene = null;
    }


    public void Change2DScene(string newScene, bool delete = true, bool keepRunning = false)
    {
        
        if(current2DScene != null)
        {
            if(current2DScene.SceneFilePath == this.GetScenePath(newScene))
            {
                GD.Print($"{current2DScene.SceneFilePath} is already loaded.");
                return;
            
            }

            if (delete)
            {
                current2DScene.QueueFree();
            }
            else if (keepRunning)
            {
                current2DScene.Visible = false;
            }
            else
            {
                World2D.RemoveChild(currentGuiScene);
            }
        }
        PackedScene newSceneInst = GD.Load<PackedScene>(this.GetScenePath(newScene));
        Node2D sceneNode = newSceneInst.Instantiate() as Node2D;      
        World2D.AddChild(sceneNode,true);
        current2DScene = sceneNode;
    }

    public void ChangeScene(string newScene, bool delete = true, bool keepRunning = false, bool GUIScene = false, bool RemoveOtherTypeScene = false)
    {
        if (GUIScene)
        {
            if(sceneTransitionRect == null)
            {
                sceneTransitionRect = GetNode<ColorRect>("%SceneTransition");
            }

            Action OnTweenStepFinished = () => 
                ChangeGuiScene(newScene, delete : delete, keepRunning : keepRunning);
            if (RemoveOtherTypeScene)
            {
                OnTweenStepFinished = () => {
                    Remove2DScene();
                    ChangeGuiScene(newScene, delete : delete, keepRunning : keepRunning);
                };
            }
            Tween transitionTween = CreateTween().SetTrans(Tween.TransitionType.Sine);
            transitionTween.TweenProperty(sceneTransitionRect.Material, "shader_parameter/progress", 1.0, 0.2f);
            transitionTween.TweenCallback(Callable.From(OnTweenStepFinished));
            transitionTween.TweenProperty(sceneTransitionRect.Material, "shader_parameter/progress", 0.0, 0.4f);
        }
        else
        {
            if(sceneTransitionRect == null)
            {
                sceneTransitionRect = GetNode<ColorRect>("%SceneTransition");
            }
            
            Action OnTweenStepFinished = () => Change2DScene(newScene, delete : delete, keepRunning : keepRunning);
            if (RemoveOtherTypeScene)
            {
                OnTweenStepFinished = () => {
                    RemoveGuiScene();
                    Change2DScene(newScene, delete : delete, keepRunning : keepRunning);
                };
            }
            Tween transitionTween = CreateTween().SetTrans(Tween.TransitionType.Sine);
            transitionTween.TweenProperty(sceneTransitionRect.Material, "shader_parameter/progress", 1.0, 0.2f);
            transitionTween.TweenCallback(Callable.From(OnTweenStepFinished));
            transitionTween.TweenProperty(sceneTransitionRect.Material, "shader_parameter/progress", 0.0, 0.4f);
        }
    }


    public string GetSceneUID(string sceneName)
    {
        switch (sceneName.ToLower())
        {
            case "main_game":
                return "uid://dxfmh1tpgpxd5";
            case "level_up_menu":
                //OG levelup
                //return "uid://dwd4kf3k4yx8v";
                return "uid://devss1fcwy0vu";
            case "main_menu":
                return "uid://cyajkpooplyq5";
            case "game_over_menu":
                return "uid://bhh0yrdwkvdq6";

            default:
                GD.Print($"Error {sceneName} not found in map.");
                return null;
            
        }
    }

    public string GetScenePath(string sceneName)
    {
        switch (sceneName.ToLower())
        {
            case "main_game":
                return "res://src/core/maingame/main_game.tscn";
            case "level_up_menu":
                //OG levelup
                //return "res://src/ui/menus/level_up.tscn";
                return "res://src/ui/menus/level_up_v_2.tscn";
            case "main_menu":
                return "res://src/ui/menus/main_menu.tscn";
            case "game_over_menu":
                return "res://src/ui/menus/game_over_menu.tscn";

            default:
                GD.Print($"Error {sceneName} not found in map.");
                return null;
            
        }
    }



    


}
