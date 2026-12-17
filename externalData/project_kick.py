import math
import matplotlib.pyplot as plt
import serial
import json
import socket

SERIAL_PORT = "COM4"
BAUD = 115200

BALL_MASS = 0.3582  # [kg]
DT = 0.002  # [ms] Time interval between samples
IMPACT_THRESHOLD = 40.0  # [m/s²] Acceleration value that defines an actual kick
vertical_angle_degrees = 0
horizontal_angle_degrees = 0

print(f"Trying to connect to port {SERIAL_PORT}...")

try:
    connection = serial.Serial(SERIAL_PORT, BAUD, timeout=1)
    print("Connection established! Waiting for the kick...\n")

    data_x, data_y, data_z = [], [], []
    counter = 1

    while True:
        if connection.in_waiting > 0:
            line = connection.readline().decode("utf-8").strip()

            if line:
                try:
                    # Splits the received data in the format "ax,ay,az"
                    parts = line.split(",")
                    if len(parts) == 3:
                        ax = float(parts[0])
                        ay = float(parts[1])
                        az = float(parts[2])

                        data_x.append(ax)
                        data_y.append(ay)
                        data_z.append(az)

                        # When the 200 points sent by the Arduino are complete:
                        if len(data_x) == 200:
                            print(f"\n--- Kick #{counter} captured ---")

                            # 1. Computes the resultant acceleration for each point of the vector
                            resultants = [
                                math.sqrt(x**2 + y**2 + z**2)
                                for x, y, z in zip(data_x, data_y, data_z)
                            ]

                            # 2. Isolates the indices of the actual contact (where the resultant exceeds the threshold)
                            contact_indices = [
                                i
                                for i, r in enumerate(resultants)
                                if r >= IMPACT_THRESHOLD
                            ]

                            contact_impulse = 0
                            contact_time_ms = 0
                            ux, uy, uz = 0, 0, 0
                            perc_x, perc_y, perc_z = 0, 0, 0

                            if contact_indices:
                                # Extracts only the values from the actual contact period
                                ax_contact = [data_x[i] for i in contact_indices]
                                ay_contact = [data_y[i] for i in contact_indices]
                                az_contact = [data_z[i] for i in contact_indices]
                                res_contact = [resultants[i] for i in contact_indices]

                                # Converts the contact acceleration into force: F = m * a
                                contact_forces = [r * BALL_MASS for r in res_contact]

                                # Computes the Impulse (area under the curve) using the trapezoidal rule
                                if len(contact_forces) > 1:
                                    for i in range(len(contact_forces) - 1):
                                        trapezoid_area = (
                                            (contact_forces[i] + contact_forces[i + 1])
                                            / 2.0
                                        ) * DT
                                        contact_impulse += trapezoid_area

                                # Estimates the total contact time in milliseconds
                                contact_time_ms = len(contact_indices) * (DT * 1000)

                                # Takes the peak of each axis strictly during the contact
                                peak_x = max(ax_contact, key=abs)
                                peak_y = max(ay_contact, key=abs)
                                peak_z = max(az_contact, key=abs)

                                # 3. Computes the Unit Vector (pure spatial direction)
                                magnitude = math.sqrt(peak_x**2 + peak_y**2 + peak_z**2)
                                if magnitude > 0:
                                    ux = peak_x / magnitude
                                    uy = peak_y / magnitude
                                    uz = peak_z / magnitude

                                # 4. Computes the percentage share of force per axis
                                abs_sum = abs(peak_x) + abs(peak_y) + abs(peak_z)
                                if abs_sum > 0:
                                    ratio_x = abs(peak_x) / abs_sum
                                    ratio_y = abs(peak_y) / abs_sum
                                    ratio_z = abs(peak_z) / abs_sum

                                    perc_x = ratio_x * 100
                                    perc_y = ratio_y * 100
                                    perc_z = ratio_z * 100

                                # 5. Computes the vertical and horizontal opening angles in degrees

                                vertical_angle_degrees = math.degrees(
                                    math.atan2(peak_y, peak_z)
                                )
                                horizontal_angle_degrees = math.degrees(
                                    math.atan2(peak_x, peak_z)
                                )

                            # Displays the organized results in the terminal
                            print(f"Actual Contact Impulse: {contact_impulse:.3f} N·s")
                            print(f"Contact Duration: {contact_time_ms:.0f} ms")
                            print(
                                f"Direction Unit Vector: ({ux:.2f}, {uy:.2f}, {uz:.2f})"
                            )
                            print(f"Force Distribution per Axis:")
                            print(f"  - X Axis: {perc_x:.1f}%")
                            print(f"  - Y Axis: {perc_y:.1f}%")
                            print(f"  - Z Axis: {perc_z:.1f}%")
                            print(
                                f"Maximum Acceleration (Peak): {max(resultants):.2f} m/s²"
                            )
                            print(
                                f"Vertical opening angle in degrees: {vertical_angle_degrees:.2f} degrees"
                            )
                            print(
                                f"Horizontal opening angle in degrees: {horizontal_angle_degrees:.2f} degrees"
                            )

                            # 6. Plots the full graph of the resultant
                            plt.figure(figsize=(10, 5))
                            plt.plot(
                                resultants,
                                color="b",
                                linewidth=1.5,
                                label="Resultant Acceleration",
                            )
                            plt.axhline(
                                y=IMPACT_THRESHOLD,
                                color="r",
                                linestyle="--",
                                alpha=0.7,
                                label="Impact Threshold",
                            )
                            plt.title(
                                f"Kick #{counter} | Impulse: {contact_impulse:.2f}"
                                f" N·s | Contact: {contact_time_ms:.0f} ms"
                            )
                            plt.xlabel("Samples (Time)")
                            plt.ylabel("Resultant Acceleration (m/s²)")
                            plt.grid(True)
                            plt.legend()
                            plt.tight_layout()

                            # 7. Sends data via UDP to the C# script for the graphical representation

                            # Creates the UDP socket

                            DESTINATION_IP = "127.0.0.1"
                            UDP_PORT = 4242

                            sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)

                            def send_data_to_csharp(
                                impulse, vertical_angle, lateral_angle
                            ):
                                data = {
                                    "impulso": round(impulse, 3),
                                    "anguloVertical": round(vertical_angle, 2),
                                    "anguloLateral": round(lateral_angle, 2),
                                }

                                # Converts the dictionary to a JSON string and then to UTF-8 bytes
                                message = json.dumps(data).encode("utf-8")

                                # Sends the UDP packet to C#
                                sock.sendto(message, (DESTINATION_IP, UDP_PORT))
                                print("Data sent via UDP to C#!")

                            send_data_to_csharp(
                                contact_impulse,
                                vertical_angle_degrees,
                                horizontal_angle_degrees,
                            )

                            # Resets the lists and increments the counter for the next test
                            data_x, data_y, data_z = [], [], []
                            counter += 1

                            # plt.show()
                            # plt.close()
                            print("Waiting for the next kick...")

                except ValueError:
                    pass

except KeyboardInterrupt:
    connection.close()
    print("\nProgram terminated by the user.")
except Exception as e:
    print(f"\nAn error occurred: {e}")
