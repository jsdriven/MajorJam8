using Godot;
using System;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    public int Level = 1;

    public readonly int LastLevel = 25;

    // Game Stats - Should find best way to manage these.
    public double SpawnRateModifier = 1.0;

    public double XPModifier = 1.0;

    public double ScrapModifier = 1.0;

    public int ScrapTotal = 0;

    public int EnemiesDestroyed = 0;

    //Need to add an XP Curve for Level Management


    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Instance = this;
        EventManager.Instance.LevelUp+=LevelUp;
        EventManager.Instance.StartNextLevel+=StartNextLevel;
        EventManager.Instance.GameStatChange+=HandleGameStatChange;
        EventManager.Instance.GameOver+=GameOver;
        EventManager.Instance.ScrapChange+=OnScrapChanged;
        Reset();
        
    }

    public void OnScrapChanged(int scrapChange)
    {
        ScrapTotal+=scrapChange;
        EventManager.Instance.EmitSignal(EventManager.SignalName.GlobalIntUpdate, "ScrapTotal", ScrapTotal);
        // Tying Enemy Death into this
        if(scrapChange > 0)
        {
            EnemiesDestroyed++;            
        }
    }

    public void StartNextLevel()
    {
        GD.Print("START NEXT LEVEL");
        Level++;
        EventManager.Instance.EmitSignal(EventManager.SignalName.GlobalIntUpdate, "level", Level);
        //SceneController.Instance.RemoveGuiScene();        
        SceneController.Instance.ChangeScene("main_game", RemoveOtherTypeScene: true);
        EventManager.Instance.EmitSignal(EventManager.SignalName.ResumeGameplay);
    }

    public async void LevelUp()
    {
        await ToSignal(EventManager.Instance, EventManager.SignalName.StatBarUpdateFinished);
        if(Level >= LastLevel)
        {
            // This should take bool for win vs lose.
            GameOver();
        }
        else
        {
            EventManager.Instance.EmitSignal(EventManager.SignalName.PauseGameplay);
            //SceneController.Instance.ChangeGuiScene("level_up_menu");         
            SceneController.Instance.ChangeScene("level_up_menu", GUIScene: true);
        }
        
    }

    public void ResetTraitData()
    {
        // Need to use user because res is read only in export.
        using var traitSaveFile = FileAccess.Open("user://TraitLevels.data", FileAccess.ModeFlags.Write);
        
        using var traitStartFile = FileAccess.Open("res://src/SaveData/TraitLevelsStart.data", FileAccess.ModeFlags.Read);

        string s = traitStartFile.GetAsText();

        traitSaveFile.StoreString(s);
    }

    public void HandleGameStatChange(string statName, double value)
    {
        switch (statName.ToLower())
        {
            case "xpgain":
                XPModifier+=value;
                break;
            case "scrapgain":
                ScrapModifier+=value;
                break;
            default:
                break;
        }
    }

    public void GameOver()
    {        
        EventManager.Instance.EmitSignal(EventManager.SignalName.PauseGameplay);
        //SceneController.Instance.ChangeGuiScene("game_over_menu");
        SceneController.Instance.ChangeScene("game_over_menu", GUIScene: true);
    }

    public void Reset()
    {
        Level = 1;
        SpawnRateModifier = 1.0;
        ScrapTotal = 0;
        EnemiesDestroyed = 0;
        ResetTraitData();
        EventManager.Instance.EmitSignal(EventManager.SignalName.ResumeGameplay);
    }
}
