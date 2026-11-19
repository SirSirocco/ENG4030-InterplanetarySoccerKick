
using Godot;

public class KickController
{
	private readonly float maxChargeTime;

	private const float Angle = 25.0f;
	private const float MinSpeed = 8.0f;
	private const float MaxSpeed = 25.0f;

	public KickController(float chargeTime)
	{
		maxChargeTime = Mathf.Max(chargeTime, 0.001f);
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
}
