
using Godot;

public enum PlanetType
{
	Earth,
	Mars,
	Moon,
	Jupiter
}

public sealed class PlanetPreset
{
	public string Name { get; set; }
	public Color GroundColor { get; set; }
	public Color SkyTopColor { get; set; }
	public Color SkyHorizonColor { get; set; }
	public Color MountainColor { get; set; }

	public float Gravity { get; set; }
	public float AirResistance { get; set; }

	public static PlanetPreset Get(PlanetType type)
	{
		return type switch
		{
			PlanetType.Earth => new PlanetPreset
			{
				Name = "Terra",
				GroundColor = new Color("#78905B"),
				SkyTopColor = new Color("#34466D"),
				SkyHorizonColor = new Color("#E58B70"),
				MountainColor = new Color("#526B48"),
				Gravity = 9.81f,
				AirResistance = 1.00f
			},

			PlanetType.Mars => new PlanetPreset
			{
				Name = "Marte",
				GroundColor = new Color("#B65F3D"),
				SkyTopColor = new Color("#704B65"),
				SkyHorizonColor = new Color("#E59A6A"),
				MountainColor = new Color("#8D4936"),
				Gravity = 3.71f,
				AirResistance = 0.013f
			},

			PlanetType.Moon => new PlanetPreset
			{
				Name = "Lua",
				GroundColor = new Color("#777777"),
				SkyTopColor = new Color("#101522"),
				SkyHorizonColor = new Color("#303744"),
				MountainColor = new Color("#555963"),
				Gravity = 1.62f,
				AirResistance = 0.0f
			},

			PlanetType.Jupiter => new PlanetPreset
			{
				Name = "Júpiter",
				GroundColor = new Color("#17191D"),
				SkyTopColor = new Color("#302B35"),
				SkyHorizonColor = new Color("#C47B55"),
				MountainColor = new Color("#8B5945"),
				Gravity = 24.79f,
				AirResistance = 0.131f
			},

			_ => Get(PlanetType.Earth)
		};
	}
}
