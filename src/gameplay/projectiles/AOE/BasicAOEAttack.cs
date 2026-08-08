
using Godot;

public partial class BasicAOEAttack : AttackPattern
{
    [Export]
    public double Duration;
    public override void _Ready()
    {
        Timer t = new Timer();
        t.WaitTime = Duration;
        t.OneShot = true;
        t.Timeout += OnDurationOver;
        AddChild(t);
        t.Start();
        BodyEntered += OnBodyEntered2D;
    }


    public override void _PhysicsProcess(double delta)
    {
        //MoveAndSlide();
        //Position = StartPoint;
    }

    public override void OnBodyEntered2D(Node2D body)
    {
        if(body is BasicEnemy)
        {
            ((BasicEnemy)body).TakeDamage(AttackDamage);
        }
        return;
    }

    public void OnDurationOver()
    {
        QueueFree();
    }
}