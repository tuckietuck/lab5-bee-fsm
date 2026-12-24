using Godot;

// Полет к улью
public partial class ReturnHome : BeeState
{
    [Export(PropertyHint.Range, "0.1,20,0.1")] public float Speed { get; set; } = 2f;
    [Export] public float Angle { get; set; } = -8f;

    public override void Enter()
    {
        Bee.ActionName = "Полет к улью";
        Bee.Tilt(Angle, true);
    }

    public override void Process(double delta)
    {
        if (Bee.Fly(Bee.Hive.Position, Speed * (float)delta))
            Machine.Change(Next);
    }

    public override void Exit()
    {
        Bee.ResetPose();
    }
}

