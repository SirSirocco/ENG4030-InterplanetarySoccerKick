using Godot;
using System;

public partial class CameraController : Camera3D
{
	[Export]
	public float RotationSpeed { get; set; } = 1.5f;
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		float direction = 0;
		
		if (Input.IsKeyPressed(Key.Q)) {
			direction += 1;
		}
		
		if (Input.IsKeyPressed(Key.E)) {
			direction -= 1;
		}
		
		RotateY(direction * RotationSpeed * (float)delta);
	}
}
