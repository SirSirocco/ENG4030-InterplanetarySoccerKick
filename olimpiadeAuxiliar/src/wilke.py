from abc import ABC, abstractmethod


class CalculatorMixtureViscosity(ABC):
    """Interface for the viscosity of a gas mixture."""

    @abstractmethod
    def calculate_mixture_viscosity(
        self,
        mole_fractions: dict[str, float],
        viscosities: dict[str, float],
        molar_masses: dict[str, float],
    ) -> float:
        """Mixture viscosity (uPa*s) from composition, pure viscosities, and molar masses."""
        pass


class CalculatorWilke(CalculatorMixtureViscosity):
    """Wilke's (1950) mixing rule for a multicomponent gas."""

    SQRT_FACTOR = 8.0
    MU_EXP = 0.5
    MASS_EXP = 0.25

    def calculate_mixture_viscosity(
        self,
        mole_fractions: dict[str, float],
        viscosities: dict[str, float],
        molar_masses: dict[str, float],
    ) -> float:
        total_fraction = 0.0
        for fraction in mole_fractions.values():
            total_fraction += fraction
        if total_fraction == 0.0:
            return 0.0

        x, mu, molar_mass = self.__components(mole_fractions, viscosities, molar_masses)
        phi = self.__phi_matrix(mu, molar_mass)
        return self.__mixture(x, mu, phi)

    def __components(
        self,
        mole_fractions: dict[str, float],
        viscosities: dict[str, float],
        molar_masses: dict[str, float],
    ) -> tuple[list[float], list[float], list[float]]:
        """Mole fractions, viscosities, and molar masses aligned in species order."""
        species = mole_fractions.keys()
        total_fraction = 0.0
        for name in species:
            total_fraction += mole_fractions[name]

        x = []
        mu = []
        molar_mass = []
        for name in species:
            x.append(mole_fractions[name] / total_fraction)
            mu.append(viscosities[name])
            molar_mass.append(molar_masses[name])

        return x, mu, molar_mass

    def __phi(self, mu_ratio: float, mass_ratio: float) -> float:
        """Interaction factor for one pair of gases."""
        numerator = (1.0 + (mu_ratio**self.MU_EXP) / (mass_ratio**self.MASS_EXP)) ** 2
        denominator = (self.SQRT_FACTOR * (1.0 + mass_ratio)) ** 0.5
        return numerator / denominator

    def __phi_matrix(
        self, mu: list[float], molar_mass: list[float]
    ) -> list[list[float]]:
        """Interaction factor for every pair of gases, indexed by i and j."""
        n = len(mu)
        phi = []
        for i in range(n):
            phi_row = []
            for j in range(n):
                mu_ratio = mu[i] / mu[j]
                mass_ratio = molar_mass[i] / molar_mass[j]
                phi_row.append(self.__phi(mu_ratio, mass_ratio))
            phi.append(phi_row)
        return phi

    def __mixture(
        self, x: list[float], mu: list[float], phi: list[list[float]]
    ) -> float:
        """Mixture viscosity from mole fractions, pure viscosities, and phi."""
        n = len(x)
        mixture = 0.0
        for i in range(n):
            denominator = x[i]
            for j in range(n):
                if i == j:
                    continue
                denominator += x[j] * phi[i][j]
            mixture += x[i] * mu[i] / denominator
        return mixture
