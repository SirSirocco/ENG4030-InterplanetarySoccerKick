
using Godot;

public partial class JupiterClouds : Node3D
{
	[Export] public float Distance { get; set; } = 120.0f;
	[Export] public int BandCount { get; set; } = 7;
	[Export] public int SegmentsPerBand { get; set; } = 22;
	[Export] public float Irregularity { get; set; } = 0.18f;
	[Export] public float BandThickness { get; set; } = 0.055f;
	[Export] public float GreatRedSpotSize { get; set; } = 1.0f;

	[Export] public Color CreamColor { get; set; } =
		new Color("#EBD6B5");

	[Export] public Color GoldColor { get; set; } =
		new Color("#D5A477");

	[Export] public Color BrownColor { get; set; } =
		new Color("#A96F50");

	[Export] public Color DarkBrownColor { get; set; } =
		new Color("#87513F");

	[Export] public Color RedSpotColor { get; set; } =
		new Color("#A94F35");

	private Camera3D _camera;
	private Node3D _cloudRoot;

	public override void _Ready()
	{
		_camera = GetViewport().GetCamera3D();

		if (_camera == null)
		{
			GD.PushError(
                "JupiterClouds: nenhuma Camera3D encontrada."
			);
			return;
		}

		_cloudRoot = new Node3D
		{
			Name = "GeneratedJupiterAtmosphere"
		};

		AddChild(_cloudRoot);

		GenerateAtmosphere();
		UpdateCameraTransform();
	}

	public override void _Process(double delta)
	{
		if (_camera != null && _cloudRoot != null)
			UpdateCameraTransform();
	}

	private void UpdateCameraTransform()
	{
		// Mantém a atmosfera alinhada à câmera fixa.
		// A visibilidade continua herdada de JupiterEnvironment.
		_cloudRoot.GlobalTransform = _camera.GlobalTransform;
	}

	private void GenerateAtmosphere()
	{
		float halfHeight = Distance *
			Mathf.Tan(Mathf.DegToRad(_camera.Fov * 0.5f));

		Vector2 viewport =
			GetViewport().GetVisibleRect().Size;

		float aspect = viewport.X /
			Mathf.Max(viewport.Y, 1.0f);

		float halfWidth = halfHeight * aspect;

		Color[] palette =
		{
			CreamColor,
			GoldColor,
			BrownColor,
			CreamColor,
			DarkBrownColor,
			GoldColor,
			CreamColor
		};

		float[] verticalPositions =
		{
			0.78f,
			0.53f,
			0.28f,
			0.02f,
			-0.23f,
			-0.49f,
			-0.74f
		};

		int actualBands = Mathf.Min(
			BandCount,
			palette.Length
		);

		for (int i = 0; i < actualBands; i++)
		{
			CreateBand(
				halfWidth,
				halfHeight,
				verticalPositions[i],
				palette[i],
				4000 + i
			);
		}

		CreateGreatRedSpot(halfWidth, halfHeight);
	}

	private void CreateBand(
		float halfWidth,
		float halfHeight,
		float verticalPosition,
		Color color,
		int seed)
	{
		var rng = new RandomNumberGenerator
		{
			Seed = (ulong)seed
		};

		var sphere = new SphereMesh
		{
			Radius = 1.0f,
			Height = 2.0f,
			RadialSegments = 10,
			Rings = 6,
			Material = CreateMaterial(color)
		};

		var multiMesh = new MultiMesh
		{
			TransformFormat =
				MultiMesh.TransformFormatEnum.Transform3D,

			Mesh = sphere,
			InstanceCount = SegmentsPerBand
		};

		float totalWidth = halfWidth * 2.5f;
		float segmentWidth =
			totalWidth / SegmentsPerBand;

		for (int i = 0; i < SegmentsPerBand; i++)
		{
			float x = -halfWidth * 1.25f
				+ segmentWidth * (i + 0.5f);

			x += rng.RandfRange(
				-segmentWidth * Irregularity,
				segmentWidth * Irregularity
			);

			float y = verticalPosition * halfHeight;

			y += rng.RandfRange(
				-halfHeight * Irregularity * 0.10f,
				halfHeight * Irregularity * 0.10f
			);

			float sx = segmentWidth *
				rng.RandfRange(0.85f, 1.25f);

			float sy = halfHeight *
				BandThickness *
				rng.RandfRange(0.75f, 1.35f);

			float sz = 0.55f;

			var basis = new Basis(
				Vector3.Right * sx,
				Vector3.Up * sy,
				Vector3.Back * sz
			);

			multiMesh.SetInstanceTransform(
				i,
				new Transform3D(
					basis,
					new Vector3(x, y, -Distance)
				)
			);
		}

		var band = new MultiMeshInstance3D
		{
			Name = "AtmosphericBand_" + seed,
			Multimesh = multiMesh
		};

		_cloudRoot.AddChild(band);
	}

	private void CreateGreatRedSpot(
		float halfWidth,
		float halfHeight)
	{
		var spotMaterial = CreateMaterial(RedSpotColor);
		var spotMesh = new SphereMesh
		{
			Radius = 1.0f,
			Height = 2.0f,
			RadialSegments = 24,
			Rings = 12,
			Material = spotMaterial
		};

		var spot = new MeshInstance3D
		{
			Name = "GreatRedSpot",
			Mesh = spotMesh,

			Position = new Vector3(
				halfWidth * 0.36f,
				-halfHeight * 0.02f,
				-Distance + 0.5f
			),

			Scale = new Vector3(
				halfWidth * 0.13f * GreatRedSpotSize,
				halfHeight * 0.065f * GreatRedSpotSize,
				0.65f
			)
		};

		_cloudRoot.AddChild(spot);

		// Pequena camada interna para dar profundidade à mancha.
		var innerSpot = new MeshInstance3D
		{
			Name = "GreatRedSpotCenter",
			Mesh = spotMesh,

			Position = new Vector3(
				halfWidth * 0.36f,
				-halfHeight * 0.02f,
				-Distance + 0.35f
			),

			Scale = new Vector3(
				halfWidth * 0.075f * GreatRedSpotSize,
				halfHeight * 0.035f * GreatRedSpotSize,
				0.35f
			),

			MaterialOverride = CreateMaterial(
				new Color("#C27653")
			)
		};

		_cloudRoot.AddChild(innerSpot);
	}

	private StandardMaterial3D CreateMaterial(Color color)
	{
		return new StandardMaterial3D
		{
			AlbedoColor = color,
			ShadingMode =
				BaseMaterial3D.ShadingModeEnum.Unshaded,
			Roughness = 1.0f
		};
	}
}
