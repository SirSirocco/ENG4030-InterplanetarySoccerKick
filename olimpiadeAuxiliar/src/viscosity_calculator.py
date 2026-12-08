import csv
from pathlib import Path

from molar_mass import MolarMass
from planetary_atmospheres import PlanetaryAtmospheres
from sutherland import CalculatorSingleGas, Sutherland
from wilke import CalculatorMixtureViscosity, CalculatorWilke

DATA = Path(__file__).resolve().parent.parent / "data"
ATOMIC_WEIGHTS_CSV = DATA / "atomic_weights.csv"
ATMOSPHERES_CSV = DATA / "atmospheres.csv"
CELESTIAL_BODIES_CSV = DATA / "celestial_bodies.csv"
SUTHERLAND_CSV = DATA / "sutherland.csv"

BODY = "body"
COMPOSITION = "composition"
TEMPERATURE_K = "temperature_k"
VISCOSITY_UPA_S = "viscosity_uPa_s"


def main() -> None:
    calculator_single_gas: CalculatorSingleGas = Sutherland(SUTHERLAND_CSV)
    calculator_mixture: CalculatorMixtureViscosity = CalculatorWilke()
    molar_mass: MolarMass = MolarMass(ATOMIC_WEIGHTS_CSV)
    planetary_atmospheres = PlanetaryAtmospheres(CELESTIAL_BODIES_CSV, ATMOSPHERES_CSV)

    atmospheres = planetary_atmospheres.get_planetary_atmospheres()
    formulas = composition_formulas(ATMOSPHERES_CSV)
    masses = molar_mass.calculate_molar_mass(formulas)
    viscosities = {}

    for body, atmosphere in atmospheres.items():
        composition = atmosphere[COMPOSITION]
        temp_k = atmosphere[TEMPERATURE_K]
        mu_pure = calculator_single_gas.calculate_viscosity(formulas, temp_k)
        viscosities[body] = calculator_mixture.calculate_mixture_viscosity(
            composition, mu_pure, masses
        )

    write_viscosities(CELESTIAL_BODIES_CSV, viscosities)


def composition_formulas(path: Path) -> list[str]:
    """Species names from the atmosphere table columns."""
    with path.open(newline="", encoding="utf-8") as table:
        columns = list(csv.DictReader(table).fieldnames)
    columns.remove(BODY)
    return columns


def write_viscosities(path: Path, viscosities_uPa_s: dict[str, float]) -> None:
    """Write viscosity_uPa_s for each calculated body. Other cells stay as they are."""
    with path.open(newline="", encoding="utf-8") as table:
        reader = csv.DictReader(table)
        fieldnames = reader.fieldnames
        rows = list(reader)

    for row in rows:
        row[VISCOSITY_UPA_S] = f"{viscosities_uPa_s[row[BODY]]:.2f}"

    with path.open("w", newline="", encoding="utf-8") as table:
        writer = csv.DictWriter(table, fieldnames=fieldnames)
        writer.writeheader()
        writer.writerows(rows)


if __name__ == "__main__":
    main()
