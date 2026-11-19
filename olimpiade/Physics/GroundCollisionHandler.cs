using Godot;

public class GroundCollisionHandler
{
	private readonly PhysicsSettings settings;

	private int bounceCount = 0;

	private const int MaxBounces = 3;
	private const float HorizontalDamping = 0.80f;

	public GroundCollisionHandler(PhysicsSettings physicsSettings)
	{
		settings = physicsSettings;
	}

	public bool HandleGroundCollision(
		ref Vector3 position,
		ref Vector3 velocity,
		float groundHeight)
	{
		if (position.Y > groundHeight)
			return false;

		position.Y = groundHeight;

		if (bounceCount < MaxBounces)
		{
			bounceCount++;

			velocity.Y = Mathf.Abs(velocity.Y)
						 * settings.GroundBounceFactor;

			velocity.X *= HorizontalDamping;
			velocity.Z *= HorizontalDamping;

			GD.Print("Quicou! Total: ", bounceCount);
		}
		else
		{
			velocity = Vector3.Zero;
			return true;
		}

		return false;
	}

	public void Reset()
	{
		bounceCount = 0;
	}
}
