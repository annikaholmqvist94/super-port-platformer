using Godot;

public partial class DoorThrower : Node2D
{
	private const float MinPower = 0.4f;

	[Export] public PackedScene DoorScene { get; set; }
	[Export] public Vector2 ThrowVelocity { get; set; } = new Vector2(500, -850);
	[Export] public float ChargeTime { get; set; } = 0.6f;
	[Export] public float DoorBoost { get; set; } = 1.2f;
	[Export] public float DoorFallLimit { get; set; } = 900f;

	private Door _door;
	private bool _canThrow;

	public bool HasDoor => _door != null;
	public bool IsCharging { get; private set; }
	public float Charge { get; private set; }
	public Vector2 DoorPosition => _door.GlobalPosition;

	public void AllowThrow()
	{
		_canThrow = true;
	}

	public void StartCharging()
	{
		if (_canThrow)
			IsCharging = true;
	}

	public void UpdateCharge(double delta)
	{
		Charge = Mathf.Min(Charge + (float)delta / ChargeTime, 1f);
	}

	public void CancelCharge()
	{
		IsCharging = false;
		Charge = 0;
	}

	public void Throw(float facing)
	{
		float power = Mathf.Lerp(MinPower, 1f, Charge);
		CancelCharge();

		CreateDoor();
		_door.GlobalPosition = GlobalPosition;
		_door.Throw(new Vector2(ThrowVelocity.X * facing, ThrowVelocity.Y) * power);
	}

	// Removes the door and returns the velocity the player leaves it with.
	public Vector2 UseDoor()
	{
		Vector2 exitVelocity = _door.Velocity * DoorBoost;
		RemoveDoor();
		_canThrow = false;
		return exitVelocity;
	}

	public void RemoveLostDoor()
	{
		if (HasDoor && _door.GlobalPosition.Y > DoorFallLimit)
			RemoveDoor();
	}

	public DoorSnapshot TakeSnapshot()
	{
		return new DoorSnapshot(
			_canThrow,
			HasDoor,
			_door?.GlobalPosition ?? Vector2.Zero,
			_door?.Velocity ?? Vector2.Zero);
	}

	public void Restore(DoorSnapshot snapshot)
	{
		_canThrow = snapshot.CanThrow;

		if (!snapshot.HasDoor)
		{
			RemoveDoor();
			return;
		}

		if (!HasDoor)
			CreateDoor();

		_door.GlobalPosition = snapshot.Position;
		_door.Velocity = snapshot.Velocity;
	}

	private void CreateDoor()
	{
		_door = DoorScene.Instantiate<Door>();
		GetTree().CurrentScene.AddChild(_door);
	}

	private void RemoveDoor()
	{
		_door?.QueueFree();
		_door = null;
	}
}
