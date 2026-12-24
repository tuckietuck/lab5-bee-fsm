using Godot;

// Отдых
public partial class Rest : BeeState
{
    [Export(PropertyHint.Range, "0.1,20,0.1")] public float Duration { get; set; } = 2f;
    [Export] public float Angle { get; set; } = -12f;
    private double _elapsed;

    public override void Enter()
    {
        Bee.ActionName = "Отдых";
        Bee.Tilt(Angle);
        _elapsed = 0;
    }

    public override void Process(double delta)
    {
        _elapsed += delta;
        if (_elapsed >= Duration)
            Machine.Change(Next);
    }

    public override void Exit()
    {
        Bee.ResetPose();
    }
}
