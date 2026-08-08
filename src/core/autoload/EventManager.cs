using Godot;

public partial class EventManager : Node
{
    //Example Emit - 
    //EventManager.Instance.EmitSignal(EventManager.SignalName.AddCard,topCard);
    // Example Set up 
    //EventManager.Instance.AddCard += AddCard;

    // Game Manager Signals
    //[Signal]
    //public delegate void GameStateChangeEventHandler(GameState newState);


    public static EventManager Instance { get; private set; }

    [Signal]
    public delegate void EnemyDeathEventHandler(double XP);

    
    [Signal]
    public delegate void ScrapChangeEventHandler(int scrapChange);

    [Signal]
    public delegate void GameOverEventHandler();

    [Signal]
    public delegate void PauseGameplayEventHandler();
    [Signal]
    public delegate void ResumeGameplayEventHandler();
    [Signal]
    public delegate void LevelUpEventHandler();

    [Signal]
    public delegate void StartNextLevelEventHandler();

    [Signal]
    public delegate void GlobalIntUpdateEventHandler(string name, int value);

    [Signal]
    public delegate void PlayerStatChangeEventHandler(string name, double value);

    [Signal]
    public delegate void GameStatChangeEventHandler(string name, double value);

    [Signal]
    public delegate void StatBarUpdateFinishedEventHandler();

    // Note format for property update should be "property:value" and split on :
    [Signal]
    public delegate void AbilityUpgradeEventHandler(string abilityName, string propertyUpdate);

    // Note format for property update should be "property:value" and split on :
    [Signal]
    public delegate void ProjectileStrategyAdditionEventHandler(string target, ProjectileModifierStrategy projectileModifier);

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Instance = this;
    }


}
