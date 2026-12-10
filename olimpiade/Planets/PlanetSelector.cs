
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
			
		// Evita que o dropdown capture o foco do teclado.
		_planetDropdown.FocusMode = Control.FocusModeEnum.None;

		_planetDropdown.ItemSelected += OnPlanetSelected;

		// Começa com a Terra selecionada
		_planetDropdown.Select(0);
	}

	private void OnPlanetSelected(long index)
	{
		if (index < 0 || index > 3)
			return;

		PlanetType selectedPlanet = (PlanetType)index;

		_planetManager.ApplyPreset(selectedPlanet);

		// Libera o foco da interface após a seleção
		_planetDropdown.ReleaseFocus();
		GetViewport().GuiReleaseFocus();
	}
}
