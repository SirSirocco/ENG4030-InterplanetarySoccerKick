using Godot;

public class BallPhysics
{
	private PhysicsSettings settings;

	public BallPhysics(PhysicsSettings physicsSettings)
	{
		settings = physicsSettings;
	}

	public void ApplyGravity(ref Vector3 velocity, float delta)
	{
		velocity.Y -= settings.Gravity * delta;
	}

	public Vector3 CalculateNewPosition(
		Vector3 currentPosition,
		Vector3 velocity,
		float delta)
	{
		return currentPosition + velocity * delta;
	}
}
