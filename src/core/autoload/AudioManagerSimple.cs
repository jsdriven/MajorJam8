using Godot;
using System;
using System.Collections.Generic;

public partial class AudioManagerSimple : Node
{
    public static AudioManagerSimple Instance { get; private set; }

    private Dictionary<SOUNDS,AudioStreamPlayer> AudioLibrary;

    private readonly int MAXPLAYERS = 5;

    [Export]
    public float GlobalVolume = 0.3f;

    public enum SOUNDS
    {
        BasicAttack,
        BasicEnemyDeath,
        CardSelected,
        Click,
        EnemyHurt
    }

    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
        //Instatiate sounds here
        //matchSound = GetNode<AudioStreamPlayer>("matched");
        //basicAttackSound = GetNode<AudioStreamPlayer>(SOUNDS.BasicAttack.ToString());
        AudioLibrary = new Dictionary<SOUNDS, AudioStreamPlayer>();
        foreach (SOUNDS s in Enum.GetValues(typeof(SOUNDS)))
        {
            AudioLibrary.Add(s, GetNode<AudioStreamPlayer>(s.ToString()));
            GD.Print($"AudioLibary: {AudioLibrary[s]}");
        }
    }

    // This may need to be adjust with different modes. 
    // 1. Does not play when already playing
    // 2. Restarts when already playing
    // 3. Creates a new player that frees itself when done.
    public void PlayRandomPitchSound(AudioManagerSimple.SOUNDS soundName, bool simulPlay = false)
    {
        //placedBlockSound.PitchScale = (float)GD.RandRange(0.8f, 1.2f);
        //.Play();
        
        AudioStreamPlayer player = AudioLibrary[soundName];
        if (!player.Playing)
        {
            
            player.PitchScale = (float)GD.RandRange(0.8f, 1.2f);
            player.VolumeLinear = GlobalVolume;
            player.Play();
            return;
            
        }

        if (simulPlay && player.GetChildren().Count < MAXPLAYERS)
        {
            AudioStreamPlayer playerDup = new AudioStreamPlayer();
            playerDup.VolumeLinear = player.VolumeLinear;
            playerDup.PitchScale = (float)GD.RandRange(0.8f, 1.2f);
            playerDup.Stream = player.Stream;
            playerDup.Finished+=playerDup.QueueFree;
            player.AddChild(playerDup);
            playerDup.Play();
        }
        

    }


    public void PlaySound(AudioManagerSimple.SOUNDS soundName, bool simulPlay = false)
    {
        //placedBlockSound.PitchScale = (float)GD.RandRange(0.8f, 1.2f);
        //.Play();
        
        AudioStreamPlayer player = AudioLibrary[soundName];
        if (!player.Playing)
        {
            player.VolumeLinear = GlobalVolume;
            player.Play();
            return;            
        }

        if (simulPlay && player.GetChildren().Count < MAXPLAYERS)
        {
            AudioStreamPlayer playerDup = new AudioStreamPlayer();
            playerDup.VolumeLinear = player.VolumeLinear;
            playerDup.Stream = player.Stream;
            playerDup.Finished+=playerDup.QueueFree;
            player.AddChild(playerDup);
            playerDup.Play();
        }
        

    }
}
