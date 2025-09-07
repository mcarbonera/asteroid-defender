using Godot;
using System;

public partial class Player : RigidBody3D
{
	[Signal]
	public delegate void HitEventHandler();
	
	[Export] public float ThrustForce { get; set; } = 3f;
	[Export] public float RotationSpeed { get; set; } = 1f;
	[Export] public float InitialSpeed { get; set; } = 13f;
	
	[Export] public PackedScene LaserScene;
	[Export] public float LaserSpeed = 20f;

	private Timer _fireCooldown;
	private bool IsRestarting = false;
	
	// MARK: Funcionalidade de impedir velocidade de escape
	// e estabilizar a orbita
	public float maxDistance = 60f;
	public float returnForce = 15f;
	public float radialDamp = 0.01f;
	public float tangentialDamp = 0.001f;

	public override void _IntegrateForces(PhysicsDirectBodyState3D state)
	{
		if(IsRestarting) {
			var initialPosition = new Vector3(0.0f, 0.0f, 6.5f);
			state.Transform = new Transform3D(Basis.Identity, initialPosition);
			Vector3 initToCenter = (Vector3.Zero - initialPosition).Normalized();
			Vector3 initTangent = initToCenter.Cross(Vector3.Up).Normalized();
			state.LinearVelocity = initTangent * InitialSpeed;
			state.AngularVelocity = Vector3.Zero;
			Callable.From(ResetPhysicsInterpolation).CallDeferred();
			IsRestarting = false;
			return;
		}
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

	public void ApplyGravity() {
		if (Earth.Instance == null) return;
		
		Vector3 direction = Earth.Instance.GlobalPosition - GlobalPosition;
		float distance = direction.Length();
		if (distance < 0.01f) return;

		Vector3 normalizedDir = direction.Normalized();
		float forceMagnitude = Earth.Instance.GravityStrength * Mass / (distance * distance);

		ApplyCentralForce(normalizedDir * forceMagnitude);
	}
	
	private void CreateLaser(Vector3 Offset) {
		CharacterBody3D laserInstance = LaserScene.Instantiate<CharacterBody3D>();
		
		Transform3D laserTransform = GlobalTransform;
		laserTransform.Origin += GlobalTransform.Basis * Offset;
		laserInstance.GlobalTransform = laserTransform;
		
		GetTree().CurrentScene.AddChild(laserInstance);

		Vector3 direction = GlobalTransform.Basis.X;
		laserInstance.Call("ChangeVelocity", direction * LaserSpeed + LinearVelocity);
	}
	
	private void FireLaser() {
		if(!_fireCooldown.IsStopped())
			return;
		_fireCooldown.Start();
		
		Vector3 Offset1 = new Vector3(0.086f, 0f, 0.274f);
		Vector3 Offset2 = new Vector3(0.086f, 0f, -0.274f);
		CreateLaser(Offset1);
		CreateLaser(Offset2);
	}

	public void InitPlayer() {
		Vector3 toCenter = (Vector3.Zero - GlobalPosition).Normalized();
		Vector3 tangent = toCenter.Cross(Vector3.Up).Normalized();
		
		LinearVelocity = tangent * InitialSpeed;
		AngularVelocity = Vector3.Zero;
	}
	
	public void RestartPlayer() {
		IsRestarting = true;
	}
	
	public override void _Ready()
	{
		AxisLockLinearY = true;
		AxisLockAngularX = true;
		AxisLockAngularZ = true;
		
		_fireCooldown = GetNode<Timer>("FireCooldown");

		InitPlayer();
	}
	
	public override void _PhysicsProcess(double delta)
	{
		// MARK: input
		if (Input.IsActionPressed("rotate_right"))
			ApplyTorqueImpulse(Vector3.Up * -RotationSpeed);

		if (Input.IsActionPressed("rotate_left"))
			ApplyTorqueImpulse(Vector3.Up * RotationSpeed);

		if (Input.IsActionPressed("move_forward"))
		{
			Vector3 forward = GlobalTransform.Basis.X;
			ApplyCentralForce(forward * ThrustForce);
		}
		if (Input.IsActionPressed("move_backward"))
		{
			Vector3 forward = -GlobalTransform.Basis.X;
			ApplyCentralForce(forward * (ThrustForce * 0.5f));
		}
		if (Input.IsActionPressed("fire"))
			FireLaser();

		// MARK: Gravidade
		ApplyGravity();
	}
	
	private void Die()
	{
		EmitSignal(SignalName.Hit);
		this.Hide();
	}

	private void OnAsteroidDetectorBodyEntered(Node3D body)
	{
		Die();
	}
}
