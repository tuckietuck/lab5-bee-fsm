using Godot;

// Сбор нектара
public partial class Gather : BeeState
{
    [Export(PropertyHint.Range, "0.1,20,0.1")] public float Rate { get; set; } = 0.4f;
    [Export] public float Angle { get; set; } = -38f;

    public override void Enter()
    {
        Bee.ActionName = "Сбор нектара";
        Bee.Tilt(Angle);
    }

    public override void Process(double delta)
    {
        Bee.Nectar = Mathf.MoveToward(Bee.Nectar, 1, Rate * (float)delta);
        if (Bee.Nectar >= 1)
            Machine.Change(Next);
    }

    public override void Exit()
    {
        Bee.ResetPose();
    }
}
