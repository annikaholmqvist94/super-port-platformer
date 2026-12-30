using Godot;

public partial class Goal : Area2D
{
	[Export(PropertyHint.File, "*.tscn")] public string NextLevel { get; set; } = "";
	[Export] public PackedScene WinScreenScene { get; set; }

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is not Player)
			return;

		if (string.IsNullOrEmpty(NextLevel))
			GetTree().CurrentScene.AddChild(WinScreenScene.Instantiate());
		else
			GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, NextLevel);
	}
}
