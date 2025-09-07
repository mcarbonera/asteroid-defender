using Godot;
using System;

public partial class Camera : Marker3D
{
	[Export] private Node3D player;

	public override void _Ready()
	{
	}


	public override void _Process(double delta)
	{	
		Vector3 current = GlobalTransform.Origin;
		Vector3 target = player.GlobalPosition;
		float followSpeed = 0.15f;
		Vector3 newPosition = current + (target - current) * followSpeed;
		GlobalTransform = new Transform3D(GlobalTransform.Basis, newPosition);
	}
}
