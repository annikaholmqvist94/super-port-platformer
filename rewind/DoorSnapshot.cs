using Godot;

public readonly record struct DoorSnapshot(
	bool CanThrow,
	bool HasDoor,
	Vector2 Position,
	Vector2 Velocity);
