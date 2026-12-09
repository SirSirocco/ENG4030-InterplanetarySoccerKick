
using Godot;

public partial class PlanetManager : Node
{
	[Export] public NodePath GroundPath { get; set; }
	[Export] public NodePath WorldEnvironmentPath { get; set; }

	[Export]
	public Godot.Collections.Array<NodePath> MountainPaths { get; set; }
		= new();

	[Export] public NodePath GravityControllerPath { get; set; }
	
	[Export] public NodePath EarthObjectsPath { get; set; }

	private MeshInstance3D _ground;
	private WorldEnvironment _worldEnvironment;
	private MeshInstance3D[] _mountains;
	private GravitySliderController _gravityController;
	private Node3D _earthObjects;

	public override void _Ready()
	{
		_ground = GetNode<MeshInstance3D>(GroundPath);

		_worldEnvironment =
			GetNode<WorldEnvironment>(WorldEnvironmentPath);

		_mountains = new MeshInstance3D[MountainPaths.Count];

		for (int i = 0; i < MountainPaths.Count; i++)
		{
			_mountains[i] =
				GetNode<MeshInstance3D>(MountainPaths[i]);
		}
		
		_earthObjects = GetNode<Node3D>(EarthObjectsPath);
		
		_gravityController =
			GetNode<GravitySliderController>(GravityControllerPath);

		ApplyPreset(PlanetType.Earth);
	}

	public void ApplyPreset(PlanetType type)
	{
		PlanetPreset preset = PlanetPreset.Get(type);

		ApplyGroundColor(preset.GroundColor);
		ApplyMountainColor(preset.MountainColor);
		ApplySkyColors(preset);

		// Atualiza o slider e, consequentemente, a física.
		_gravityController.SetGravityFromPreset(preset.Gravity);
		
		_earthObjects.Visible = type == PlanetType.Earth;
		
		GD.Print($"Preset aplicado: {preset.Name}");
	}

	private void ApplyGroundColor(Color color)
	{
		var material = new StandardMaterial3D
		{
			AlbedoColor = color
		};

		_ground.MaterialOverride = material;
	}

	private void ApplyMountainColor(Color color)
	{
		foreach (MeshInstance3D mountain in _mountains)
		{
			mountain.MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = color
			};
		}
	}

	private void ApplySkyColors(PlanetPreset preset)
	{
		var environment = _worldEnvironment.Environment;

		if (environment == null)
		{
			GD.PushError("WorldEnvironment não possui Environment.");
			return;
		}

		environment.BackgroundMode = Godot.Environment.BGMode.Sky;

		if (environment.Sky == null)
			environment.Sky = new Sky();

		if (environment.Sky.SkyMaterial is not ProceduralSkyMaterial sky)
		{
			sky = new ProceduralSkyMaterial();
			environment.Sky.SkyMaterial = sky;
		}

		sky.SkyTopColor = preset.SkyTopColor;
		sky.SkyHorizonColor = preset.SkyHorizonColor;
		sky.GroundBottomColor = preset.GroundColor;
		sky.GroundHorizonColor = preset.SkyHorizonColor;
	}
}
