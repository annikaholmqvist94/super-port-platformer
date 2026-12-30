using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 300f;
	[Export] public float GroundAcceleration { get; set; } = 3000f;
	[Export] public float AirAcceleration { get; set; } = 900f;
	[Export] public float JumpVelocity { get; set; } = -450f;
	[Export] public float Gravity { get; set; } = 1200f;
	[Export] public float CoyoteTime { get; set; } = 0.1f;
	[Export] public PackedScene DoorScene { get; set; }
	[Export] public Vector2 ThrowVelocity { get; set; } = new Vector2(500, -850);
	[Export] public float ChargeTime { get; set; } = 0.6f;
	[Export] public float DoorBoost { get; set; } = 1.2f;

	private float _coyoteTimer;
	private float _facing = 1f;
	private float _charge;
	private bool _isCharging;
	private bool _canThrow;
	private Door _door;
	private ColorRect _body;

	public override void _Ready()
	{
		_body = GetNode<ColorRect>("ColorRect");
		_body.PivotOffset = new Vector2(20, 40);
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		if (IsOnFloor())
		{
			_coyoteTimer = CoyoteTime;
			_canThrow = true;
		}
		else
		{
			velocity.Y += Gravity * (float)delta;
			_coyoteTimer -= (float)delta;
		}

		float direction = Input.GetAxis("move_left", "move_right");
		float acceleration = IsOnFloor() ? GroundAcceleration : AirAcceleration;
		velocity.X = Mathf.MoveToward(velocity.X, direction * Speed, acceleration * (float)delta);

		if (direction != 0)
			_facing = Mathf.Sign(direction);

		if (Input.IsActionJustPressed("door"))
		{
			if (_door != null)
			{
				velocity = EnterDoor();
			}
			else if (_canThrow)
			{
				_isCharging = true;
				_charge = 0;
			}
		}

		if (_isCharging)
		{
			_charge = Mathf.Min(_charge + (float)delta / ChargeTime, 1f);
			_body.Scale = new Vector2(1 + 0.3f * _charge, 1 - 0.3f * _charge);

			if (Input.IsActionJustReleased("door"))
				ThrowDoor();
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
		_isCharging = false;
		_body.Scale = Vector2.One;
		float power = Mathf.Lerp(0.4f, 1f, _charge);

		_door = DoorScene.Instantiate<Door>();
		GetParent().AddChild(_door);
		_door.GlobalPosition = GlobalPosition;
		_door.Throw(new Vector2(ThrowVelocity.X * _facing, ThrowVelocity.Y) * power);
	}

	private Vector2 EnterDoor()
	{
		Vector2 exitVelocity = _door.Velocity * DoorBoost;
		GlobalPosition = _door.GlobalPosition;
		_door.QueueFree();
		_door = null;
		_canThrow = false;
		return exitVelocity;
	}
}
