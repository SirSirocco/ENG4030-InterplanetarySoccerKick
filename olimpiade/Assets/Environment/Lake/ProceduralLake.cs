
using Godot;

public partial class ProceduralLake : MeshInstance3D
{
	[Export] public float RadiusX { get; set; } = 18.0f;
	[Export] public float RadiusZ { get; set; } = 11.0f;
	[Export] public int Segments { get; set; } = 32;
	[Export] public int Seed { get; set; } = 42;
	[Export] public float Irregularity { get; set; } = 0.18f;

	public override void _Ready()
	{
		GenerateLake();
	}

	private void GenerateLake()
	{
		var random = new RandomNumberGenerator();
		random.Seed = (ulong)Seed;

		Vector3 center = Vector3.Zero;
		Vector3[] edge = new Vector3[Segments];

		for (int i = 0; i < Segments; i++)
		{
			float angle = Mathf.Tau * i / Segments;

			float variation = random.RandfRange(
				1.0f - Irregularity,
				1.0f + Irregularity
			);

			edge[i] = new Vector3(
				Mathf.Cos(angle) * RadiusX * variation,
				0,
				Mathf.Sin(angle) * RadiusZ * variation
			);
		}

		var surface = new SurfaceTool();
		surface.Begin(Mesh.PrimitiveType.Triangles);

		for (int i = 0; i < Segments; i++)
		{
			int next = (i + 1) % Segments;

			surface.AddVertex(center);
			surface.AddVertex(edge[next]);
			surface.AddVertex(edge[i]);
		}

		surface.GenerateNormals();
		Mesh = surface.Commit();
	
		GD.Print("Lago gerado! Vértices: ", Segments * 3);

		if (Mesh == null)
		{
			GD.PushError("Falha ao gerar a malha do lago.");
			return;
		}
	
		MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = new Color(0.10f, 0.38f, 0.43f),
			Roughness = 0.22f,
			Metallic = 0.15f,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled
		};
	}
}
