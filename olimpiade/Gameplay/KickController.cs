
using Godot;

public class KickController
{
	private readonly float maxChargeTime;
	private readonly PhysicsSettings settings;

	private const float Angle = 25.0f;
	private const float MinSpeed = 8.0f;
	private const float MaxSpeed = 25.0f;

	public KickController(float chargeTime, PhysicsSettings settings)
	{
		maxChargeTime = Mathf.Max(chargeTime, 0.001f);
		this.settings = settings;
	}

	public Vector3 CalculateKickVelocity(
		float chargeTime,
		Vector3 direction,
		out float speed)
	{
		float power = Mathf.Clamp(
			chargeTime / maxChargeTime,
			0.0f,
			1.0f
		);

		speed = Mathf.Lerp(
			MinSpeed,
			MaxSpeed,
			power
		);

		direction.Y = 0;
		direction = direction.Normalized();

		float angleRad = Mathf.DegToRad(Angle);

		return
			direction * speed * Mathf.Cos(angleRad) +
			Vector3.Up * speed * Mathf.Sin(angleRad);
	}
	
	
	public Vector3 CalculateKickVelocity(KickData data, out float speed)
	{
		if (settings.BallMass <= 0f)
			throw new System.InvalidOperationException("BallMass deve ser maior que zero.");

		// Converts impulse into initial velocity
		speed = data.Impulse / settings.BallMass;

		float verticalRad = Mathf.DegToRad(data.VerticalAngle);
		float lateralRad = Mathf.DegToRad(data.LateralAngle);

		// Converts the angles into a 3D direction
		float x = Mathf.Sin(lateralRad) * Mathf.Cos(verticalRad);
		float y = Mathf.Sin(verticalRad);
		float z = -Mathf.Cos(lateralRad) * Mathf.Cos(verticalRad);

		Vector3 direction = new Vector3(x, y, z).Normalized();

		return direction * speed;
	}

}
