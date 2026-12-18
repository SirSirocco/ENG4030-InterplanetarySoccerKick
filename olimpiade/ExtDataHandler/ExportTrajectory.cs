using Godot;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using RJCP.IO.Ports;
using System.Text;

public partial class ExportTrajectory : Node
{
	private TrajectoryRenderer trajectoryRenderer;
	
	private List<Vector3> pointHolder = new List<Vector3>();
	
	private List<float[]> Data2D = new List<float[]>();
	
	private List<float[]> TransformedData = new List<float[]>();
	
	private List<float> timeStamps = new List<float>();
	
	private const float L1 = 0.15f;
	private const float L2 = 0.125f;
	
	private SerialPortStream serialPort;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		serialPort = new SerialPortStream("COM7", 9600);
		serialPort.Open();
	}
	
	public void SetTrajectoryRenderer(TrajectoryRenderer renderer)
	{
		trajectoryRenderer = renderer;
	}
	
	public void ConvertTo2D() {
		GD.Print("ConvertTo2D foi chamado!");
		GD.Print("Pontos encontrados: ", trajectoryRenderer.GetTrajectoryPoints().Count);
		pointHolder = trajectoryRenderer.GetTrajectoryPoints();
		timeStamps = trajectoryRenderer.GetTimeStamps();
		
		Data2D.Clear();
		
		if (pointHolder.Count == 0)
		{
			return;
		}
		
		if (timeStamps.Count != pointHolder.Count)
		{
			GD.PrintErr("Quantidade de timestamps diferente da quantidade de pontos!");
			return;
		}
		
		for (int i = 0; i < pointHolder.Count; i++)
		{
			Data2D.Add(new float[3]);
			Data2D[i][2] = timeStamps[i];
		}
		
		float initialY = pointHolder[0].Y;
		float lastDistance = 0f;
		float lastX = pointHolder[0].X;
		float lastZ = pointHolder[0].Z;
		
		for (int i = 0; i < pointHolder.Count; i++)
		{
			float x = pointHolder[i].X;
			float y = pointHolder[i].Y;
			float z = pointHolder[i].Z;

			if (i > 0)
			{
				float dx = x - lastX;
				float dz = z - lastZ;

				float segmentDistance = Mathf.Sqrt(dx * dx + dz * dz);
				lastDistance += segmentDistance;
			}

			Data2D[i][0] = lastDistance;
			Data2D[i][1] = y - initialY;

			lastX = x;
			lastZ = z;
		}
		
	}
	
	private Vector2 TransformF(Vector2 point, float a)
	{
		float newX = a * point.X - (L1 + L2);
		float newY = a * point.Y;

		return new Vector2(newX, newY);
	}
	
	private Vector2 TransformG(Vector2 point)
	{
		float radius = point.Length();

		float maxRadius = L1 + L2;
		float minRadius = L1 - L2;

		// Point is already inside the reachable region
		if (radius >= minRadius && radius <= maxRadius)
			return point;

		// Point exceeds the maximum range
		if (radius > maxRadius)
			return point.Normalized() * maxRadius;

		// Point is too close to the origin
		if (radius > 0.000001f)
			return point.Normalized() * minRadius;

		// Special case: point exactly at the origin
		return new Vector2(minRadius, 0);
	}
	
	public void TransformTrajectory()
	{
		TransformedData.Clear();

		if (Data2D.Count == 0)
		{
			GD.PrintErr("Não existem dados para transformar!");
			return;
		}

		if (L1 <= L2 || L2 <= 0)
		{
			GD.PrintErr("Comprimentos dos braços inválidos!");
			return;
		}

		// 1. Find the largest radius of the original trajectory
		float maxTrajectoryRadius = 0f;

		foreach (float[] point in Data2D)
		{
			float x = point[0];
			float y = point[1];

			float radius = Mathf.Sqrt(x * x + y * y);

			maxTrajectoryRadius = Mathf.Max(
				maxTrajectoryRadius,
				radius
			);
		}

		if (maxTrajectoryRadius <= 0.000001f)
		{
			GD.PrintErr("Trajetória sem deslocamento.");
			return;
		}

		// 2. Compute the scale factor
		float a = (L1 + L2) / maxTrajectoryRadius;

		GD.Print("Fator de escala a: ", a);

		// 3. Apply f and then g to each point
		foreach (float[] point in Data2D)
		{
			Vector2 originalPoint = new Vector2(
				point[0],
				point[1]
			);

			Vector2 transformedPoint = TransformF(originalPoint, a);

			transformedPoint = TransformG(transformedPoint);

			// Store transformed X, transformed Y and original time
			TransformedData.Add(new float[]
			{
				transformedPoint.X,
				transformedPoint.Y,
				point[2]
			});
		}

		GD.Print("Trajetória transformada: ", TransformedData.Count, " pontos.");
	}
	
	public void SendSerial()
	{
		if (serialPort == null || !serialPort.IsOpen)
		{
			GD.PrintErr("Porta serial não está aberta!");
			return;
		}

		for (int i = 0; i < TransformedData.Count; i++)
		{
			float xCm = TransformedData[i][0] * 100f;
			float yCm = TransformedData[i][1] * 100f;

			// Interval between this point and the next one.
			float intervalSeconds = 0f;

			if (i < TransformedData.Count - 1)
			{
				intervalSeconds =
					TransformedData[i + 1][2] - TransformedData[i][2];
			}

			uint delayMs = (uint)Mathf.Max(
				0,
				Mathf.RoundToInt(intervalSeconds * 1000f)
			);

			string message =
				xCm.ToString("F3", CultureInfo.InvariantCulture) + "," +
				yCm.ToString("F3", CultureInfo.InvariantCulture) + "," +
				delayMs.ToString(CultureInfo.InvariantCulture);

			serialPort.WriteLine(message);
		}

		serialPort.WriteLine("END");

		GD.Print("Trajetória enviada pela serial!");
	}
	
	public void SaveCSV()
	{
		ConvertTo2D();

		if (Data2D.Count == 0)
		{
			GD.PrintErr("Não há dados para exportar.");
			return;
		}

		TransformTrajectory();
		PrintTrajectoryData();

		if (TransformedData.Count == 0)
		{
			GD.PrintErr("Não foi possível transformar a trajetória.");
			return;
		}
		
		string path = ProjectSettings.GlobalizePath("res://trajectory.csv");
		
		
		try
		{
			using (StreamWriter writer = new StreamWriter(path, false))
			{
				writer.WriteLine("X,Y,Time");

				foreach (float[] point in TransformedData)
				{
					string line =
						point[0].ToString("F3", CultureInfo.InvariantCulture) + "," +
						point[1].ToString("F3", CultureInfo.InvariantCulture) + "," +
						point[2].ToString("F3", CultureInfo.InvariantCulture);

					writer.WriteLine(line);
				}
			}

			GD.Print("CSV salvo em: ", path);

			SendSerial();
		}
		catch (Exception e)
		{
			GD.PrintErr("Erro ao salvar CSV: ", e.Message);
		}
	}
	
	public void PrintTrajectoryData()
	{
		for (int i = 0; i < TransformedData.Count; i++)
		{
			float xCm = TransformedData[i][0] * 100f;
			float yCm = TransformedData[i][1] * 100f;

			float delayMs = 0f;

			if (i < TransformedData.Count - 1)
			{
				delayMs = (
					TransformedData[i + 1][2] -
					TransformedData[i][2]
				) * 1000f;
			}

			GD.Print(
				$"Ponto {i}: X={xCm:F2} cm, " +
				$"Y={yCm:F2} cm, " +
				$"Intervalo={delayMs:F0} ms"
			);
		}
	}
	
	public override void _ExitTree()
	{
		if (serialPort != null && serialPort.IsOpen)
			serialPort.Close();
	}
}
