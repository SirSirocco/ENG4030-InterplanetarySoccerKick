# Drag force

The magnitude of the drag force uses one body from `celestial_bodies.csv`, the ball's radius, and the velocity relative to the fluid.

- `atmospheric_density_kg_m3` is the air density of that body.
- `viscosity_uPa_s` is the Sutherland–Wilke viscosity already stored for that body, at `temperature_k`, for the composition in `atmospheres.csv`.
- `r` is the ball's radius, measured in the laboratory. The cross section is `S = π r²`.
- `u` is the magnitude of the velocity relative to the fluid.

`viscosity_uPa_s` is in μPa·s. The steps below convert it to Pa·s, then to kinematic viscosity. With `r` in metres and `u` in metres per second, `F_d` is in newtons. The force points opposite the velocity relative to the fluid.

Eq. 8 is the low-Reynolds expression, for `Re` in (0.1, 10). Eq. 7 covers `Re` from 5 to 100000. Below 10 the procedure uses Eq. 8.

```
S ← π r²
ρ ← atmospheric_density_kg_m3
μ ← viscosity_uPa_s × 10⁻⁶

if ρ = 0 or u = 0
    F_d ← 0
else
    ν ← μ / ρ
    Re ← u × (2 r) / ν

    if Re < 10
        C_d ← 3808 (1617933/2030 + 178861/1063 Re + 1219/1084 Re²)
             / [681 Re (77531/422 + 13529/976 Re − 1/71154 Re²)]
    else
        C_d ← 777 (669806/875 + 114976/1155 Re + 707/1380 Re²)
             / [646 Re (32869/952 + 924/643 Re + 1/385718 Re²)]

    F_d ← (1/2) × C_d × ρ × u² × S
```
