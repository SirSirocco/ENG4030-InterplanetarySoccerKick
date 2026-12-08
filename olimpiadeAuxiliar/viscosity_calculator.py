from pathlib import Path

from molar_mass import MolarMass
from planetary_atmospheres import PlanetaryAtmospheres
from sutherland import CalculatorSingleGas, Sutherland
from wilke import CalculatorMixtureViscosity, CalculatorWilke

ATOMIC_WEIGHTS_CSV = Path(__file__).with_name("atomic_weights.csv")
ATMOSPHERES_CSV = Path(__file__).with_name("atmospheres.csv")
CELESTIAL_BODIES_CSV = Path(__file__).with_name("celestial_bodies.csv")
SUTHERLAND_CSV = Path(__file__).with_name("sutherland.csv")


if __name__ == "__main__":
    sutherland: CalculatorSingleGas = Sutherland(SUTHERLAND_CSV)
    molar_mass: MolarMass = MolarMass(ATOMIC_WEIGHTS_CSV)
    calculator_mixture: CalculatorMixtureViscosity = CalculatorWilke()
    planetary_atmospheres = PlanetaryAtmospheres(CELESTIAL_BODIES_CSV, ATMOSPHERES_CSV)
    atmospheres = planetary_atmospheres.get_planetary_atmospheres()

    formulas = list(next(iter(atmospheres.values()))["composition"])
    masses = molar_mass.calculate_molar_mass(formulas)
    print(f"{'Species':<20} | {'Molar mass (g/mol)':<20}")
    print("-" * 43)
    for formula, mass in masses.items():
        print(f"{formula:<20} | {mass:<20.3f}")

    print()
    print(f"{'Planet':<20} | {'Temp (K)':<10} | {'Viscosity (uPa*s)':<20}")
    print("-" * 56)
    for body, atmosphere in atmospheres.items():
        total_fraction = 0.0
        for fraction in atmosphere["composition"].values():
            total_fraction += fraction
        if total_fraction == 0.0:
            continue
        temp_k = atmosphere["temperature_k"]
        mu_pure = sutherland.calculate_viscosity(temp_k)
        mu_mix = calculator_mixture.calculate_mixture_viscosity(
            atmosphere["composition"], mu_pure, masses
        )
        label = f"{body} ({atmosphere['temperature']})"
        print(f"{label:<20} | {temp_k:<10.2f} | {mu_mix:<20.2f}")
