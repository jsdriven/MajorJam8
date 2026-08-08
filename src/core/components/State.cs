using Godot;
using System;

public partial class State : Node
{
    [Signal]
    public delegate void TransitionedEventHandler(string state, string nextState);

    public virtual void Enter()
    {
        return;
    }

    public virtual void Exit()
    {
        return;
    }

    public virtual void Update(double delta)
    {
        return;
    }

    public virtual void PhysicsUpdate(double delta)
    {
        return;
    }
}
