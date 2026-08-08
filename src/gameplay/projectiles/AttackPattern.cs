using System.Collections.Generic;
using Godot;


public partial class AttackPattern : Area2D
{
    [Export]
    public float Speed; // = 500;
    //public Vector2 StartPoint = new Vector2(0,0);

    [Export]
    public double AttackDamage; // = 1;

    
    protected Vector2 StartPoint; 

    protected List<ProjectileModifierStrategy> projectileModifierStrategies;
    

    public override void _Ready()
    {

        //Velocity = Vector2.One * 500;
        //Velocity = StartPoint.Normalized() * Speed;
        //StartPoint = Position;
        //Rotation = StartPoint.Angle();
        GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D").ScreenExited += QueueFree;
        BodyEntered += OnBodyEntered2D;
    }

    
    public ShaderMaterial GetShaderMaterial()
    {
        return GetNode<Sprite2D>("Sprite2D").Material as ShaderMaterial;
    }


    public override void _PhysicsProcess(double delta)
    {
        //MoveAndSlide();
        //Position += StartPoint.Normalized() * (Speed * (float)delta);
        // Thiw works but would prefer to calculate this once and appy the same speed each time. Not sure why I can't set the Positions before.

        var velocity = Speed * new Vector2(Mathf.Cos(GlobalRotation), Mathf.Sin(GlobalRotation));
        GlobalPosition +=  velocity * (float)delta;
    }

    public virtual void OnBodyEntered2D(Node2D body)
    {
        return;
    }

    public void AddStrategies(ProjectileModifierStrategy[] strats)
    {
        if(projectileModifierStrategies == null)
        {            
            projectileModifierStrategies = new List<ProjectileModifierStrategy>();
        }
        projectileModifierStrategies.AddRange(strats);
    }

}
