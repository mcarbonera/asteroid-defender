using Godot;
using System;

public partial class Path3d : Path3D
{
	[Export] public float Radius = 15f;
	[Export] public int Points = 32;
	
	public override void _Ready()
	{
		Curve3D curve = new Curve3D();

		for (int i = 0; i < Points; i++)
		{
			float angle = 2 * Mathf.Pi * i / Points;
			Vector3 point = new Vector3(
				Mathf.Cos(angle) * Radius,
				0,
				Mathf.Sin(angle) * Radius
			);
			curve.AddPoint(point);
		}

		curve.AddPoint(new Vector3(Radius, 0, 0));

		Curve = curve;
	}
}
