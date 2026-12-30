using Godot;

public readonly record struct PlayerSnapshot(
	Vector2 Position,
	Vector2 Velocity,
	bool OnFloor,
	DoorSnapshot Door);
