using Godot;

// Общие ссылки нужны только состояниям пчелы.
public abstract partial class BeeState : State
{
    protected Bee Bee => (Bee)Machine.Actor;
    [Export] public BeeState Next { get; set; }
}
