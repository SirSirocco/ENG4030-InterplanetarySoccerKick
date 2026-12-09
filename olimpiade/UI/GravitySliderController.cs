using Godot;

public partial class GravitySliderController : PanelContainer
{
	private HSlider gravitySlider;
	private Label gravityLabel;
	private BallKick ball;

	public override void _Ready()
	{
		gravitySlider = GetNode<HSlider>(
            "VBoxContainer/GravitySlider"
		);

		gravityLabel = GetNode<Label>(
            "VBoxContainer/GravityLabel"
		);

		ball = GetNode<BallKick>("../../Ball");

		gravitySlider.ValueChanged += OnGravityChanged;

		OnGravityChanged(gravitySlider.Value);
	}

	private void OnGravityChanged(double value)
	{
		ball.SetGravity((float)value);

		gravityLabel.Text =
			$"Gravidade: {value:F2} m/s²";
	}
	
	// Chamado pelo PlanetManager quando um preset é selecionado.
	public void SetGravityFromPreset(float gravity)
	{
		gravitySlider.Value = gravity;
	}
}
