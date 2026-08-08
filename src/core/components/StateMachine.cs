using Godot;
using System;
using System.Collections.Generic;

public partial class StateMachine : Node
{
    [Export]
    public string InitialState;

    [Export]
    private bool DebugLogging = false;

    public State CurrentState;

    private Dictionary<string, State> _states;

    public override void _Ready()
    {
        _states = new Dictionary<string, State>();
        foreach (var child in GetChildren())
        {
            State state = child as State;
            if (state != null)
            {
                _states.Add(child.Name.ToString().ToLower(), state);
                state.Transitioned += StateTransitioned;
            }
        }

        if (InitialState != null)
        {
            State newState;
            bool stateExists = _states.TryGetValue(InitialState.ToLower(), out newState); if (!stateExists)
            {
                if (DebugLogging)
                {
                    GD.Print($"State {InitialState} does not exist in dictionary. Could not initialize.");                    
                }
                return;
            }

            newState.Enter();
            CurrentState = newState;

        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (CurrentState != null)
        {
            CurrentState.PhysicsUpdate(delta);
        }
    }

    public override void _Process(double delta)
    {
        if (CurrentState != null)
        {
            CurrentState.Update(delta);
        }
    }

    public void ChangeState(string state)
    {
        StateTransitioned(CurrentState.Name, state);
    }

    private void StateTransitioned(string state, string stateToTransition)
    {
        if (state != CurrentState.Name)
        {
            return;
        }

        State newState;
        bool stateExists = _states.TryGetValue(stateToTransition.ToLower(), out newState);
        if (!stateExists)
        {
            if (DebugLogging)
            {
                GD.Print($"State {stateToTransition} does not exist in dictionary. Will not transition");                
            }
            return;
        }


        if (CurrentState != null)
        {
            CurrentState.Exit();
        }
        CurrentState = newState;
        if (DebugLogging)
        {
            GD.Print($"Entering State {stateToTransition}");            
        }
        newState.Enter();
        // This probably needs to get removed or needs extension in future
        //GameManager.Instance.BoardState = stateToTransition.ToLower();
    }

}
