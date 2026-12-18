
using Godot;
using System.Collections.Generic;

public partial class TrajectoryRenderer
{
	private MeshInstance3D trajectoryLine;
	private ImmediateMesh trajectoryMesh;
	private StandardMaterial3D trajectoryMaterial;

	private List<Vector3> trajectoryPoints = new();
	private List<float> timeStamps = new();

	private const float MinPointDistance = 0.05f;

	private float elapsedTime = 0f;

	public TrajectoryRenderer(MeshInstance3D line)
	{
		trajectoryLine = line;
		trajectoryMesh = new ImmediateMesh();

		trajectoryMaterial = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			AlbedoColor = new Color(1.0f, 0.45f, 0.0f)
		};

		trajectoryLine.Mesh = trajectoryMesh;
	}

	public void AddPoint(Vector3 position, float deltaTime)
	{
		// Time advances even when we do not store the position.
		elapsedTime += deltaTime;

		if (trajectoryPoints.Count > 0)
		{
			Vector3 lastPoint = trajectoryPoints[^1];

			if (position.DistanceTo(lastPoint) < MinPointDistance)
				return;
		}

		trajectoryPoints.Add(position);

		// The first point represents the initial instant.
		timeStamps.Add(
			trajectoryPoints.Count == 1 ? 0f : elapsedTime
		);

		UpdateTrajectory();
	}

	public void Clear()
	{
		trajectoryPoints.Clear();
		timeStamps.Clear();

		elapsedTime = 0f;

		trajectoryMesh.ClearSurfaces();
	}

	private void UpdateTrajectory()
	{
		trajectoryMesh.ClearSurfaces();

		if (trajectoryPoints.Count < 2)
			return;

		trajectoryMesh.SurfaceBegin(
			Mesh.PrimitiveType.LineStrip,
			trajectoryMaterial
		);

		foreach (Vector3 point in trajectoryPoints)
		{
			Vector3 localPoint = trajectoryLine.ToLocal(point);
			trajectoryMesh.SurfaceAddVertex(localPoint);
		}

		trajectoryMesh.SurfaceEnd();
	}

	public List<Vector3> GetTrajectoryPoints()
	{
		return trajectoryPoints;
	}

	public List<float> GetTimeStamps()
	{
		return timeStamps;
	}
}
