using Godot;
using System;

public partial class PoisonTimer : Node
{
    private double damage;

    private double duration;

    private int counter = 0;

    private int ticksPerSecond = 1;

    private BasicEnemy target;

    private Timer timer;

    public override void _Ready()
    {
        timer = new Timer();
        timer.WaitTime = ticksPerSecond;
        timer.Timeout+=ApplyPoison;
        timer.OneShot = false;
        timer.Autostart = true;
        AddChild(timer);
    }

    public PoisonTimer()
    {
        
    }

    public PoisonTimer(BasicEnemy enemy, double damage, double duration, int ticksPerSecond = 1)
    {
        this.damage = damage;
        this.duration = duration;
        this.ticksPerSecond = ticksPerSecond;
        this.target = enemy;
    }

    public void ApplyPoison()
    {
        
        int limit = (int) (duration / (1/ticksPerSecond));
        if(target == null)
        {
            QueueFree();
        }
        else
        {
            target.TakeDamage(damage);
            counter++;
            if(counter >= limit)
            {
                QueueFree();
            }            
        }
    }

}
