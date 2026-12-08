import csv
from abc import ABC, abstractmethod
from pathlib import Path
from types import SimpleNamespace


class CalculatorSingleGas(ABC):
    """Interface for the viscosity of one gas."""

    @abstractmethod
    def calculate_viscosity(
        self, species: list[str], temperature: float
    ) -> dict[str, float]:
        """Dynamic viscosity (uPa*s) of each species at temperature (K)."""
        pass


class Sutherland(CalculatorSingleGas):
    """Sutherland's law for the viscosity of one gas."""

    def __init__(self, path: Path) -> None:
        # mu_0 in uPa*s. s_const and t_ref in K.
        self.SUTHERLAND = self.__load(path)

    def calculate_viscosity(
        self, species: list[str], temperature: float
    ) -> dict[str, float]:
        viscosities = {}
        for name in species:
            constants = self.SUTHERLAND[name]
            viscosities[name] = self.__viscosity(
                temperature,
                constants.mu_0,
                constants.s_const,
                constants.t_ref,
            )
        return viscosities

    def __load(self, path: Path) -> dict[str, SimpleNamespace]:
        """Read one row per gas from the Sutherland table."""
        constants = {}
        with path.open(newline="", encoding="utf-8") as table:
            for row in csv.DictReader(table):
                constants[row["species"]] = SimpleNamespace(
                    mu_0=float(row["mu_0"]),
                    s_const=float(row["s_const"]),
                    t_ref=float(row["t_ref"]),
                )
        return constants

    def __viscosity(
        self, temperature: float, mu_0: float, s_const: float, t_ref: float
    ) -> float:
        """Sutherland's law at one temperature."""
        t_ratio = temperature / t_ref
        return mu_0 * (t_ratio**1.5) * ((t_ref + s_const) / (temperature + s_const))
