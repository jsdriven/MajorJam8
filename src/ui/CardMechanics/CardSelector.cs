using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class CardSelector : Control
{
    private List<Card> cards;

    private int currentIndex = 0;
    public bool spinning = false;

    [Export]
    public Button SpinButton;
    [Export]
    public Button ContinueButton;

    [Export]
    public PowerUpResource[] powerUpOptions;

    private Card selectedCard = null;
    public override void _Ready()
    {
        //cards = GetChildren().OfType<Card>().ToArray(); 
        CreateCardsFromOptions();
        SpinButton.Pressed+=SpinToSelect;
        ContinueButton.Pressed+=Continue;
        //ContinueButton.Visible = false;
    }

    public void CreateCardsFromOptions()
    {
        cards = new List<Card>();
        if(powerUpOptions != null)
        {
            foreach(PowerUpResource powerUp in powerUpOptions)
            {
                PackedScene newCardControl = GD.Load<PackedScene>("res://src/ui/card.tscn");
                var newCard = newCardControl.Instantiate() as Card;
                newCard.powerUpResource = powerUp;
                cards.Add(newCard);
                AddChild(newCard);
            }
        }
    }

    private void ChangeCard(int index)
    {
        cards[currentIndex].Visible = false;
        cards[index].Visible = true;
        currentIndex = index;
        
        AudioManagerSimple.Instance.PlayRandomPitchSound(AudioManagerSimple.SOUNDS.Click);
    }

    private void SelectionComplete()
    {
        AudioManagerSimple.Instance.PlayRandomPitchSound(AudioManagerSimple.SOUNDS.CardSelected);
    }

    //TODO - Need to pull list of cards to be used as choices so they can be filtered, adjusted or edited. 
    private void LoadCardChoices()
    {
        
    }

    private void SpinToSelect()
    {
        if (!spinning)
        {
            spinning = true;
            int selection = (int)(GD.Randi() % cards.Count);
            //selection = 8;
            selectedCard = cards[selection];
            GD.Print($"Card to be selected: {selection}");
            Tween t = CreateTween();
            // Tweens need to be changed to offset transforms instead 
            t.TweenMethod(Callable.From<int>(ChangeCard),cards.Count-1,0,0.3f);        
            t.TweenMethod(Callable.From<int>(ChangeCard),0,cards.Count-1,0.3f);             
            t.TweenMethod(Callable.From<int>(ChangeCard),cards.Count-1,0,0.3f); 
            t.TweenMethod(Callable.From<int>(ChangeCard),0,cards.Count-1,0.3f);        
            t.TweenMethod(Callable.From<int>(ChangeCard),cards.Count-1,0,0.3f);  
            //Might need to tie this into the tween function in order to better sync sound
            t.TweenMethod(Callable.From<int>(ChangeCard),0,selection,.3f).SetEase(Tween.EaseType.Out);      
            t.Finished+=SelectionComplete; 
            t.SetParallel(true);
            t.TweenProperty(cards[selection], "offset_transform_scale", Vector2.One * (float)1.25, .25f).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.InOut);
            //t.TweenProperty(cards[selection], "offset_transform_rotation", 25,0.25f).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.InOut);
            
            t.Chain();
            t.TweenProperty(cards[selection], "offset_transform_scale", Vector2.One * 1, .25f).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.InOut);
            //t.TweenProperty(cards[selection], "offset_transform_rotation", 0,0.25f).SetTrans(Tween.TransitionType.Bounce).SetEase(Tween.EaseType.InOut);
            spinning = false;

            //SpinButton.Visible = false;
            //ContinueButton.Visible=true;
        }
    }

    public void Continue()
    {
        if(selectedCard != null)
        {            
            selectedCard.SelectCard();
            //EventManager.Instance.EmitSignal(EventManager.SignalName.StartNextLevel);
        }
    }
}