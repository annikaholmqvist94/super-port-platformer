using Godot;

public partial class Goal : Area2D
{
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player)
			GD.Print("Du klarade banan!");
	}
}
