using Godot;
using System;
using System.ComponentModel;

public partial class ButtonSoundEffect : Node
{
    public override void _Ready()
    {
        Button b = GetParent() as Button;
        if(b != null)
        {
            b.Pressed+=PlaySoundEffect;
        }
    }

    public void PlaySoundEffect()
    {
        AudioManagerSimple.Instance.PlaySound(AudioManagerSimple.SOUNDS.Click);
    }

}
