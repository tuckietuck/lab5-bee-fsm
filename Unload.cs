using Godot;

// Разгрузка
public partial class Unload : BeeState
{
    [Export(PropertyHint.Range, "0.1,20,0.1")] public float Rate { get; set; } = 0.6f;
    [Export] public float Angle { get; set; } = 40f;

    public override void Enter()
    {
        Bee.ActionName = "Разгрузка";
        Bee.Tilt(Angle);
    }

    public override void Process(double delta)
    {
        Bee.Nectar = Mathf.MoveToward(Bee.Nectar, 0, Rate * (float)delta);
        if (Bee.Nectar <= 0)
            Machine.Change(Next);
    }

    public override void Exit()
    {
        Bee.ResetPose();
        Bee.Trips++;
    }
}
