# ENG4030-InterplanetarySoccerKick

## Overview

This repository holds the final project of the ENG4033 course (_Projeto Integrado de Programação de Microcontroladores_).

The project consists of kicking a ball in the physical world and watching its trajectory be simulated graphically in **olimpiade**. That simulated trajectory is then reproduced by a robotic arm controlled by two servos.

A presentation of the project is available on YouTube (audio in Brazilian Portuguese): <https://www.youtube.com/watch?v=lTWyb_j_Jo8>

### Team

| Member                            | Student ID | Email                     | Responsible for                                |
| --------------------------------- | ---------- | ------------------------- | ---------------------------------------------- |
| João Francisco Nogara Milanez     | 2411829    | jmilanez958@gmail.com     | `externalData`                                 |
| Pedro de Almeida Barizon          | 2211350    | pedro.a.barizon@gmail.com | `olimpiadeAuxiliar` and `trajectoryReproducer` |
| Yan Wagner de Carvalho Cavalvanti | 2411991    | yanwagner.c@gmail.com     | `olimpiade`                                    |

## Components

The data flows through the components in this order:

```
ball kick -> externalData -> olimpiade -> trajectoryReproducer
                                ^
                         olimpiadeAuxiliar (physical data and models)
```

### `externalData`

Captures the real kick and sends it to the simulation.

- `accelerometer/accelerometer.ino`: Arduino sketch that reads an MPU6050 accelerometer. When the resultant acceleration crosses a threshold, it records a window of samples and sends it over the serial port.
- `project_kick.py`: Python script that reads those samples from the serial port. It computes the contact impulse, the contact duration, the force direction and the vertical and horizontal kick angles. It then sends the impulse and the angles as JSON over UDP to `olimpiade`.

### `olimpiade`

Godot (C#) project that simulates the kick and displays it graphically.

The name _olimpiade_ was inspired by Mount Olympus: it would be godlike to actually kick a ball on another planet and live to tell the tale. It also resembles the Olympic Games. In short, it is just a creative way of naming a project folder.

- Receives the impulse and the angles from `externalData` and turns them into the ball's initial velocity.
- Simulates the ball's flight, with gravity, air resistance and ground collision, on different planets.
- Draws the resulting trajectory.
- Converts the 3D trajectory into 2D points that fit the arm's reachable region and sends them over the serial port to `trajectoryReproducer`.

### `olimpiadeAuxiliar`

Supporting data, models and references used by the simulation.

- `data/`: CSV tables with the physical properties of the celestial bodies (gravity, atmospheric density, temperature, viscosity), atmosphere compositions, atomic weights and Sutherland constants.
- `src/`: Python scripts that compute the molar mass and the viscosity of the atmospheres (Sutherland's and Wilke's laws).
- `docs/`: the drag force procedure, the list of references and the source papers.

### `trajectoryReproducer`

Arduino sketch that makes a robotic arm with two servos reproduce the trajectory.

- Reads the trajectory points (`x , y , delay`) sent by `olimpiade` over the serial port, up to the `END` marker.
- Moves the two servos to each point, respecting the delay between them (`RoboticArm`).
- Can also play a trajectory stored in the sketch itself (`trajectory.h`), selected by the `EXTERNAL_MODE` setting.
