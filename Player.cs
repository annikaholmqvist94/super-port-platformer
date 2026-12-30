using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 300f;
	[Export] public float JumpVelocity { get; set; } = -450f;
	[Export] public float Gravity { get; set; } = 1200f;
	[Export] public float CoyoteTime { get; set; } = 0.1f;
	private float _coyoteTimer;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		if (IsOnFloor())
		{
			_coyoteTimer = CoyoteTime;
		}
		else
		{
			velocity.Y += Gravity * (float)delta;
			_coyoteTimer -= (float)delta;
		}

		float direction = Input.GetAxis("move_left", "move_right");
		velocity.X = direction * Speed;

		if (Input.IsActionJustPressed("jump") && _coyoteTimer > 0)
		{
			velocity.Y = JumpVelocity;
			_coyoteTimer = 0;
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
