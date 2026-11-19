using Godot;
using System;

public partial class BallKick : MeshInstance3D
{
	private Vector3 startPosition;
	private Vector3 velocity;
	
	private PhysicsSettings physicsSettings;
	private BallPhysics ballPhysics;

	private bool isMoving = false;
	private bool isCharging = false;

	private float ChargeTime = 0f;
	
	private const float Angle = 25.0f;

	private const float MinSpeed = 8.0f;
	private const float MaxSpeed = 25.0f;
	private const float MaxChargeTime = 2.0f;

	private ProgressBar ChargeBar;

	private CollisionHandler collisionHandler;
	
	private TrajectoryRenderer trajectoryRenderer;

	private const float BallRadius = 0.5f;
	private const float BounceFactor = 0.65f;
	
	private int BounceCount = 0;
	private const int MaxBounces = 3;
	private const float GroundBounceFactor = 0.60f;

	public override void _Ready()
	{
		physicsSettings = new PhysicsSettings();
		ballPhysics = new BallPhysics(physicsSettings);
		
		startPosition = GlobalPosition;

		ChargeBar = GetNode<ProgressBar>(
            "../CanvasLayer/ChargeBar"
		);

		ChargeBar.Value = 0;
		ChargeBar.Visible = false;

		MeshInstance3D leftBar = GetNode<MeshInstance3D>("../LeftBar");

		MeshInstance3D rightBar = GetNode<MeshInstance3D>("../RightBar");

		MeshInstance3D highBar = GetNode<MeshInstance3D>("../HighBar");

		collisionHandler = new CollisionHandler(
			leftBar,
			rightBar,
			highBar
		);
		
		MeshInstance3D trajectoryLine = GetNode<MeshInstance3D>("../TrajectoryLine");

		trajectoryRenderer = new TrajectoryRenderer(trajectoryLine);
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

		// Aplicar gravidade
		ballPhysics.ApplyGravity(ref velocity, dt);

		// Atualizar posição
		GlobalPosition = ballPhysics.CalculateNewPosition(
			GlobalPosition,
			velocity,
			dt
		);
		
		// Adicionar ponto para trajetória desenhada
		trajectoryRenderer.AddPoint(GlobalPosition);

		// Verificar colisão com as traves
		Vector3 ballPosition = GlobalPosition;

		collisionHandler.CheckGoalCollision(
			ref ballPosition,
			ref velocity
		);

		GlobalPosition = ballPosition;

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
		
		trajectoryRenderer.Clear();
		trajectoryRenderer.AddPoint(GlobalPosition);
		
		isMoving = true;

		GD.Print(
			"Chutou! Velocidade: ",
			speed.ToString("F1"),
            " m/s"
		);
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
		
		trajectoryRenderer.Clear();
	}
	
}
