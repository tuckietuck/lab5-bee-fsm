using Godot;

// Полет к цветку
public partial class Outbound : BeeState
{
    [Export(PropertyHint.Range, "0.1,20,0.1")] public float Speed { get; set; } = 3f;
    [Export] public float Angle { get; set; } = 8f;

    public override void Enter()
    {
        Bee.ActionName = "Полет к цветку";
        Bee.Tilt(Angle);
    }

    public override void Process(double delta)
    {
        if (Bee.Fly(Bee.Flower.Position, Speed * (float)delta))
            Machine.Change(Next);
    }

    public override void Exit()
    {
        Bee.ResetPose();
    }
}
