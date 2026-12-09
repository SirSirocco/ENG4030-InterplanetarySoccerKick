using Godot;

public class CollisionHandler
{
	private MeshInstance3D leftBar;
	private MeshInstance3D rightBar;
	private MeshInstance3D highBar;
	
	private readonly PhysicsSettings settings;

	private const float BallRadius = 0.15f;

	public CollisionHandler(
		MeshInstance3D left,
		MeshInstance3D right,
		MeshInstance3D high,
		PhysicsSettings physicsSettings)
		{
		leftBar = left;
		rightBar = right;
		highBar = high;

		settings = physicsSettings;
		}

	public void CheckGoalCollision(
		ref Vector3 ballPosition,
		ref Vector3 velocity)
	{
		CheckBoxCollision(
			leftBar.GlobalPosition,
			new Vector3(0.075f, 1.25f, 0.075f),
			ref ballPosition,
			ref velocity
		);

		CheckBoxCollision(
			rightBar.GlobalPosition,
			new Vector3(0.075f, 1.25f, 0.075f),
			ref ballPosition,
			ref velocity
		);

		CheckBoxCollision(
			highBar.GlobalPosition,
			new Vector3(3.575f, 0.075f, 0.075f),
			ref ballPosition,
			ref velocity
		);
	}

	private void CheckBoxCollision(
		Vector3 boxCenter,
		Vector3 halfSize,
		ref Vector3 ballPosition,
		ref Vector3 velocity)
	{
		Vector3 closestPoint = new Vector3(
			Mathf.Clamp(
				ballPosition.X,
				boxCenter.X - halfSize.X,
				boxCenter.X + halfSize.X
			),
			Mathf.Clamp(
				ballPosition.Y,
				boxCenter.Y - halfSize.Y,
				boxCenter.Y + halfSize.Y
			),
			Mathf.Clamp(
				ballPosition.Z,
				boxCenter.Z - halfSize.Z,
				boxCenter.Z + halfSize.Z
			)
		);

		Vector3 difference = ballPosition - closestPoint;

		if (difference.LengthSquared() >=
			BallRadius * BallRadius)
			return;

		Vector3 normal = difference.LengthSquared() > 0.0001f
			? difference.Normalized()
			: -velocity.Normalized();

		float impactSpeed = velocity.Dot(normal);

		if (impactSpeed < 0)
		{
			velocity -= 2f * impactSpeed * normal;
			velocity *= settings.GoalBounceFactor;
		}

		float distance = difference.Length();
		float penetration = BallRadius - distance;

		ballPosition += normal * (penetration + 0.01f);
	}
}
