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


def main() -> None:
    sutherland: CalculatorSingleGas = Sutherland(SUTHERLAND_CSV)
    molar_mass: MolarMass = MolarMass(ATOMIC_WEIGHTS_CSV)
    calculator_mixture: CalculatorMixtureViscosity = CalculatorWilke()
    atmospheres = PlanetaryAtmospheres(
        CELESTIAL_BODIES_CSV, ATMOSPHERES_CSV
    ).get_planetary_atmospheres()

    formulas = list(next(iter(atmospheres.values()))["composition"])
    masses = molar_mass.calculate_molar_mass(formulas)
    print(f"{'Species':<20} | {'Molar mass (g/mol)':<20}")
    print("-" * 43)
    for formula, mass in masses.items():
        print(f"{formula:<20} | {mass:<20.3f}")

    viscosities = {}
    print()
    print(f"{'Planet':<20} | {'Temp (K)':<10} | {'Viscosity (uPa*s)':<20}")
    print("-" * 56)
    for body, atmosphere in atmospheres.items():
        composition = atmosphere["composition"]
        total_fraction = 0.0
        for fraction in composition.values():
            total_fraction += fraction
        if total_fraction == 0.0:
            continue

        temp_k = atmosphere["temperature_k"]
        mu_pure = sutherland.calculate_viscosity(temp_k)
        mu_uPa_s = calculator_mixture.calculate_mixture_viscosity(
            composition, mu_pure, masses
        )
        viscosities[body] = mu_uPa_s
        label = f"{body} ({atmosphere['temperature']})"
        print(f"{label:<20} | {temp_k:<10.2f} | {mu_uPa_s:<20.2f}")

    write_viscosities(CELESTIAL_BODIES_CSV, viscosities)


def write_viscosities(path: Path, viscosities_uPa_s: dict[str, float]) -> None:
    """Write viscosity_uPa_s for each calculated body. Other cells stay as they are."""
    with path.open(newline="", encoding="utf-8") as table:
        reader = csv.DictReader(table)
        fieldnames = [
            "viscosity_uPa_s" if name == "viscosity_kg_m_s" else name
            for name in reader.fieldnames
        ]
        rows = list(reader)

    for row in rows:
        previous = row.pop("viscosity_kg_m_s", None)
        mu_uPa_s = viscosities_uPa_s.get(row["body"])
        if mu_uPa_s is None:
            if previous is not None:
                row["viscosity_uPa_s"] = previous
            continue
        row["viscosity_uPa_s"] = f"{mu_uPa_s:.2f}"

    with path.open("w", newline="", encoding="utf-8") as table:
        writer = csv.DictWriter(table, fieldnames=fieldnames)
        writer.writeheader()
        writer.writerows(rows)


if __name__ == "__main__":
    main()
