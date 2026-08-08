using Godot;
using System;
using System.Reflection.Metadata;

public partial class LevelUpV2 : Control
{
    public Button Continue;
    private Label scrapLabel;


    public override void _Ready()
    {
        Continue = GetNode<Button>("%Continue");
        Continue.Pressed += NextLevel;
        
        scrapLabel = GetNode<Label>("VBoxContainer/Scrap");
        scrapLabel.Text = $"Scrap : {GameManager.Instance.ScrapTotal}";
        EventManager.Instance.GlobalIntUpdate+=OnScrapUpdate;
        // I would like to do this but there is a race condition here I am running into so just going to call it with button
        TreeExiting+=HandleSceneClose;
        //HandleSceneClose();
        LoadLevelInfoFromJson();
        
    }

    
    // This Global Int Signal probably could be changed, so that the call is made to just pull the new value from Game manager instead of listening for specific value signal;
    public void OnScrapUpdate(string valName, int newAmount)
    {        
        if(valName == "ScrapTotal")
        {
            scrapLabel.Text = $"Scrap : {GameManager.Instance.ScrapTotal}";            
        }
    }

    public void NextLevel()
    {
        // Not bothering with this here for now - this is currently managed in card selector although that may not be the best case going forward.
        SaveTraitData();
        EventManager.Instance.EmitSignal(EventManager.SignalName.StartNextLevel);
    }

    // Export the scene to json and then populate on load. Start as custom resource? Or flat json file.
    
    public void LoadLevelInfoFromJson()
    {
        using var traitSaveFile = FileAccess.Open("user://TraitLevels.data", FileAccess.ModeFlags.Read);
        GD.Print("Loading Trait Data");
        while(traitSaveFile.GetPosition() < traitSaveFile.GetLength())
        {
            // This could probably be alot cleaner but this is fairly generic. 
            Godot.Collections.Dictionary<string,Variant> jsonData = ( Godot.Collections.Dictionary<string,Variant>)Json.ParseString(traitSaveFile.GetLine());
            //var newObjectScene = GD.Load<PackedScene>(jsonData["ScenePath"].ToString());
            //var newObject = newObjectScene.Instantiate<Node>();
            GD.Print(jsonData);

            PackedScene newObjectScene = GD.Load<PackedScene>("res://src/ui/Util/trait_level_control.tscn");

            TraitLevelControl traitControl = newObjectScene.Instantiate() as TraitLevelControl;
            traitControl.Trait = (string)jsonData["Trait"];            
            traitControl.Level = (int)jsonData["Level"];         
            traitControl.Cost = (int)jsonData["Cost"];      
            traitControl.Description = (string)jsonData["Description"];
            Node parent = GetNode<Node>((string)jsonData["Parent"]);
            parent.AddChild(traitControl);
            //c.AddChild(traitControl);
            traitControl.Init();
        }

        // Need to reead the above file and convert to Json
    }

    private void SaveTraitData()
    {
        
        using var traitSaveFile = FileAccess.Open("user://TraitLevels.data", FileAccess.ModeFlags.Write);
        //Container c = GetNode<HBoxContainer>("%TraitContainer");

        Container c = GetNode<HBoxContainer>("VBoxContainer/StatTraitContainer");
        //GD.Print($"Saving {c.GetChildren().Count} Trait nodes for Stats..");
        
        foreach(Node node in c.GetChildren())
        {
            if(node is TraitLevelControl)
            {
                Godot.Collections.Dictionary<string,Variant> dict = ((TraitLevelControl)node).Save();
                GD.Print("CHECKING PARENT PATH ADJUSTMENT");
                GD.Print(Name);
                var splitPath = ((string)dict["Parent"]).Split($"{Name}/");
                dict["Parent"] = splitPath[1];
                GD.Print($"{dict["Parent"]}");
                traitSaveFile.StoreLine(Json.Stringify(((TraitLevelControl)node).Save()));
                //GD.Print(Json.Stringify(((TraitLevelControl)node).Save()));
            }
        }

        
        c = GetNode<HBoxContainer>("VBoxContainer/AttackTraitContainer");
        //GD.Print($"Saving {c.GetChildren().Count} Trait nodes for Attack.");
        foreach(Node node in c.GetChildren())
        {
            if(node is TraitLevelControl)
            {
                Godot.Collections.Dictionary<string,Variant> dict = ((TraitLevelControl)node).Save();
                GD.Print("CHECKING PARENT PATH ADJUSTMENT");
                GD.Print(Name);
                var splitPath = ((string)dict["Parent"]).Split($"{Name}/");
                dict["Parent"] = splitPath[1];
                GD.Print($"{dict["Parent"]}");
                traitSaveFile.StoreLine(Json.Stringify(dict));
                //GD.Print(Json.Stringify(((TraitLevelControl)node).Save()));
            }
        }
    }

    private void HandleSceneClose()
    {        
        EventManager.Instance.GlobalIntUpdate-=OnScrapUpdate;
    }
}
