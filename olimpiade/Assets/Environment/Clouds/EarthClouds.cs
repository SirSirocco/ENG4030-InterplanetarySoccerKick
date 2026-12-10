
using Godot;

public partial class EarthClouds : Node3D
{
	[Export] public float SkyDistance { get; set; } = 75.0f;
	[Export] public int CloudClusters { get; set; } = 10;

	[Export] public float MinHeight { get; set; } = 0.75f;
	[Export] public float MaxHeight { get; set; } = 0.98f;

	[Export] public float CloudScale { get; set; } = 3.5f;

	private Camera3D _camera;
	private Node3D _cloudRoot;
	private PlanetType _currentPlanet = PlanetType.Earth;

	public override void _Ready()
	{
		_camera = GetViewport().GetCamera3D();

		if (_camera == null)
		{
			GD.PushError("EarthClouds: câmera não encontrada.");
			return;
		}

		_cloudRoot = new Node3D
		{
			Name = "GeneratedEarthClouds"
		};

		_camera.AddChild(_cloudRoot);

		// Sombras suaves, posicionadas atrás e abaixo.
		GenerateCloudLayer(
			"CloudShadows",
			new Color("#D9D1D8"),
			0.88f,
			0.85f,
			-0.30f,
			-0.8f
		);

		// Camada principal: branco quente.
		GenerateCloudLayer(
			"CloudMain",
			new Color("#F5F1EB"),
			1.0f,
			1.0f,
			0.0f,
			0.0f
		);

		// Partes superiores iluminadas pelo pôr do sol.
		GenerateCloudLayer(
			"CloudHighlights",
			new Color("#FFF8EA"),
			0.72f,
			0.78f,
			0.25f,
			0.8f
		);

		_cloudRoot.Visible = _currentPlanet == PlanetType.Earth;
	}

	public void SetPlanet(PlanetType planet)
	{
		_currentPlanet = planet;

		if (_cloudRoot != null)
			_cloudRoot.Visible = planet == PlanetType.Earth;
	}

	private void GenerateCloudLayer(
		string layerName,
		Color color,
		float sizeMultiplier,
		float heightMultiplier,
		float verticalOffset,
		float depthOffset)
	{
		var rng = new RandomNumberGenerator
		{
			Seed = 3101
		};

		float halfHeight = SkyDistance *
			Mathf.Tan(Mathf.DegToRad(_camera.Fov * 0.5f));

		Vector2 viewport = GetViewport().GetVisibleRect().Size;

		float aspect = viewport.X /
			Mathf.Max(viewport.Y, 1.0f);

		float halfWidth = halfHeight * aspect;

		var sphere = new SphereMesh
		{
			Radius = 1.0f,
			Height = 2.0f,
			RadialSegments = 10,
			Rings = 6,
			Material = CreateCloudMaterial(color)
		};

		int blobsPerCluster = 9;
		int blobCount = CloudClusters * blobsPerCluster;

		var multiMesh = new MultiMesh
		{
			TransformFormat =
				MultiMesh.TransformFormatEnum.Transform3D,

			Mesh = sphere,
			InstanceCount = blobCount
		};

		int index = 0;

		for (int cluster = 0; cluster < CloudClusters; cluster++)
		{
			float centerX = rng.RandfRange(
				-halfWidth * 0.85f,
				halfWidth * 0.85f
			);

			float centerY = rng.RandfRange(
				halfHeight * MinHeight,
				halfHeight * MaxHeight
			);

			float clusterWidth =
				rng.RandfRange(2.0f, 3.4f) * CloudScale;

			float clusterHeight =
				rng.RandfRange(1.2f, 1.7f) * CloudScale;

			for (int blob = 0; blob < blobsPerCluster; blob++)
			{
				float x = centerX + rng.RandfRange(
					-clusterWidth,
					clusterWidth
				);

				float y = centerY + rng.RandfRange(
					-clusterHeight * 0.30f,
					clusterHeight * 0.30f
				);

				y += verticalOffset * CloudScale;

				float z = -SkyDistance + depthOffset;

				float sx = rng.RandfRange(1.2f, 1.9f)
					* sizeMultiplier * CloudScale;

				float sy = rng.RandfRange(0.55f, 0.85f)
					* sizeMultiplier * heightMultiplier
					* CloudScale;

				float sz = rng.RandfRange(0.35f, 0.60f)
					* sizeMultiplier * CloudScale;

				var basis = new Basis(
					Vector3.Right * sx,
					Vector3.Up * sy,
					Vector3.Back * sz
				);

				multiMesh.SetInstanceTransform(
					index,
					new Transform3D(
						basis,
						new Vector3(x, y, z)
					)
				);

				index++;
			}
		}

		var cloudInstance = new MultiMeshInstance3D
		{
			Name = layerName,
			Multimesh = multiMesh
		};

		_cloudRoot.AddChild(cloudInstance);
	}

	private StandardMaterial3D CreateCloudMaterial(Color color)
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
