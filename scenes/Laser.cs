using Godot;
using System;

public partial class Laser : CharacterBody3D
{
	private Vector3 _velocity = Vector3.Zero;

	public void ChangeVelocity(Vector3 vel)
	{
		_velocity = vel;
	}

	public void CheckCollision() {
		for (int index = 0; index < GetSlideCollisionCount(); index++)
		{
			KinematicCollision3D collision = GetSlideCollision(index);
			if (collision.GetCollider() is not Player player) {
				LaserVanish();
				if (collision.GetCollider() is Asteroid asteroid)
				{
					asteroid.Destroy();
				}
			}
		}

	}
	
	public override void _PhysicsProcess(double delta)
	{
		Velocity = _velocity;
		MoveAndSlide();
		
		CheckCollision();
	}

	public void LaserVanish() {
		QueueFree();
	}
	
	public void OnKillerTimerTimeout() {
		LaserVanish();
	}
}
