using Godot;
using System;

public partial class Earth : Node3D
{
	[Export] public float GravityStrength = 800f;

	[Export] public Vector3 AngularVelocity = new Vector3(0, 0.5f, 0);
	
	public static Earth Instance { get; private set; }
	
	public override void _Ready()
	{
		Instance = this;
	}
	
	public override void _PhysicsProcess(double delta)
	{
		RotateY(AngularVelocity.Y * (float)delta);
	}
}
