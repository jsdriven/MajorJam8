using Godot;
using System;

public partial class LevelUp : Control
{
    public Button Continue;
    
    [Export]
    public CardSelector[] cardSelectors;

    public override void _Ready()
    {
        Continue = GetNode<Button>("%Continue");
        Continue.Pressed += NextLevel;
        foreach(CardSelector cardSel in cardSelectors)
        {
            //cardSel.SpinButton.Pressed+=HandleSpinPressed;
            cardSel.SpinButton.Pressed+= () => HandleSpinPressed(cardSel);
        }
    }

    // The way I am doing this is pretty dumb but it works for now. Can move on and adjust later.
    
    private void HandleSpinPressed(CardSelector pressedSelector)
    {
        
        GetNode<HBoxContainer>("VBoxContainer/HBoxContainer").RemoveThemeConstantOverride("seperation");
        foreach(CardSelector cardSel in cardSelectors)
        {
            if(cardSel != pressedSelector)
            {
                (cardSel.GetParent() as VBoxContainer).Visible = false;
            }
            cardSel.SpinButton.Visible = false;
        }
        Continue.Visible= true;
    }

    public void NextLevel()
    {
        // Not bothering with this here for now - this is currently managed in card selector although that may not be the best case going forward.
        
        EventManager.Instance.EmitSignal(EventManager.SignalName.StartNextLevel);
    }

}
