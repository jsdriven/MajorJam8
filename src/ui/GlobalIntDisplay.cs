using Godot;
using System;
using System.ComponentModel.DataAnnotations;

public partial class GlobalIntDisplay : Label
{
    [Export]
    public string VarName;

    public override void _Ready()
    {
        EventManager.Instance.GlobalIntUpdate+=HandleIntChange;
        TreeExiting+=OnExitTree;
    }

    public void HandleIntChange(string name, int value)
    {
        if(name == VarName)
        {
            Text = value.ToString();
        }
    }

    private void OnExitTree()
    {
        EventManager.Instance.GlobalIntUpdate-=HandleIntChange;
    }



}
