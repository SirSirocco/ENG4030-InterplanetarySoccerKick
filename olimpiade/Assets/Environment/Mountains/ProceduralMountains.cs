
using Godot;
using System;

public partial class ProceduralMountains : MeshInstance3D
{
	[Export] public float Radius { get; set; } = 12.0f;
	[Export] public float Height { get; set; } = 18.0f;
	[Export] public int Segments { get; set; } = 9;
	[Export] public int Seed { get; set; } = 1;
	[Export] public float Irregularity { get; set; } = 0.25f;

	public override void _Ready()
	{
		GenerateMountain();
	}

	private void GenerateMountain()
	{
		var random = new RandomNumberGenerator();
		random.Seed = (ulong)Seed;

		var surface = new SurfaceTool();
		surface.Begin(Mesh.PrimitiveType.Triangles);

		Vector3 peak = new Vector3(
			random.RandfRange(-Radius * 0.2f, Radius * 0.2f),
			Height,
			random.RandfRange(-Radius * 0.2f, Radius * 0.2f)
		);

		Vector3[] baseRing = new Vector3[Segments];
		Vector3[] upperRing = new Vector3[Segments];

		for (int i = 0; i < Segments; i++)
		{
			float angle = Mathf.Tau * i / Segments;
			float variation = random.RandfRange(
				1.0f - Irregularity,
				1.0f + Irregularity
			);

			float radius = Radius * variation;

			baseRing[i] = new Vector3(
				Mathf.Cos(angle) * radius,
				0,
				Mathf.Sin(angle) * radius
			);

			float upperRadius = radius * random.RandfRange(0.25f, 0.55f);

			upperRing[i] = new Vector3(
				Mathf.Cos(angle) * upperRadius,
				Height * random.RandfRange(0.35f, 0.65f),
				Mathf.Sin(angle) * upperRadius
			);
		}

		for (int i = 0; i < Segments; i++)
		{
			int next = (i + 1) % Segments;

			AddTriangle(surface, baseRing[i], baseRing[next], upperRing[i]);
			AddTriangle(surface, baseRing[next], upperRing[next], upperRing[i]);

			AddTriangle(surface, upperRing[i], upperRing[next], peak);
		}

		surface.GenerateNormals();
		Mesh = surface.Commit();

		//MaterialOverride = new StandardMaterial3D
		//{
			//AlbedoColor = new Color(0.32f, 0.42f, 0.28f),
			//Roughness = 1.0f
		//};
	}

	private void AddTriangle(
		SurfaceTool surface,
		Vector3 a,
		Vector3 b,
		Vector3 c)
	{
		surface.AddVertex(a);
		surface.AddVertex(b);
		surface.AddVertex(c);
	}
}
