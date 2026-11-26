public class PhysicsSettings
{
	public float Gravity { get; set; } = 9.81f;
	
	public float GroundBounceFactor { get; set; } = 0.60f;
	public float GoalBounceFactor { get; set; } = 0.65f;
	
	public float BallMass { get; set; } = 0.3582f;
	
	public bool AirResistanceEnabled { get; set; } = false;
	public float AirResistanceIntensity { get; set; } = 1.0f;
}
