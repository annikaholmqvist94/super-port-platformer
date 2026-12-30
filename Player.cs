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
	[Export] public float RewindSeconds { get; set; } = 5f;
	[Export] public float DoorFallLimit { get; set; } = 900f;

	private float _coyoteTimer;
	private float _facing = 1f;
	private float _charge;
	private bool _isCharging;
	private bool _canThrow;
	private bool _isRewindingToGround;
	private Door _door;
	private ColorRect _body;
	private RewindBuffer<PlayerSnapshot> _history;

	public override void _Ready()
	{
		_body = GetNode<ColorRect>("ColorRect");
		_body.PivotOffset = new Vector2(20, 40);
		_history = new RewindBuffer<PlayerSnapshot>((int)(RewindSeconds * Engine.PhysicsTicksPerSecond));
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Input.IsActionPressed("rewind") || _isRewindingToGround)
		{
			Rewind();
			return;
		}

		_body.Modulate = Colors.White;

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

		if (_door != null && _door.GlobalPosition.Y > DoorFallLimit)
			RemoveDoor();

		_history.Push(TakeSnapshot());
	}

	public void RewindToGround()
	{
		_isRewindingToGround = true;
	}

	private PlayerSnapshot TakeSnapshot()
	{
		return new PlayerSnapshot(
			GlobalPosition,
			Velocity,
			IsOnFloor(),
			_canThrow,
			_door != null,
			_door?.GlobalPosition ?? Vector2.Zero,
			_door?.Velocity ?? Vector2.Zero);
	}

	private void Rewind()
	{
		_isCharging = false;
		_body.Scale = Vector2.One;
		_body.Modulate = new Color(1, 1, 1, 0.5f);

		if (_history.TryPop(out PlayerSnapshot snapshot))
		{
			GlobalPosition = snapshot.Position;
			Velocity = snapshot.Velocity;
			_canThrow = snapshot.CanThrow;
			RestoreDoor(snapshot);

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

	private void RestoreDoor(PlayerSnapshot snapshot)
	{
		if (!snapshot.HasDoor)
		{
			RemoveDoor();
			return;
		}

		if (_door == null)
			CreateDoor();

		_door.GlobalPosition = snapshot.DoorPosition;
		_door.Velocity = snapshot.DoorVelocity;
	}

	private void CreateDoor()
	{
		_door = DoorScene.Instantiate<Door>();
		GetParent().AddChild(_door);
	}

	private void RemoveDoor()
	{
		_door?.QueueFree();
		_door = null;
	}

	private void ThrowDoor()
	{
		_isCharging = false;
		_body.Scale = Vector2.One;
		float power = Mathf.Lerp(0.4f, 1f, _charge);

		CreateDoor();
		_door.GlobalPosition = GlobalPosition;
		_door.Throw(new Vector2(ThrowVelocity.X * _facing, ThrowVelocity.Y) * power);
	}

	private Vector2 EnterDoor()
	{
		Vector2 exitVelocity = _door.Velocity * DoorBoost;
		GlobalPosition = _door.GlobalPosition;
		RemoveDoor();
		_canThrow = false;
		return exitVelocity;
	}
}
