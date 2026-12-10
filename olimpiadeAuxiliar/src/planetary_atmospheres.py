import csv
from pathlib import Path


class PlanetaryAtmospheres:
    """Temperature and composition of each body."""

    def __init__(self, path_bodies: Path, path_atmospheres: Path) -> None:
        self.BODY_TEMPERATURES = self.__load_temperatures(path_bodies)
        self.ATMOSPHERES = self.__load_atmospheres(path_atmospheres)

    def get_planetary_atmospheres(self) -> dict[str, dict]:
        """Each body with its temperature level, temperature in K, and composition."""
        planetary = {}
        for body, composition in self.ATMOSPHERES.items():
            temperature = self.BODY_TEMPERATURES[body]
            planetary[body] = {
                "temperature": temperature["temperature"],
                "temperature_k": temperature["temperature_k"],
                "composition": composition,
            }
        return planetary

    def __load_atmospheres(self, path_atmospheres: Path) -> dict[str, dict[str, float]]:
        """Map each body to volume fractions by species."""
        atmospheres = {}
        with path_atmospheres.open(newline="", encoding="utf-8") as table:
            for row in csv.DictReader(table):
                body = row.pop("body")
                composition = {}
                for species, fraction in row.items():
                    composition[species] = float(fraction)
                atmospheres[body] = composition
        return atmospheres

    def __load_temperatures(
        self, path_bodies: Path
    ) -> dict[str, dict[str, float | str]]:
        """Map each body to its temperature level and temperature in kelvin."""
        temperatures = {}
        with path_bodies.open(newline="", encoding="utf-8") as table:
            for row in csv.DictReader(table):
                temperatures[row["body"]] = {
                    "temperature": row["temperature"],
                    "temperature_k": float(row["temperature_k"]),
                }
        return temperatures
