using Godot;

// Хранит запас нектара и отвечает за движение и внешний вид пчелы.
public partial class Bee : Node3D
{
    [Export] public Marker3D Flower { get; set; }
    [Export] public Marker3D Hive { get; set; }
    [Export] public float BobHeight { get; set; } = 0.13f;
    [Export] public float BobSpeed { get; set; } = 5;
    public float Nectar { get; set; }
    public int Trips { get; set; }
    public string ActionName { get; set; }
    private double _time;
    private Node3D Model => GetNode<Node3D>("Model");

    // MoveToward останавливается точно у цели даже при большом шаге.
    public bool Fly(Vector3 target, float step)
    {
        Position = Position.MoveToward(target, step);
        _time += step;
        Model.Position = Vector3.Up * BobHeight * Mathf.Sin((float)_time * BobSpeed);
        return Position == target;
    }

    public void Tilt(float degrees, bool returning = false) =>
        Model.RotationDegrees = new Vector3(0, returning ? 180 : 0, degrees);
    public void ResetPose() => Model.Transform = Transform3D.Identity;

    public override void _Process(double delta)
    {
        GetNode<Node3D>("Model/Load").Scale = Vector3.One * Mathf.Max(0.001f, Nectar);
    }
}

