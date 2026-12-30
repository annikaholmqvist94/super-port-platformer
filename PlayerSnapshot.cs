using Godot;

public readonly record struct PlayerSnapshot(
	Vector2 Position,
	Vector2 Velocity,
	bool OnFloor,
	bool CanThrow,
	bool HasDoor,
	Vector2 DoorPosition,
	Vector2 DoorVelocity);
