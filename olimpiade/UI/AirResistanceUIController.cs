using Godot;

public partial class AirResistanceUIController : PanelContainer
{
	private CheckBox resistanceCheckBox;
	private HSlider resistanceSlider;
	private Label resistanceLabel;

	private BallKick ball;

	public override void _Ready()
	{
		resistanceCheckBox = GetNode<CheckBox>(
            "VBoxContainer/AirResistanceCheckBox"
		);

		resistanceSlider = GetNode<HSlider>(
            "VBoxContainer/AirResistanceSlider"
		);

		resistanceLabel = GetNode<Label>(
            "VBoxContainer/AirResistanceLabel"
		);

		ball = GetNode<BallKick>("../../Ball");
		
		resistanceCheckBox.FocusMode = Control.FocusModeEnum.None;

		resistanceCheckBox.Toggled += OnResistanceToggled;
		resistanceSlider.ValueChanged += OnIntensityChanged;

		OnResistanceToggled(resistanceCheckBox.ButtonPressed);
		OnIntensityChanged(resistanceSlider.Value);
	}

	private void OnResistanceToggled(bool enabled)
	{
		ball.SetAirResistanceEnabled(enabled);
	}

	private void OnIntensityChanged(double value)
	{
		ball.SetAirResistanceIntensity((float)value);

		resistanceLabel.Text =
			$"Intensidade: {value:F2}";
	}
	
	public void SetIntensityFromPreset(float intensity)
	{
		resistanceSlider.Value = intensity;
	}
}
