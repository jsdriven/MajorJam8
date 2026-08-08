using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// NOTE: This is good for Card fanning for instance where we need a Hand of Cards. For this we should just use a wheel or change the Sprite
// Rotating between sprites probably makes the most sense - easiest to implement if we have a library of sprites already.


public partial class CardFanning : Control
{
    // USed for X position
    [Export]
    public Curve curve;

    // Used for Y position and ZIndex
    [Export]
    public Curve StaggeredCurve;


    public override void _Ready()
    {
        Card[] cards = GetChildren().OfType<Card>().ToArray();
        GD.Print($"Cards {cards.Count()}");
        Dictionary<Card,Vector2> cardPosMap = new Dictionary<Card, Vector2>();
        for(int i = 0; i< cards.Count(); i++)
        {
            if(cards.Count() == 1)
            {
                cards[i].Position = Vector2.Zero;
            }
            //cards[i].Position = curve.GetPointPosition(i/cards.Count());
            float xPos = cards[i].Position.X + curve.Sample(1 / ((float)cards.Count() -1) * (float)i)* 150;
            float yPos = cards[i].Position.Y + StaggeredCurve.Sample(1 / ((float)cards.Count() -1) * (float)i)* 20;
            float sCurveSample = StaggeredCurve.Sample(1 / ((float)cards.Count() -1)* (float)i);
            GD.Print($"SCURVE SAMPLE: {sCurveSample}");
            if(sCurveSample < 0.05f)
            {
                cards[i].ZIndex = 0;
                
            }
            else if(sCurveSample<0.25f){
                cards[i].ZIndex = -1;
            }
            else if(sCurveSample<0.5f){
                cards[i].ZIndex = -2;
            }
            else if(sCurveSample<.8f){
                cards[i].ZIndex = -3;
            }
            else
            {
                cards[i].ZIndex = -4;
            }
            //cards[i].Position = new Vector2(cards[i].Position.X + curve.Sample(1 / ((float)cards.Count() -1) * (float)i)* 200,cards[i].Position.Y);
            //cards[i].Position = new Vector2(xPos,yPos);
            cardPosMap.Add(cards[i], new Vector2(xPos, yPos));


        }
        // Select one Then Tween all to main position
        //Tween t = GetTree().CreateTween();
        //t.TweenProperty(this, "value", statChange, 1.0f).SetTrans(Tween.TransitionType.Sine);
        //t.Finished+=CheckFinalValue;

        // This attempt to rotate all cards via tweens. This is very rough and probably needs to be adjuste later.
        // Should work fine for now if amount of cards is low.
        // Animation is good but would like to see if I can spin this longer - Another loop outside works but this is very bad.
        
        Tween t = GetTree().CreateTween();
        t.SetParallel();
        
        int offsetInit= cards.Count()-1;
        //int offsetInit= cards.Count();
        for(int rotations = 1; rotations >=0; rotations--)
        {
            for(int offset=offsetInit; offset >= 0; offset--)
            {
                var transitionType = Tween.TransitionType.Circ;
                var transitionTime = .2f;
                if(offset == 0 && rotations == 0)
                {
                    transitionType = Tween.TransitionType.Sine;
                    transitionTime = .4f;
                }
                //var c = cardPosMap.ElementAt();
                for(int i = 0; i< cards.Count(); i++)
                {                
                    var c = cardPosMap.ElementAt(i);
                    var cOffset = cardPosMap.ElementAt(i - offset >= 0 ? i - offset : cardPosMap.Count - (offset-i));
                    t.TweenProperty(c.Key, "position", cOffset.Value,transitionTime).SetTrans(transitionType).SetEase(Tween.EaseType.OutIn);
                    
                }
                    
                t.Chain();     
            }
        }
        
        /*
        t.Chain();
        foreach(var map in cardPosMap)
        {
            t.TweenProperty(map.Key, "position", map.Value, 1.0f).SetTrans(Tween.TransitionType.Sine);            
        }*/
    }

    // Randomize Function - We need to Randomize the order of the Cards and select one that ends up in the middle
    // Fisher Yates Shuffle.
    // From there what is the best way to select a winning card. How do we ensure that it is always in the middle


    // Above is currently geared at card fanning - Maybe just switch to wheel, may be easier. 
    // Should keep this for card fanning later.

}
