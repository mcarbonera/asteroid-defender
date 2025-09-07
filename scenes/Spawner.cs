using Godot;
using System;
using System.Collections.Generic;

public partial class Spawner : Node3D
{
	[Signal]
	public delegate void ResetEventHandler();
	
	private List<Asteroid> spawnedObjects = new List<Asteroid>();
	
	private Timer SpawnTimer;
	
	[Export] public int Amount;
	[Export] public int MinAmount = 3;
	[Export] public int MaxAmount = 16;
	
	public PackedScene[] asteroidScenes;
	
	public void CallNextWave() {
		if(Amount < MaxAmount) {
			Amount++;
		}
		SpawnObjects();
	}
	
	private void OnObjectRemoved(Asteroid asteroid)
	{
		spawnedObjects.Remove((Asteroid)asteroid);

		if (spawnedObjects.Count == 0 && asteroid.asteroidSize == 3)
		{
			CallNextWave();
		}
	}
	
	private void AttachSignals(Asteroid newAsteroid) {
		Label scoreLabel = GetParent().GetNode<ScoreLabel>("UserInterface/ScoreLabel");
		newAsteroid.Connect("Destroyed", new Callable(this, nameof(OnObjectRemoved)));
		newAsteroid.Connect("Destroyed", new Callable(scoreLabel, "OnAsteroidDestroyed"));
		newAsteroid.Connect("SplitAsteroid", new Callable(this, nameof(OnSplitAsteroid)));
	}

	private void SpawnObjects()
	{
		spawnedObjects.Clear();

		for (int i = 0; i < Amount; i++)
		{
			var newAsteroid = GetNewAsteroid();
			AddChild(newAsteroid);
			
			Path3D path = GetNode<Path3D>("SpawnPath");
			Curve3D curve = path.Curve;
			float length = curve.GetBakedLength();
			float spacing = length / Amount;
			float offset = 1.0f;
			
			float dist = (i * spacing + offset);
			if(dist > length) {
				dist -= length * (int) (dist / length);
			}
			Vector3 point = curve.SampleBaked(dist);
			
			newAsteroid.SetNewPosition(point);
			newAsteroid.SetSpeed();
			
			
			// Mover asteroides para longe do jogador, se estiver perto demais
			//Vector3 playerPosition = GetParent().GetNode<Player>("Player").Position;
			//float safeDistance = 5.0f;
			//if(SpawnLocation.Position.DistanceTo(playerPosition) < safeDistance) {
				
			//}
			
			AttachSignals(newAsteroid);
			spawnedObjects.Add(newAsteroid);
		}
	}
	
	public Asteroid GetNewAsteroid() {
		int randomIndex = GD.RandRange(0, asteroidScenes.Length - 1);
		var newAsteroid = asteroidScenes[randomIndex].Instantiate<Asteroid>();
		return newAsteroid;
	}
	
	public void OnSplitAsteroid(Vector3 position, Vector3 parentVelocity, int newSize)
	{
		for (int i = 0; i < 2; i++)
		{
			var newAsteroid = GetNewAsteroid();
			
			newAsteroid.asteroidSize = newSize;
			newAsteroid.InitAsteroid();
			
			AddChild(newAsteroid);
			AttachSignals(newAsteroid);
			spawnedObjects.Add(newAsteroid);
			
			newAsteroid.GlobalPosition = position;
			
			Vector3 randomPush = new Vector3(
				(float)GD.RandRange(-1, 1),
				(float)GD.RandRange(-1, 1),
				(float)GD.RandRange(-1, 1)
			).Normalized() * 2.0f;
			newAsteroid.LinearVelocity = parentVelocity + randomPush;
		}
	}

	private void StartGame() {
		SpawnObjects();
	}

	public override void _Ready()
	{
		SpawnTimer = GetNode<Timer>("SpawnTimer");
		Amount = MinAmount;
		GetParent().GetNode<Control>("UserInterface/Retry").Show();
		asteroidScenes = new PackedScene[2];
		asteroidScenes[0] = GD.Load<PackedScene>("res://scenes/asteroid1.tscn");
		asteroidScenes[1] = GD.Load<PackedScene>("res://scenes/asteroid2.tscn");
		SpawnObjects();
	}
	
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("ui_accept") && GetParent().GetNode<Control>("UserInterface/Retry").Visible)
		{
			EmitSignal(SignalName.Reset);
			GetParent().GetNode<Control>("UserInterface/Retry").Hide();
			
			var player = GetParent().GetNode<RigidBody3D>("Player");
			player.Call("InitPlayer");
			player.Call("RestartPlayer");
			player.Show();
			
			for (int i = 0; i < spawnedObjects.Count; i++) {
				spawnedObjects[i].QueueFree();
			}
			
			Amount = MinAmount;
			SpawnObjects();
			SpawnTimer.Start();
		}
	}

	private void OnPlayerHit()
	{
		SpawnTimer.Stop();
		GetParent().GetNode<Control>("UserInterface/Retry").Show();
	}
	
	public void OnTimerTimeout() {
		CallNextWave();
	}
}
