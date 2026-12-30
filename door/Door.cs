using Godot;

public partial class Door : CharacterBody2D
{
	[Export] public float Gravity { get; set; } = 1200f;

	public void Throw(Vector2 startVelocity)
	{
		Velocity = startVelocity;
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		if (IsOnFloor())
			velocity = Vector2.Zero;
		else
			velocity.Y += Gravity * (float)delta;

		Velocity = velocity;
		MoveAndSlide();
	}
}
