using Godot;

// Базовое состояние можно использовать и для других персонажей.
public abstract partial class State : Node
{
    protected StateMachine Machine => GetParent<StateMachine>();
    public abstract void Enter();
    public abstract void Process(double delta);
    public abstract void Exit();
}
