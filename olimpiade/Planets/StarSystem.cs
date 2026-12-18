using Godot;

public partial class StarSystem : Node3D
{
	[Export] public int MarsStarCount { get; set; } = 18;
	[Export] public int MoonStarCount { get; set; } = 110;
	[Export] public float SkyDistance { get; set; } = 80.0f;
	[Export] public Vector2 MarsSunScreenPosition { get; set; } = new(0.58f, 0.48f);
	[Export] public Vector2 MoonEarthScreenPosition { get; set; } = new(0.55f, 0.30f);
	[Export] public float MarsSunRadius { get; set; } = 0.95f;
	[Export] public float MoonEarthRadius { get; set; } = 1.65f;
	[Export] public float EarthSunRadius { get; set; } = 4.0f;

	[Export] public Vector2 EarthSunScreenPosition { get; set; }
	= new Vector2(0.08f, 0.55f);
	
	private Camera3D _camera;
	private Node3D _root;
	private MultiMeshInstance3D _stars;
	private MeshInstance3D _sun;
	private MeshInstance3D _sunHalo;
	private MeshInstance3D _earth;
	private PlanetType _currentPlanet = PlanetType.Earth;
	private MeshInstance3D _earthSun;
	private MeshInstance3D _earthSunHalo;

	public override void _Ready()
	{
		_camera = GetViewport().GetCamera3D();
		if (_camera == null)
		{
			GD.PushError("StarSystem: nenhuma Camera3D atual. Marque sua câmera como Current.");
			return;
		}

		_root = new Node3D { Name = "GeneratedSkyObjects" };
		_camera.AddChild(_root);

		CreateStars();
		CreateSun();
		CreateEarth();
		CreateEarthSun();
		SetPlanet(_currentPlanet);
	}

	public void SetPlanet(PlanetType planet)
	{
		_currentPlanet = planet;
		if (_root == null) return;

		bool mars = planet == PlanetType.Mars;
		bool moon = planet == PlanetType.Moon;
		bool earth = planet == PlanetType.Earth;
		
		_earthSun.Visible = earth;
		_earthSunHalo.Visible = earth;
		
		_stars.Visible = mars || moon;
		_sun.Visible = mars;
		_sunHalo.Visible = mars;
		_earth.Visible = moon;

		if (mars) RebuildStars(MarsStarCount, 2401);
		if (moon) RebuildStars(MoonStarCount, 2402);
	}

	private Vector3 ScreenPos(Vector2 normalized)
	{
		float halfH = SkyDistance * Mathf.Tan(Mathf.DegToRad(_camera.Fov * 0.5f));
		Vector2 size = GetViewport().GetVisibleRect().Size;
		float halfW = halfH * size.X / Mathf.Max(size.Y, 1.0f);
		return new Vector3(normalized.X * halfW, normalized.Y * halfH, -SkyDistance);
	}

	private void CreateStars()
	{
		var sphere = new SphereMesh
		{
			Radius = 1.0f, Height = 2.0f,
			RadialSegments = 6, Rings = 4,
			Material = Emissive(new Color(0.82f, 0.88f, 1.0f), 1.8f)
		};

		var mm = new MultiMesh
		{
			TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
			Mesh = sphere,
			InstanceCount = 0
		};

		_stars = new MultiMeshInstance3D { Name = "Stars", Multimesh = mm };
		_root.AddChild(_stars);
	}

	private void RebuildStars(int count, int seed)
	{
		var rng = new RandomNumberGenerator { Seed = (ulong)seed };
		float halfH = SkyDistance * Mathf.Tan(Mathf.DegToRad(_camera.Fov * 0.5f));
		Vector2 size = GetViewport().GetVisibleRect().Size;
		float halfW = halfH * size.X / Mathf.Max(size.Y, 1.0f);

		MultiMesh mm = _stars.Multimesh;
		mm.InstanceCount = count;

		for (int i = 0; i < count; i++)
		{
			float x = rng.RandfRange(-halfW * 0.96f, halfW * 0.96f);
			float y = rng.RandfRange(-halfH * 0.92f, halfH * 0.92f);
			float z = -SkyDistance + rng.RandfRange(-1.5f, 1.5f);
			float s = rng.RandfRange(0.035f, 0.085f);

			var basis = new Basis(Vector3.Right * s, Vector3.Up * s, Vector3.Back * s);
			mm.SetInstanceTransform(i, new Transform3D(basis, new Vector3(x, y, z)));
		}
	}

	private void CreateSun()
	{
		_sun = new MeshInstance3D
		{
			Name = "MarsSun",
			Mesh = new SphereMesh
			{
				Radius = 1.0f, Height = 2.0f, RadialSegments = 24, Rings = 12,
				Material = Emissive(new Color(1.0f, 0.48f, 0.16f), 2.8f)
			},
			Position = ScreenPos(MarsSunScreenPosition),
			Scale = Vector3.One * MarsSunRadius
		};
		_root.AddChild(_sun);

		_sunHalo = new MeshInstance3D
		{
			Name = "MarsSunHalo",
			Mesh = new SphereMesh
			{
				Radius = 1.0f, Height = 2.0f, RadialSegments = 20, Rings = 10,
				Material = new StandardMaterial3D
				{
					AlbedoColor = new Color(1.0f, 0.30f, 0.08f, 0.20f),
					ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
					Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
					EmissionEnabled = true,
					Emission = new Color(1.0f, 0.20f, 0.04f),
					EmissionEnergyMultiplier = 0.45f
				}
			},
			Position = _sun.Position,
			Scale = Vector3.One * MarsSunRadius * 1.75f
		};
		_root.AddChild(_sunHalo);
	}

	private void CreateEarth()
	{
		var shader = new Shader
		{
			Code = @"
			shader_type spatial;
			render_mode unshaded;

			float hash(vec2 p) {
			    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
			}
			float noise2d(vec2 p) {
			    vec2 i = floor(p);
			    vec2 f = fract(p);
			    vec2 u = f * f * (3.0 - 2.0 * f);
			    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
			               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
			}
			float fbm(vec2 p) {
			    float v = 0.0;
			    float a = 0.5;
			    for (int i = 0; i < 4; i++) {
			        v += noise2d(p) * a;
			        p *= 2.0;
			        a *= 0.5;
			    }
			    return v;
			}
			void fragment() {
			    vec2 p = vec2(UV.x * 7.0, UV.y * 3.5);
			    float land = smoothstep(0.48, 0.56, fbm(p));
			    float dry = smoothstep(0.58, 0.76, fbm(p * 2.2 + 13.0));
			    vec3 ocean = vec3(0.025, 0.20, 0.62);
			    vec3 green = vec3(0.12, 0.43, 0.18);
			    vec3 desert = vec3(0.48, 0.38, 0.20);
			    vec3 continents = mix(green, desert, dry);
			    vec3 base = mix(ocean, continents, land);
			    float clouds = smoothstep(0.70, 0.82, fbm(p * 3.0 + 29.0)) * 0.55;
			    ALBEDO = mix(base, vec3(0.92, 0.96, 1.0), clouds);
			    EMISSION = ALBEDO * 0.16;
			}
			"
		};

		_earth = new MeshInstance3D
		{
			Name = "EarthInMoonSky",
			Mesh = new SphereMesh
			{
				Radius = 1.0f, Height = 2.0f,
				RadialSegments = 48, Rings = 24,
				Material = new ShaderMaterial { Shader = shader }
			},
			Position = ScreenPos(MoonEarthScreenPosition),
			Scale = Vector3.One * MoonEarthRadius,
			RotationDegrees = new Vector3(8.0f, -25.0f, 0.0f)
		};
		_root.AddChild(_earth);
	}
	
	private void CreateEarthSun()
	{
		float sunDistance = 65.0f;

		// Computes the camera's actual framing at that distance.
		float halfHeight = sunDistance *
			Mathf.Tan(Mathf.DegToRad(_camera.Fov * 0.5f));

		Vector2 viewport = GetViewport().GetVisibleRect().Size;

		float halfWidth = halfHeight *
			viewport.X / Mathf.Max(viewport.Y, 1.0f);

		// Position relative to the screen.
		Vector3 sunPosition = new Vector3(
			EarthSunScreenPosition.X * halfWidth,
			EarthSunScreenPosition.Y * halfHeight,
			-sunDistance
		);

		var sunColor = new Color("#FFF0B0");

		_earthSun = new MeshInstance3D
		{
			Name = "EarthSun",

			Mesh = new SphereMesh
			{
				Radius = 1.0f,
				Height = 2.0f,
				RadialSegments = 32,
				Rings = 16,
				Material = Emissive(sunColor, 2.0f)
			},

			Position = sunPosition,
			Scale = Vector3.One * EarthSunRadius
		};

		_root.AddChild(_earthSun);

		_earthSunHalo = new MeshInstance3D
		{
			Name = "EarthSunHalo",

			Mesh = new SphereMesh
			{
				Radius = 1.0f,
				Height = 2.0f,
				RadialSegments = 24,
				Rings = 12,
				Material = new StandardMaterial3D
				{
					AlbedoColor = new Color(1.0f, 0.82f, 0.48f, 0.16f),
					ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
					Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
					EmissionEnabled = true,
					Emission = new Color(1.0f, 0.72f, 0.32f),
					EmissionEnergyMultiplier = 0.7f
				}
			},

			Position = sunPosition,
			Scale = Vector3.One * EarthSunRadius * 1.5f
		};

		_root.AddChild(_earthSunHalo);

		GD.Print("Sol criado!");
		GD.Print("Posição: ", sunPosition);
		GD.Print("Distância: ", sunDistance);
	}

	private StandardMaterial3D Emissive(Color color, float energy)
	{
		return new StandardMaterial3D
		{
			AlbedoColor = color,
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			EmissionEnabled = true,
			Emission = color,
			EmissionEnergyMultiplier = energy
		};
	}
}
