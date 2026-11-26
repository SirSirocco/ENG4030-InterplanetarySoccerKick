using Godot;

public partial class AimController : Node3D
{
	[Export]
	public float RotationSpeed { get; set; } = 1.5f;
	
	private Vector3 initialRotation;
	
	private Node3D ball;

	private MeshInstance3D arrowShaft;
	private MeshInstance3D arrowHead;

	private StandardMaterial3D arrowMaterial;

	private float charge = 0f;

	public override void _Ready()
	{
		ball = GetParent().GetNode<Node3D>("Ball");
		
		initialRotation = Rotation;
		
		arrowShaft = GetNode<MeshInstance3D>("ArrowShaft");
		arrowHead = GetNode<MeshInstance3D>("ArrowHead");

		arrowMaterial = new StandardMaterial3D();
		arrowMaterial.AlbedoColor = Colors.Green;
		arrowMaterial.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;

		arrowShaft.MaterialOverride = arrowMaterial;
		arrowHead.MaterialOverride = arrowMaterial;
	}

	public override void _Process(double delta)
	{
		GlobalPosition = ball.GlobalPosition + new Vector3(0, 0.48f, 0);
		
		float direction = 0f;

		if (Input.IsKeyPressed(Key.Q))
			direction += 1f;

		if (Input.IsKeyPressed(Key.E))
			direction -= 1f;

		RotationDegrees = new Vector3(
			0,
			RotationDegrees.Y + direction * RotationSpeed * (float)delta * 57.2958f,
			0
		);
		
		UpdateAppearance();
	}

	public void SetCharge(float value)
	{
		charge = Mathf.Clamp(value, 0f, 1f);
	}

	public Vector3 GetDirection()
	{
		return -GlobalBasis.Z.Normalized();
	}

	private void UpdateAppearance()
	{
		if (charge < 0.4f)
		{
			arrowMaterial.AlbedoColor = Colors.Green;
		}
		else if (charge < 0.75f)
		{
			arrowMaterial.AlbedoColor = Colors.Yellow;
		}
		else
		{
			arrowMaterial.AlbedoColor = Colors.Red;
		}

		float length = Mathf.Lerp(0.35f, 1.5f, charge);

		Scale = new Vector3(1f, 1f, length);
	}
	
	public void SetAimVisible(bool visible)
	{
		Visible = visible;
	}
	
	public void ResetAim()
	{
		Rotation = initialRotation;
	}
}
