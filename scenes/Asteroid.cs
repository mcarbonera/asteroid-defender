using Godot;
using System;

public partial class Asteroid : RigidBody3D
{	
	[Signal]
	public delegate void DestroyedEventHandler();
	
	[Signal]
	public delegate void SplitAsteroidEventHandler(Vector3 position, Vector3 parentVelocity, int newSize);
	
	[Export] public float MaxRotation { get; set; } = 4f;
	[Export] public float MinVelocity { get; set; } = 6f;
	[Export] public float MaxVelocity { get; set; } = 9f;
	
	public int asteroidSize = 0;
	
	private bool isDestroyed = false;
	
	private static RandomNumberGenerator rng = new RandomNumberGenerator();
	
	// MARK: Funcionalidade de impedir velocidade de escape
	// e estabilizar a orbita
	public float maxDistance = 60f;
	public float returnForce = 15f;
	public float radialDamp = 0.01f;
	public float tangentialDamp = 0.001f;

	public override void _IntegrateForces(PhysicsDirectBodyState3D state)
	{
		Vector3 center = Vector3.Zero;
		Vector3 pos = state.Transform.Origin;
		Vector3 toCenter = center - pos;
		float distance = toCenter.Length();

		if (distance > maxDistance)
		{
			Vector3 dir = toCenter.Normalized();
			Vector3 vel = state.LinearVelocity;
			float radialSpeed = vel.Dot(dir);
			Vector3 radialVel = dir * radialSpeed;
			Vector3 tangentialVel = vel - radialVel;

			radialVel *= (1.0f - radialDamp);
			tangentialVel *= (1.0f - tangentialDamp);
			state.LinearVelocity = tangentialVel + radialVel;

			Vector3 force = dir * returnForce * (distance - maxDistance);
			state.ApplyCentralForce(force);
		}
	}

	public void ScaleAsteroid() {
		Vector3 newScale;
		if(asteroidSize == 0) {
			asteroidSize = 1;
		}
		switch (asteroidSize)
		{
			case 1:
				newScale = new Vector3(1.5f, 1.5f, 1.5f);
				break;
			case 2:
				newScale = new Vector3(1f, 1f, 1f);
				break;
			case 3:
				newScale = new Vector3(0.5f, 0.5f, 0.5f);
				break;
			default:
				newScale = Vector3.One;
				break;
		}
		Node3D meshRoot = GetNode<Node3D>("ModelNode3D");
		meshRoot.Scale = newScale;
		CollisionShape3D collision = GetNode<CollisionShape3D>("CollisionShape3D");
		collision.Scale = newScale * (asteroidSize * 0.1f + 1.2f);
		GpuParticles3D particles = GetNode<GpuParticles3D>("EfeitoExplosao");
		particles.Scale = newScale * 0.5f;
	}

	public void InitAsteroid() {
		AxisLockLinearY = true;
		ScaleAsteroid();
	}
	
	public void SetNewPosition(Vector3 position) {
		GlobalPosition = position;
	}

	public void SetSpeed() {
		Vector3 toCenter = (Vector3.Zero - GlobalPosition).Normalized();
		Vector3 tangent = toCenter.Cross(Vector3.Up).Normalized();
		float OrbitSpeed = rng.RandfRange(MinVelocity, MaxVelocity);
		LinearVelocity = tangent * OrbitSpeed;
		Vector3 SpinAxis = new Vector3(
			rng.RandfRange(-1f, 1f),
			rng.RandfRange(-1f, 1f),
			rng.RandfRange(-1f, 1f)
		).Normalized();
		float SpinSpeed = rng.RandfRange(-MaxRotation, MaxRotation);
		AngularVelocity = SpinAxis * SpinSpeed;
	}
	
	public override void _Ready()
	{
		InitAsteroid();
		SetNewPosition(Vector3.Zero);
		SetSpeed();
	}

	public void ApplyGravity() {
		if (Earth.Instance == null) return;
		
		Vector3 direction = Earth.Instance.GlobalPosition - GlobalPosition;
		float distance = direction.Length();
		if (distance < 0.01f) return;

		Vector3 normalizedDir = direction.Normalized();
		float forceMagnitude = Earth.Instance.GravityStrength * Mass / (distance * distance);

		ApplyCentralForce(normalizedDir * forceMagnitude);
	}

	public override void _Process(double delta)
	{
		ApplyGravity();
	}

	public void Explode()
	{
		GpuParticles3D explosion = GetNode<GpuParticles3D>("EfeitoExplosao");
		if (explosion != null) {
			explosion.Emitting = true;
		}

		var timer = GetTree().CreateTimer(explosion.Lifetime);
		timer.Timeout += () => QueueFree();
	}

	public void Destroy()
	{
		GetNode<CollisionShape3D>("CollisionShape3D").Disabled = true;
		if (isDestroyed) return;
		isDestroyed = true;
		GetNode<Node3D>("ModelNode3D").Visible = false;
		AngularVelocity = Vector3.Zero;
		Explode();
		EmitSignal(SignalName.Destroyed, this);
		if(asteroidSize != 3) {
			int newSize = asteroidSize + 1;
			EmitSignal(SignalName.SplitAsteroid, GlobalPosition, LinearVelocity, newSize);
		}
	}
}
