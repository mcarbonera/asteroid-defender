using Godot;
using System;

public partial class ScoreLabel : Label
{
	private int _score = 0;
	private ulong lastInstanceId = 0;
	
	public void ShowScore() {
		Text = $"Score: {_score}";
	}
	
	public void OnResetLabel() {
		_score = 0;
		ShowScore();
	}
	
	public void OnAsteroidDestroyed(Asteroid asteroid)
	{
		if(lastInstanceId != 0 && lastInstanceId == GetInstanceId()) {
			return;
		}
		lastInstanceId = asteroid.GetInstanceId();
		_score += 100;
		ShowScore();
	}
}
