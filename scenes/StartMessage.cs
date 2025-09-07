using Godot;
using System;

public partial class StartMessage : Label
{
	public void OnGameOver() {
		Text = "::.. Game Over ..::\n\nPress\nEnter/Start";
	}
}
