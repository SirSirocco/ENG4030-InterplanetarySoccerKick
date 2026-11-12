
using Godot;
using System;
using System.Collections.Generic;

public partial class BallKick : MeshInstance3D
{
	private Vector3 startPosition;
	private Vector3 velocity;

	private bool isMoving = false;
	private bool isCharging = false;

	private float ChargeTime = 0f;

	private const float Gravity = 9.81f;
	private const float Angle = 25.0f;

	private const float MinSpeed = 8.0f;
	private const float MaxSpeed = 25.0f;
	private const float MaxChargeTime = 2.0f;

	private ProgressBar ChargeBar;

	private MeshInstance3D LeftBar;
	private MeshInstance3D RightBar;
	private MeshInstance3D HighBar;
	
	private MeshInstance3D TrajectoryLine;
	private ImmediateMesh TrajectoryMesh;
	private StandardMaterial3D TrajectoryMaterial;
	
	private List<Vector3> TrajectoryPoints = new List<Vector3>();
	
	private const float MinPointDistance = 0.05f;

	private const float BallRadius = 0.5f;
	private const float BounceFactor = 0.65f;
	
	private int BounceCount = 0;
	private const int MaxBounces = 3;
	private const float GroundBounceFactor = 0.60f;

	public override void _Ready()
	{
		startPosition = GlobalPosition;

		ChargeBar = GetNode<ProgressBar>(
            "../CanvasLayer/ChargeBar"
		);

		ChargeBar.Value = 0;
		ChargeBar.Visible = false;

		LeftBar = GetNode<MeshInstance3D>("../LeftBar");
		RightBar = GetNode<MeshInstance3D>("../RightBar");
		HighBar = GetNode<MeshInstance3D>("../HighBar");
		
		TrajectoryLine = GetNode<MeshInstance3D>("../TrajectoryLine");
		
		TrajectoryMesh  = new ImmediateMesh();
		
		TrajectoryMaterial = new StandardMaterial3D();
		
		TrajectoryMaterial.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
		
		TrajectoryMaterial.AlbedoColor = new Color(1.0f, 0.45f, 0);
		
		TrajectoryLine.Mesh = TrajectoryMesh;
	}

	public override void _Process(double delta)
	{
		if (isCharging)
		{
			ChargeTime += (float)delta;
			ChargeTime = Mathf.Min(ChargeTime, MaxChargeTime);

			double Percentage =
				(ChargeTime / MaxChargeTime) * 100.0;

			ChargeBar.Value = Percentage;
			ChargeBar.Visible = true;
		}
	}

	public override void _UnhandledInput(InputEvent e)
	{
		if (e is not InputEventKey key)
			return;

		// ESPAÇO: carregar e chutar
		if (key.Keycode == Key.Space)
		{
			if (key.Pressed && !key.Echo &&
				!isMoving && !isCharging)
			{
				isCharging = true;
				ChargeTime = 0f;
			}
			else if (!key.Pressed && isCharging)
			{
				isCharging = false;
				ChargeBar.Visible = false;
				StartKick();
			}
		}

		// R: reiniciar
		if (key.Keycode == Key.R &&
			key.Pressed && !key.Echo)
		{
			ResetBall();
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!isMoving)
			return;

		float dt = (float)delta;

		// Gravidade
		velocity.Y -= Gravity * dt;

		// Movimento
		GlobalPosition += velocity * dt;
		
		// Registrar posição da bola
		if (
			TrajectoryPoints.Count == 0 ||
			GlobalPosition.DistanceTo(
				TrajectoryPoints[TrajectoryPoints.Count - 1]
			) >= MinPointDistance
		)
		{
			TrajectoryPoints.Add(GlobalPosition);
			UpdateTrajectory();
		}

		// Verificar colisão com as traves
		CheckGoalCollision();

		// Verificar chão
		
		if (GlobalPosition.Y <= startPosition.Y)
		{
			GlobalPosition = new Vector3(
				GlobalPosition.X,
				startPosition.Y,
				GlobalPosition.Z
			);

			if (BounceCount < MaxBounces)
			{
				// Contabiliza o quique
				BounceCount++;

				// Inverte a velocidade vertical
				velocity.Y = Mathf.Abs(velocity.Y)
							 * GroundBounceFactor;

				// Perde um pouco de velocidade horizontal
				velocity.X *= 0.80f;
				velocity.Z *= 0.80f;

				GD.Print("Quicou! Total: ", BounceCount);
			}
			else
			{
				// Para depois de três quiques
				velocity = Vector3.Zero;
				isMoving = false;
			}
}

	}

	private void StartKick()
	{
		float power = ChargeTime / MaxChargeTime;

		float speed = Mathf.Lerp(
			MinSpeed,
			MaxSpeed,
			power
		);

		// Direção da câmera
		Camera3D camera = GetViewport().GetCamera3D();

		Vector3 direction = camera != null
			? -camera.GlobalBasis.Z
			: new Vector3(0, 0, -1);

		direction.Y = 0;
		direction = direction.Normalized();

		// Velocidade inicial
		float angleRad = Mathf.DegToRad(Angle);

		velocity =
			direction * speed * Mathf.Cos(angleRad) +
			Vector3.Up * speed * Mathf.Sin(angleRad);
		
		BounceCount = 0;
		
		TrajectoryPoints.Clear();
		TrajectoryMesh.ClearSurfaces();

		TrajectoryPoints.Add(GlobalPosition);
		
		isMoving = true;

		GD.Print(
			"Chutou! Velocidade: ",
			speed.ToString("F1"),
            " m/s"
		);
	}

	// Verifica as três partes do gol
	private void CheckGoalCollision()
	{
		CheckBoxCollision(
			LeftBar.GlobalPosition,
			new Vector3(0.075f, 1.25f, 0.075f)
		);

		CheckBoxCollision(
			RightBar.GlobalPosition,
			new Vector3(0.075f, 1.25f, 0.075f)
		);

		CheckBoxCollision(
			HighBar.GlobalPosition,
			new Vector3(3.575f, 0.075f, 0.075f)
		);
	}

	// Detecta colisão entre esfera e caixa
	private void CheckBoxCollision(
		Vector3 boxCenter,
		Vector3 halfSize)
	{
		Vector3 closestPoint = new Vector3(
			Mathf.Clamp(
				GlobalPosition.X,
				boxCenter.X - halfSize.X,
				boxCenter.X + halfSize.X
			),
			Mathf.Clamp(
				GlobalPosition.Y,
				boxCenter.Y - halfSize.Y,
				boxCenter.Y + halfSize.Y
			),
			Mathf.Clamp(
				GlobalPosition.Z,
				boxCenter.Z - halfSize.Z,
				boxCenter.Z + halfSize.Z
			)
		);

		Vector3 difference = GlobalPosition - closestPoint;

		if (difference.LengthSquared() >=
			BallRadius * BallRadius)
			return;

		// Normal da colisão
		Vector3 normal = difference.LengthSquared() > 0.0001f
			? difference.Normalized()
			: -velocity.Normalized();

		// Refletir velocidade
		float impactSpeed = velocity.Dot(normal);

		if (impactSpeed < 0)
		{
			velocity -= 2f * impactSpeed * normal;
			velocity *= BounceFactor;
		}

		// Evitar que a bola fique presa na trave
		float distance = difference.Length();
		float penetration = BallRadius - distance;

		GlobalPosition += normal * (penetration + 0.01f);
	}

	// Reiniciar bola
	private void ResetBall()
	{
		GlobalPosition = startPosition;
		velocity = Vector3.Zero;

		isMoving = false;
		isCharging = false;
		ChargeTime = 0f;

		ChargeBar.Value = 0;
		ChargeBar.Visible = false;
		
		BounceCount = 0;
		
		TrajectoryPoints.Clear();
		TrajectoryMesh.ClearSurfaces();
	}
	
	private void UpdateTrajectory()
	{
	TrajectoryMesh.ClearSurfaces();

	if (TrajectoryPoints.Count < 2)
		return;

	TrajectoryMesh.SurfaceBegin(
		Mesh.PrimitiveType.LineStrip,
		TrajectoryMaterial
	);

	foreach (Vector3 point in TrajectoryPoints)
	{
		// Converter posição global para local
		Vector3 localPoint =
			TrajectoryLine.ToLocal(point);

		TrajectoryMesh.SurfaceAddVertex(localPoint);
	}

	TrajectoryMesh.SurfaceEnd();
	}
}
