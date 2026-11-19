using Godot;

public class AirResistanceModel
{
	private readonly PhysicsSettings settings;

	private const float AirDensity = 1.225f;
	private const float DragCoefficient = 0.25f;
	private const float BallArea = 0.038f;
	private const float BallMass = 0.43f;

	public AirResistanceModel(PhysicsSettings physicsSettings)
	{
		settings = physicsSettings;
	}

	public void ApplyResistance(ref Vector3 velocity, float delta)
	{
		if (!settings.AirResistanceEnabled)
			return;

		float speed = velocity.Length();

		if (speed <= 0.001f)
			return;

		float dragForce =
			0.5f *
			AirDensity *
			DragCoefficient *
			BallArea *
			speed *
			speed;

		float acceleration = dragForce / BallMass;

		float intensity = Mathf.Max(
			settings.AirResistanceIntensity,
			0.0f
		);

		float speedReduction = acceleration * intensity * delta;

		float newSpeed = Mathf.Max(
			speed - speedReduction,
			0.0f
		);

		velocity = velocity.Normalized() * newSpeed;
	}
}
