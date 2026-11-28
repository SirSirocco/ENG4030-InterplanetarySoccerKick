import math
import matplotlib.pyplot as plt
import serial
import json
import socket

PORTA = "COM4"
BAUD = 115200

MASSA_BOLA = 0.3582
DT = 0.002  # Intervalo de tempo entre as amostras (2 ms = 0.002s)
LIMITE_IMPACTO = 40.0  # valor da aceleração que configura um chute de fato
angulo_vertical_graus = 0
angulo_horizontal_graus = 0

print(f"Tentando conectar na porta {PORTA}...")

try:
    conexao = serial.Serial(PORTA, BAUD, timeout=1)
    print("Conexão estabelecida! Aguardando o chute...\n")

    dados_x, dados_y, dados_z = [], [], []
    contador = 1

    while True:
        if conexao.in_waiting > 0:
            linha = conexao.readline().decode("utf-8").strip()

            if linha:
                try:
                    # Separa os dados recebidos no formato "ax,ay,az"
                    partes = linha.split(",")
                    if len(partes) == 3:
                        ax = float(partes[0])
                        ay = float(partes[1])
                        az = float(partes[2])

                        dados_x.append(ax)
                        dados_y.append(ay)
                        dados_z.append(az)

                        # Quando completar os 200 pontos enviados pelo Arduino:
                        if len(dados_x) == 200:
                            print(f"\n--- Chute #{contador} capturado ---")

                            # 1. Calcula a aceleração resultante para cada ponto do vetor
                            resultantes = [
                                math.sqrt(x**2 + y**2 + z**2)
                                for x, y, z in zip(dados_x, dados_y, dados_z)
                            ]

                            # 2. Isola os índices do contato real (onde a resultante ultrapassa o limiar)
                            indices_contato = [
                                i
                                for i, r in enumerate(resultantes)
                                if r >= LIMITE_IMPACTO
                            ]

                            impulso_contato = 0
                            tempo_contato_ms = 0
                            ux, uy, uz = 0, 0, 0
                            perc_x, perc_y, perc_z = 0, 0, 0

                            if indices_contato:
                                # Extrai apenas os valores do período de contato real
                                ax_contato = [dados_x[i] for i in indices_contato]
                                ay_contato = [dados_y[i] for i in indices_contato]
                                az_contato = [dados_z[i] for i in indices_contato]
                                res_contato = [resultantes[i] for i in indices_contato]

                                # Converte a aceleração do contato em força: F = m * a
                                forcas_contato = [r * MASSA_BOLA for r in res_contato]

                                # Calcula o Impulso (Área sob a curva) usando a regra dos trapézios
                                if len(forcas_contato) > 1:
                                    for i in range(len(forcas_contato) - 1):
                                        area_trapezio = (
                                            (forcas_contato[i] + forcas_contato[i + 1])
                                            / 2.0
                                        ) * DT
                                        impulso_contato += area_trapezio

                                # Estima o tempo total de contato em milissegundos
                                tempo_contato_ms = len(indices_contato) * (DT * 1000)

                                # Pega o pico de cada eixo estritamente no momento do contato
                                pico_x = max(ax_contato, key=abs)
                                pico_y = max(ay_contato, key=abs)
                                pico_z = max(az_contato, key=abs)

                                # 3. Calcula o Vetor Unitário (Direção espacial pura)
                                magnitude = math.sqrt(pico_x**2 + pico_y**2 + pico_z**2)
                                if magnitude > 0:
                                    ux = pico_x / magnitude
                                    uy = pico_y / magnitude
                                    uz = pico_z / magnitude

                                # 4. Calcula a Proporção Percentual de força por eixo
                                soma_abs = abs(pico_x) + abs(pico_y) + abs(pico_z)
                                if soma_abs > 0:
                                    prop_x = abs(pico_x) / soma_abs
                                    prop_y = abs(pico_y) / soma_abs
                                    prop_z = abs(pico_z) / soma_abs

                                    perc_x = prop_x * 100
                                    perc_y = prop_y * 100
                                    perc_z = prop_z * 100

                                # 5. Calcula os ângulos de abertura vertical e horizontal em graus

                                angulo_vertical_graus = math.degrees(
                                    math.atan2(pico_y, pico_z)
                                )
                                angulo_horizontal_graus = math.degrees(
                                    math.atan2(pico_x, pico_z)
                                )

                            # Exibe os resultados organizados no terminal
                            print(f"Impulso Real do Contato: {impulso_contato:.3f} N·s")
                            print(f"Duração do Contato: {tempo_contato_ms:.0f} ms")
                            print(
                                f"Vetor Unitário de Direção: ({ux:.2f}, {uy:.2f}, {uz:.2f})"
                            )
                            print(f"Distribuição de Força por Eixo:")
                            print(f"  - Eixo X: {perc_x:.1f}%")
                            print(f"  - Eixo Y: {perc_y:.1f}%")
                            print(f"  - Eixo Z: {perc_z:.1f}%")
                            print(
                                f"Aceleração Máxima (Pico): {max(resultantes):.2f} m/s²"
                            )
                            print(
                                f"Ângulo de abertura vertical em graus: {angulo_vertical_graus:.2f} graus"
                            )
                            print(
                                f"Ângulo de abertura horizontal em graus: {angulo_horizontal_graus:.2f} graus"
                            )

                            # 6. Plota o gráfico completo da resultante
                            plt.figure(figsize=(10, 5))
                            plt.plot(
                                resultantes,
                                color="b",
                                linewidth=1.5,
                                label="Aceleração Resultante",
                            )
                            plt.axhline(
                                y=LIMITE_IMPACTO,
                                color="r",
                                linestyle="--",
                                alpha=0.7,
                                label="Limiar de Impacto",
                            )
                            plt.title(
                                f"Chute #{contador} | Impulso: {impulso_contato:.2f}"
                                f" N·s | Contato: {tempo_contato_ms:.0f} ms"
                            )
                            plt.xlabel("Amostras (Tempo)")
                            plt.ylabel("Aceleração Resultante (m/s²)")
                            plt.grid(True)
                            plt.legend()
                            plt.tight_layout()

                            # 7. Envia dados via udp para o script em Csharp da respresentação gráfica

                            # Cria o socket UDP

                            IP_DESTINO = "127.0.0.1"
                            PORTA = 4242

                            sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)

                            def enviar_dados_para_csharp(
                                impulso, angulo_vertical, angulo_lateral
                            ):
                                # Estrutura os dados em um dicionário
                                dados = {
                                    "impulso": round(impulso, 3),
                                    "anguloVertical": round(angulo_vertical, 2),
                                    "anguloLateral": round(angulo_lateral, 2),
                                }

                                # Converte o dicionário para string JSON e depois para bytes UTF-8
                                mensagem = json.dumps(dados).encode("utf-8")

                                # Envia o pacote UDP para o C#
                                sock.sendto(mensagem, (IP_DESTINO, PORTA))
                                print("Dados enviados via UDP para o C#!")

                            enviar_dados_para_csharp(
                                impulso_contato,
                                angulo_vertical_graus,
                                angulo_horizontal_graus,
                            )

                            # Reseta as listas e incrementa o contador para o próximo teste
                            dados_x, dados_y, dados_z = [], [], []
                            contador += 1

                            # plt.show()
                            # plt.close()
                            print("Aguardando o próximo chute...")

                except ValueError:
                    pass

except KeyboardInterrupt:
    conexao.close()
    print("\nPrograma encerrado pelo usuário.")
except Exception as e:
    print(f"\nOcorreu um erro: {e}")
