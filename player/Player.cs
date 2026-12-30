using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 300f;
	[Export] public float GroundAcceleration { get; set; } = 3000f;
	[Export] public float AirAcceleration { get; set; } = 900f;
	[Export] public float JumpVelocity { get; set; } = -450f;
	[Export] public float Gravity { get; set; } = 1200f;
	[Export] public float CoyoteTime { get; set; } = 0.1f;
	[Export] public float RewindSeconds { get; set; } = 5f;

	private float _coyoteTimer;
	private float _facing = 1f;
	private bool _isRewindingToGround;
	private ColorRect _body;
	private DoorThrower _doorThrower;
	private RewindBuffer<PlayerSnapshot> _history;

	public override void _Ready()
	{
		_body = GetNode<ColorRect>("ColorRect");
		_body.PivotOffset = new Vector2(20, 40);
		_doorThrower = GetNode<DoorThrower>("DoorThrower");
		_history = new RewindBuffer<PlayerSnapshot>((int)(RewindSeconds * Engine.PhysicsTicksPerSecond));
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Input.IsActionPressed("rewind") || _isRewindingToGround)
		{
			Rewind();
			return;
		}

		Vector2 velocity = Move(Velocity, (float)delta);
		Velocity = HandleDoor(velocity, delta);
		MoveAndSlide();

		UpdateLook();
		_doorThrower.RemoveLostDoor();
		_history.Push(new PlayerSnapshot(GlobalPosition, Velocity, IsOnFloor(), _doorThrower.TakeSnapshot()));
	}

	public void RewindToGround()
	{
		_isRewindingToGround = true;
	}

	private Vector2 Move(Vector2 velocity, float delta)
	{
		if (IsOnFloor())
		{
			_coyoteTimer = CoyoteTime;
			_doorThrower.AllowThrow();
		}
		else
		{
			velocity.Y += Gravity * delta;
			_coyoteTimer -= delta;
		}

		float direction = Input.GetAxis("move_left", "move_right");
		float acceleration = IsOnFloor() ? GroundAcceleration : AirAcceleration;
		velocity.X = Mathf.MoveToward(velocity.X, direction * Speed, acceleration * delta);

		if (direction != 0)
			_facing = Mathf.Sign(direction);

		if (Input.IsActionJustPressed("jump") && _coyoteTimer > 0)
		{
			velocity.Y = JumpVelocity;
			_coyoteTimer = 0;
		}

		return velocity;
	}

	private Vector2 HandleDoor(Vector2 velocity, double delta)
	{
		if (Input.IsActionJustPressed("door"))
		{
			if (_doorThrower.HasDoor)
			{
				GlobalPosition = _doorThrower.DoorPosition;
				return _doorThrower.UseDoor();
			}

			_doorThrower.StartCharging();
		}

		if (_doorThrower.IsCharging)
		{
			_doorThrower.UpdateCharge(delta);

			if (Input.IsActionJustReleased("door"))
				_doorThrower.Throw(_facing);
		}

		return velocity;
	}

	private void UpdateLook()
	{
		float charge = _doorThrower.Charge;
		_body.Scale = new Vector2(1 + 0.3f * charge, 1 - 0.3f * charge);
		_body.Modulate = Colors.White;
	}

	private void Rewind()
	{
		_doorThrower.CancelCharge();
		_body.Scale = Vector2.One;
		_body.Modulate = new Color(1, 1, 1, 0.5f);

		if (_history.TryPop(out PlayerSnapshot snapshot))
		{
			GlobalPosition = snapshot.Position;
			Velocity = snapshot.Velocity;
			_doorThrower.Restore(snapshot.Door);

			if (_isRewindingToGround && snapshot.OnFloor)
			{
				_isRewindingToGround = false;
				Velocity = Vector2.Zero;
			}
		}
		else if (_isRewindingToGround)
		{
			GetTree().ReloadCurrentScene();
		}
	}
}
