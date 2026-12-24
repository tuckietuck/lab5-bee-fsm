using Godot;

// Машина вызывает методы активного состояния. Условия переходов хранятся в самих состояниях.
public partial class StateMachine : Node
{
    [Export] public State Initial { get; set; }
    public State Current { get; private set; }
    public Node Actor => GetParent();

    public override void _Ready() => Change(Initial);
    public override void _Process(double delta) => Current.Process(delta);

    // Сначала завершаю старое действие, затем запускаю новое.
    public void Change(State next)
    {
        if (next == null || next.GetParent() != this)
            throw new System.ArgumentException("Нужно выбрать дочернее состояние");
        if (next == Current) return;
        Current?.Exit();
        Current = next;
        Current.Enter();
        GD.Print(Current.Name);
    }
}
