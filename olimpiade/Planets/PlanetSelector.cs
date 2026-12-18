
using Godot;

public partial class PlanetSelector : Control
{
	[Export]
	public NodePath PlanetManagerPath { get; set; }
		= new NodePath("../../PlanetManager");

	private OptionButton _planetDropdown;
	private PlanetManager _planetManager;

	public override void _Ready()
	{
		_planetDropdown =
		GetNode<OptionButton>("OptionButton");

		_planetManager =
			GetNode<PlanetManager>(PlanetManagerPath);
			
		// Prevents the dropdown from capturing keyboard focus.
		_planetDropdown.FocusMode = Control.FocusModeEnum.None;

		_planetDropdown.ItemSelected += OnPlanetSelected;

		// Starts with Earth selected
		_planetDropdown.Select(0);
	}

	private void OnPlanetSelected(long index)
	{
		if (index < 0 || index > 3)
			return;

		PlanetType selectedPlanet = (PlanetType)index;

		_planetManager.ApplyPreset(selectedPlanet);

		// Releases the UI focus after the selection
		_planetDropdown.ReleaseFocus();
		GetViewport().GuiReleaseFocus();
	}
}
