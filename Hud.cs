using Godot;

// Показывает, что сейчас делает пчела.
public partial class Hud : Label
{
    [Export] public Bee Target { get; set; }

    public override void _Process(double delta)
    {
        Text = $"{Target.ActionName}\nНектар  {Target.Nectar:P0}     Рейсы  {Target.Trips}";
    }
}
