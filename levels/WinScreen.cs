using Godot;

public partial class WinScreen : CanvasLayer
{
	public override void _Ready()
	{
		GetTree().Paused = true;

		Button playAgain = GetNode<Button>("Background/Content/PlayAgain");
		playAgain.Pressed += OnPlayAgainPressed;
		playAgain.GrabFocus();
	}

	private void OnPlayAgainPressed()
	{
		GetTree().Paused = false;
		GetTree().ReloadCurrentScene();
	}
}
