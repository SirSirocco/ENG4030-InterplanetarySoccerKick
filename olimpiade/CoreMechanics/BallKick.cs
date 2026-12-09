using Godot;

public partial class BallKick : MeshInstance3D
{
	private Vector3 startPosition;
	private Vector3 velocity;
	
	private Basis startBasis;
	private float ballRadius = 0.15f;
	
	private PhysicsSettings physicsSettings;
	private BallPhysics ballPhysics;

	private bool isMoving = false;
	private bool isCharging = false;

	private float ChargeTime = 0f;
	private const float MaxChargeTime = 2.0f;

	private ProgressBar ChargeBar;

	private CollisionHandler collisionHandler;
	private GroundCollisionHandler groundCollisionHandler;
	
	private AirResistanceModel airResistanceModel;
	
	private TrajectoryRenderer trajectoryRenderer;
	
	private ExportTrajectory trajectoryExporter;
	
	private KickController kickController;
	private AimController aimController;
	
	private PythonDataReceiver pythonReceiver;
	
	// Modifica a gravidade, seguindo o slider(padrão: 9.8)
	public void SetGravity(float gravity)
	{
		physicsSettings.Gravity = gravity;
	}
	
	// Habilita/Desabilita resistência do ar(protótipo)
	public void SetAirResistanceEnabled(bool enabled)
	{
		physicsSettings.AirResistanceEnabled = enabled;
	}
	
	// Modifica a resistência do ar, seguindo o slider(padrão: 1.0)
	public void SetAirResistanceIntensity(float intensity)
	{
		physicsSettings.AirResistanceIntensity = intensity;
	}

	public override void _Ready()
	{
		physicsSettings = new PhysicsSettings();
		airResistanceModel = new AirResistanceModel(physicsSettings);
		ballPhysics = new BallPhysics(physicsSettings);
		groundCollisionHandler = new GroundCollisionHandler(physicsSettings);
		
		startPosition = GlobalPosition;
		
		startBasis = GlobalBasis;

		if (Mesh is SphereMesh sphereMesh)
		{
			float globalScaleX = GlobalTransform.Basis.X.Length();

			ballRadius = sphereMesh.Radius * globalScaleX;
		}

		ChargeBar = GetNode<ProgressBar>(
            "../CanvasLayer/ChargeBar"
		);

		ChargeBar.Value = 0;
		ChargeBar.Visible = false;

		MeshInstance3D leftBar = GetNode<MeshInstance3D>("../Goal/LeftBar");

		MeshInstance3D rightBar = GetNode<MeshInstance3D>("../Goal/RightBar");

		MeshInstance3D highBar = GetNode<MeshInstance3D>("../Goal/HighBar");

		collisionHandler = new CollisionHandler(
			leftBar,
			rightBar,
			highBar,
			physicsSettings
		);
		
		pythonReceiver = GetNode<PythonDataReceiver>(
			"../PythonDataReceiver"
		);
		
		pythonReceiver.KickReceived += OnPythonKickReceived;
		
		kickController = new KickController(MaxChargeTime, physicsSettings);
		aimController = GetNode<AimController>("../AimArrow");
		
		MeshInstance3D trajectoryLine = GetNode<MeshInstance3D>("../TrajectoryLine");

		trajectoryRenderer = new TrajectoryRenderer(trajectoryLine);
		
		trajectoryExporter = GetNode<ExportTrajectory>("../ExportTrajectory");
		trajectoryExporter.SetTrajectoryRenderer(trajectoryRenderer);
	}

	public override void _Process(double delta)
	{
		if (isCharging)
		{
			ChargeTime += (float)delta;

			ChargeTime = Mathf.Min(
				ChargeTime,
				MaxChargeTime
			);

			float chargePercentage = ChargeTime / MaxChargeTime;

			ChargeBar.Value = chargePercentage * 100.0;
			ChargeBar.Visible = true;

			aimController.SetCharge(chargePercentage);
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
		
		// T: iniciar chute teste
		if (key.Keycode == Key.T &&
			key.Pressed && !key.Echo &&
			!isMoving && !isCharging)
			{
				KickData testKick = new KickData
				{
					Impulse = 3.0f,
					VerticalAngle = 25.0f,
					LateralAngle = 20.0f
				};
				
				StartKick(testKick);
			}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!isMoving)
			return;

		float dt = (float)delta;

		// Aplicar gravidade
		ballPhysics.ApplyGravity(ref velocity, dt);
		
		// Aplicar resistência do ar(caso habilitado)
		airResistanceModel.ApplyResistance(ref velocity, dt);

		// Atualizar posição
		GlobalPosition = ballPhysics.CalculateNewPosition(
			GlobalPosition,
			velocity,
			dt
		);
		
		// Adicionar ponto para trajetória desenhada
		trajectoryRenderer.AddPoint(GlobalPosition, dt);

		// Verificar colisão com as traves
		Vector3 ballPosition = GlobalPosition;

		collisionHandler.CheckGoalCollision(
			ref ballPosition,
			ref velocity
		);

		GlobalPosition = ballPosition;
		ApplyRollingRotation(dt);

		// Verificar chão
		ballPosition = GlobalPosition;

		bool shouldStop = groundCollisionHandler.HandleGroundCollision(
			ref ballPosition,
			ref velocity,
			startPosition.Y
		);

		GlobalPosition = ballPosition;

		if (shouldStop)
		{
			isMoving = false;
			
			trajectoryExporter.SaveCSV();
			
			aimController.SetAimVisible(true);
			aimController.SetCharge(0f);
			aimController.ResetAim();
		}

	}

	
	private void StartKick()
	{
		Camera3D camera = GetViewport().GetCamera3D();

		// Vector3 direction = camera != null
		//	? -camera.GlobalBasis.Z
		//	: new Vector3(0, 0, -1);

		float speed;
		
		Vector3 direction = aimController.GetDirection();

		velocity = kickController.CalculateKickVelocity(
			ChargeTime,
			direction,
			out speed
		);

		trajectoryRenderer.Clear();
		trajectoryRenderer.AddPoint(GlobalPosition, 0f);

		isMoving = true;
		
		aimController.SetAimVisible(false);

		groundCollisionHandler.Reset();

		GD.Print(
			"Chutou! Velocidade: ",
			speed.ToString("F1"),
	        " m/s"
		);
	}
	
	private void StartKick(KickData data)
	{
		float speed;

		velocity = kickController.CalculateKickVelocity(data, out speed);

		trajectoryRenderer.Clear();
		trajectoryRenderer.AddPoint(GlobalPosition, 0f);

		isMoving = true;

		aimController.SetAimVisible(false);

		groundCollisionHandler.Reset();

		GD.Print(
			"Chute simulado! Impulso: ",
			data.Impulse.ToString("F2"),
			" N.s | Velocidade: ",
			speed.ToString("F2"),
			" m/s | Ângulo vertical: ",
			data.VerticalAngle,
			"° | Ângulo lateral: ",
			data.LateralAngle,
	        "°"
		);
	}



	// Reiniciar bola
	private void ResetBall()
	{
		GlobalPosition = startPosition;
		GlobalBasis = startBasis;
		velocity = Vector3.Zero;

		isMoving = false;
		isCharging = false;
		ChargeTime = 0f;
		
		aimController.SetCharge(0f);
		aimController.SetAimVisible(true);
		aimController.ResetAim();

		ChargeBar.Value = 0;
		ChargeBar.Visible = false;
		
		trajectoryRenderer.Clear();
		
		groundCollisionHandler.Reset();
	}
	
	
	private void ApplyRollingRotation(float delta)
	{
		// Considera somente o movimento horizontal.
		Vector3 horizontalVelocity = new Vector3(
			velocity.X,
			0,
			velocity.Z
		);

		float speed = horizontalVelocity.Length();

		if (speed < 0.01f || ballRadius <= 0)
			return;

		// Eixo perpendicular à direção do movimento.
		Vector3 rotationAxis =
			Vector3.Up.Cross(horizontalVelocity).Normalized();

		// Distância percorrida / raio = ângulo de rotação.
		float rotationAngle = (speed / ballRadius) * delta;

		// Aplica a rotação no espaço global.
		GlobalBasis = new Basis(rotationAxis, rotationAngle) * GlobalBasis;
	}

	
	private void OnPythonKickReceived(
	float impulse,
	float verticalAngle,
	float lateralAngle)
	{
		if (isMoving || isCharging)
		{
			GD.Print("Chute ignorado: bola ocupada.");
			return;
		}

		KickData data = new KickData
		{
			Impulse = impulse,
			VerticalAngle = verticalAngle,
			LateralAngle = lateralAngle
		};

		GD.Print("Chute recebido do Python!");

		StartKick(data);
	}
	
}
