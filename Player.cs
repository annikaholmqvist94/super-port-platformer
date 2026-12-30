using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 300f;
	[Export] public float JumpVelocity { get; set; } = -450f;
	[Export] public float Gravity { get; set; } = 1200f;
	[Export] public float CoyoteTime { get; set; } = 0.1f;
	[Export] public PackedScene DoorScene { get; set; }
	[Export] public Vector2 ThrowVelocity { get; set; } = new Vector2(400, -750);

	private float _coyoteTimer;
	private float _facing = 1f;
	private Door _door;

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

		if (direction != 0)
			_facing = Mathf.Sign(direction);

		if (Input.IsActionJustPressed("door"))
		{
			if (_door == null)
				ThrowDoor();
			else
				EnterDoor();
		}

		if (Input.IsActionJustPressed("jump") && _coyoteTimer > 0)
		{
			velocity.Y = JumpVelocity;
			_coyoteTimer = 0;
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	private void ThrowDoor()
	{
		_door = DoorScene.Instantiate<Door>();
		GetParent().AddChild(_door);
		_door.GlobalPosition = GlobalPosition;
		_door.Throw(new Vector2(ThrowVelocity.X * _facing, ThrowVelocity.Y));
	}

	private void EnterDoor()
	{
		GlobalPosition = _door.GlobalPosition;
		_door.QueueFree();
		_door = null;
	}
}
