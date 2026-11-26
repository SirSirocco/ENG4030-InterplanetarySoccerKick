using Godot;
using System;
using System.Text;

public partial class PythonDataReceiver : Node
{
	[Signal]
	public delegate void KickReceivedEventHandler(
		float impulse,
		float verticalAngle,
		float lateralAngle
	);
	
	private PacketPeerUdp udp = new PacketPeerUdp();
	
	private const int Port = 4242;
	
	public override void _Ready()
	{
		Error result = udp.Bind(Port, "127.0.0.1");
		
		if(result == Error.Ok)
		{
			GD.Print("UDP iniciado! Aguardando Python na porta ", Port);
		}
		else
		{
			GD.Print("Erro ao iniciar UDP: ", result);
		}
		
		
	}

	public override void _Process(double delta)
	{
		while(udp.GetAvailablePacketCount() > 0)
		{
			byte[] Packet = udp.GetPacket();
			
			string message = Encoding.UTF8.GetString(Packet);
			
			GD.Print("Mensagem recebida: ", message);
			
			ProcessMessage(message);
		}
	}
	
	private void ProcessMessage(string message)
	{
		var json = new Json();
		
		Error error = json.Parse(message);
		
		GD.Print("Recebido");
		
		if (error != Error.Ok)
		{
			GD.PrintErr("JSON inválido: ", json.GetErrorMessage());
			return;
		}
		
		Godot.Collections.Dictionary data = json.Data.AsGodotDictionary();
		
		if (!data.ContainsKey("impulso") ||
			!data.ContainsKey("anguloVertical") ||
			!data.ContainsKey("anguloLateral"))
		{
			GD.PrintErr("Mensagem Incompleta!");
				
			return;
		}
		
		KickData kick = new KickData
		{
			Impulse = data["impulso"].AsSingle(),
			VerticalAngle = data["anguloVertical"].AsSingle(),
			LateralAngle = data["anguloLateral"].AsSingle()
		};
		
		EmitSignal(
			SignalName.KickReceived,
			kick.Impulse,
			kick.VerticalAngle,
			kick.LateralAngle
		);
		
		GD.Print("Impulso: ", kick.Impulse);
		GD.Print("Ângulo lateral: ", kick.LateralAngle);
		GD.Print("Ângulo vertical: ", kick.VerticalAngle);
	}
	
	public override void _ExitTree()
	{
		udp.Close();
	}
}
