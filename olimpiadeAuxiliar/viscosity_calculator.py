import csv
from pathlib import Path

from molar_mass import MolarMass
from sutherland import CalculatorSingleGas, Sutherland
from wilke import CalculatorMixtureViscosity, CalculatorWilke

# ==============================================================================
# SYMBOLIC CONSTANTS
# ==============================================================================

ATOMIC_WEIGHTS_CSV = Path(__file__).with_name("atomic_weights.csv")
CELESTIAL_BODIES_CSV = Path(__file__).with_name("celestial_bodies.csv")
SUTHERLAND_CSV = Path(__file__).with_name("sutherland.csv")

# Volume/mole fractions by species: N2, O2, Ar, CO2, H2, He, CH4
COMPOSITIONS = {
    "Venus": {
        "N2": 0.0350,
        "O2": 0.0000,
        "Ar": 0.0000,
        "CO2": 0.9650,
        "H2": 0.000,
        "He": 0.000,
        "CH4": 0.000,
    },
    "Earth": {
        "N2": 0.7808,
        "O2": 0.2095,
        "Ar": 0.0093,
        "CO2": 0.0004,
        "H2": 0.000,
        "He": 0.000,
        "CH4": 0.000,
    },
    "Mars": {
        "N2": 0.0270,
        "O2": 0.0013,
        "Ar": 0.0160,
        "CO2": 0.9532,
        "H2": 0.000,
        "He": 0.000,
        "CH4": 0.000,
    },
    "Jupiter": {
        "N2": 0.0000,
        "O2": 0.0000,
        "Ar": 0.0000,
        "CO2": 0.0000,
        "H2": 0.898,
        "He": 0.102,
        "CH4": 0.000,
    },
    "Saturn": {
        "N2": 0.0000,
        "O2": 0.0000,
        "Ar": 0.0000,
        "CO2": 0.0000,
        "H2": 0.963,
        "He": 0.033,
        "CH4": 0.000,
    },
    "Uranus": {
        "N2": 0.0000,
        "O2": 0.0000,
        "Ar": 0.0000,
        "CO2": 0.0000,
        "H2": 0.825,
        "He": 0.152,
        "CH4": 0.023,
    },
    "Neptune": {
        "N2": 0.0000,
        "O2": 0.0000,
        "Ar": 0.0000,
        "CO2": 0.0000,
        "H2": 0.800,
        "He": 0.190,
        "CH4": 0.015,
    },
}


# ==============================================================================
# COMPUTATION FUNCTIONS
# ==============================================================================


def load_temperatures(
    path: Path = CELESTIAL_BODIES_CSV,
) -> dict[str, dict[str, float | str]]:
    """Map each body to its temperature level and temperature in kelvin.

    ``temperature`` is ``SURFACE`` or ``1 BAR``. Bodies marked ``N/A`` are omitted.
    """
    temperatures = {}
    with path.open(newline="", encoding="utf-8") as handle:
        for row in csv.DictReader(handle):
            raw = row["temperature_k"]
            if raw == "N/A":
                continue
            temperatures[row["body"]] = {
                "temperature": row["temperature"],
                "temperature_k": float(raw),
            }
    return temperatures


BODY_TEMPERATURES = load_temperatures()
PLANETARY_ATMOSPHERES = {
    body: {
        "temperature": BODY_TEMPERATURES[body]["temperature"],
        "temperature_k": BODY_TEMPERATURES[body]["temperature_k"],
        "composition": composition,
    }
    for body, composition in COMPOSITIONS.items()
}


if __name__ == "__main__":
    sutherland: CalculatorSingleGas = Sutherland(SUTHERLAND_CSV)
    molar_mass: MolarMass = MolarMass(ATOMIC_WEIGHTS_CSV)
    calculator_mixture: CalculatorMixtureViscosity = CalculatorWilke()

    formulas = ["N2", "O2", "Ar", "CO2", "H2", "He", "CH4"]
    masses = molar_mass.calculate_molar_mass(formulas)
    print(f"{'Species':<20} | {'Molar mass (g/mol)':<20}")
    print("-" * 43)
    for formula, mass in masses.items():
        print(f"{formula:<20} | {mass:<20.3f}")

    print()
    print(f"{'Planet':<20} | {'Temp (K)':<10} | {'Viscosity (uPa*s)':<20}")
    print("-" * 56)
    for body, atmosphere in PLANETARY_ATMOSPHERES.items():
        temp_k = atmosphere["temperature_k"]
        mu_pure = sutherland.calculate_viscosity(temp_k)
        mu_mix = calculator_mixture.calculate_mixture_viscosity(
            atmosphere["composition"], mu_pure, masses
        )
        label = f"{body} ({atmosphere['temperature']})"
        print(f"{label:<20} | {temp_k:<10.2f} | {mu_mix:<20.2f}")
