import csv
import re
from pathlib import Path


class MolarMass:
    """Molar mass of a chemical formula from an atomic-weights table."""

    __FORMULA_PART = re.compile(r"([A-Z][a-z]?)(\d*)")

    def __init__(self, path: Path) -> None:
        # atomic_weight in g/mol.
        self.ATOMIC_WEIGHTS = self.__load(path)

    def calculate_molar_mass(self, formulas: list[str]) -> dict[str, float]:
        """Molar mass (g/mol) of each formula."""
        masses = {}
        for formula in formulas:
            masses[formula] = self.__molar_mass(formula)
        return masses

    def __load(self, path: Path) -> dict[str, float]:
        """Read one row per element from the atomic-weights table."""
        weights = {}
        with path.open(newline="", encoding="utf-8") as table:
            for row in csv.DictReader(table):
                weights[row["symbol"]] = float(row["atomic_weight"])
        return weights

    def __molar_mass(self, formula: str) -> float:
        """Molar mass (g/mol) of a formula such as ``N2`` or ``CH4``.

        A missing count means one atom, as in ``Ar`` or the C in ``CH4``.
        """
        total = 0.0
        for symbol, count in self.__FORMULA_PART.findall(formula):
            weight = self.ATOMIC_WEIGHTS[symbol]
            total += weight * (int(count) if count else 1)
        return total
