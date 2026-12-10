
using Godot;

public partial class PlanetManager : Node
{
	[Export] public NodePath GroundPath { get; set; }
	[Export] public NodePath WorldEnvironmentPath { get; set; }

	[Export] public NodePath GravityControllerPath { get; set; }
	
	[Export] public NodePath PlanetObjectsPath { get; set; }
	[Export] public NodePath PlanetEnvironmentsPath { get; set; }
	
	[Export] public NodePath StarSystemPath { get; set; }
	
	[Export] public NodePath EarthCloudsPath { get; set; }
	
	[Export] public NodePath AirResistanceControllerPath { get; set; }

	private MeshInstance3D _ground;
	private WorldEnvironment _worldEnvironment;
	private GravitySliderController _gravityController;
	private Node3D _planetObjects;
	private Node3D _planetEnvironments;
	private StarSystem _starSystem;
	private EarthClouds _earthClouds;
	private AirResistanceUIController _airResistanceController;

	public override void _Ready()
	{
		_ground = GetNode<MeshInstance3D>(GroundPath);

		_worldEnvironment =
			GetNode<WorldEnvironment>(WorldEnvironmentPath);
		
		_planetObjects = GetNode<Node3D>(PlanetObjectsPath);
		_planetEnvironments = GetNode<Node3D>(PlanetEnvironmentsPath);
		
		_starSystem = GetNode<StarSystem>(StarSystemPath);
		
		_earthClouds = GetNode<EarthClouds>(EarthCloudsPath);
		
		_gravityController =
			GetNode<GravitySliderController>(GravityControllerPath);
		
		_airResistanceController = GetNode<AirResistanceUIController>(AirResistanceControllerPath);
		
		ApplyPreset(PlanetType.Earth);
	}

	public void ApplyPreset(PlanetType type)
	{
		PlanetPreset preset = PlanetPreset.Get(type);
		
		// Primeiro, troca os grupos visuais.
		ApplyPlanetVisibility(type);
		
		ApplyGroundColor(preset.GroundColor);
		ApplyMountainColor(type, preset.MountainColor);
		ApplySkyColors(preset);

		// Atualiza o slider e, consequentemente, a física.
		_gravityController.SetGravityFromPreset(preset.Gravity);
		
		_airResistanceController.SetIntensityFromPreset(preset.AirResistance);
		
		_starSystem.SetPlanet(type);
		
		_earthClouds.SetPlanet(type);
		
		GD.Print($"Preset aplicado: {preset.Name}");
	}
	
	private void ApplyPlanetVisibility(PlanetType type)
	{
		// Esconde todos os grupos de objetos.
		foreach (Node child in _planetObjects.GetChildren())
		{
			if (child is Node3D node)
				node.Visible = false;
		}

		// Esconde todos os ambientes.
		foreach (Node child in _planetEnvironments.GetChildren())
		{
			if (child is Node3D node)
				node.Visible = false;
		}

		string objectName = type switch
		{
			PlanetType.Earth => "EarthObjects",
			PlanetType.Mars => "MarsObjects",
			PlanetType.Moon => "MoonObjects",
			PlanetType.Jupiter => "JupiterObjects",
			_ => ""
		};

		string environmentName = type switch
		{
			PlanetType.Earth => "EarthEnvironment",
			PlanetType.Mars => "MarsEnvironment",
			PlanetType.Moon => "MoonEnvironment",
			PlanetType.Jupiter => "JupiterEnvironment",
			_ => ""
		};

		// Ativa os objetos, se existirem.
		if (objectName != "")
		{
			Node3D objects = _planetObjects.GetNodeOrNull<Node3D>(objectName);

			if (objects != null)
				objects.Visible = true;
			else
				GD.PushWarning($"Grupo de objetos não encontrado: {objectName}");
		}

		// Ativa o ambiente, se existir.
		if (environmentName != "")
		{
			Node3D environment = _planetEnvironments.GetNodeOrNull<Node3D>(environmentName);

			if (environment != null)
				environment.Visible = true;
			else
				GD.PushWarning($"Ambiente não encontrado: {environmentName}");
		}

		GD.Print($"Visibilidade atualizada para: {type}");
	}

	private void ApplyGroundColor(Color color)
	{
		var material = new StandardMaterial3D
		{
			AlbedoColor = color
		};

		_ground.MaterialOverride = material;
	}

	private void ApplyMountainColor(PlanetType type, Color color)
	{
		string environmentName = type switch
		{
			PlanetType.Earth => "EarthEnvironment",
			PlanetType.Mars => "MarsEnvironment",
			PlanetType.Moon => "MoonEnvironment",
			PlanetType.Jupiter => "JupiterEnvironment",
			_ => ""
		};

		if (environmentName == "")
			return;

		Node3D selectedEnvironment =
			_planetEnvironments.GetNodeOrNull<Node3D>(environmentName);

		if (selectedEnvironment == null)
		{
			GD.PushWarning($"Ambiente não encontrado: {environmentName}");
			return;
		}

		Node mountains = selectedEnvironment.GetNodeOrNull("Mountains");

		if (mountains == null)
		{
			GD.Print($"O ambiente {environmentName} não possui Mountains. Pulando alteração de cor.");
			return;
		}

		ApplyColorRecursively(mountains, color);
	}

	private void ApplyColorRecursively(Node node, Color color)
	{
		if (node is MeshInstance3D meshInstance)
		{
			var material = new StandardMaterial3D
			{
				AlbedoColor = color,
				Roughness = 1.0f
			};

			meshInstance.MaterialOverride = material;
		}

		foreach (Node child in node.GetChildren())
		{
			ApplyColorRecursively(child, color);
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
