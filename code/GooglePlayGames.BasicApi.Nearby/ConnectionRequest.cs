// namespace: GooglePlayGames.BasicApi.Nearby
// kind: struct
// source: dump.cs lines 569957-569979

public struct ConnectionRequest // TypeDefIndex: 11503
{
	// Fields
	private readonly EndpointDetails mRemoteEndpoint; // 0x0
	private readonly byte[] mPayload; // 0x18

	// Properties
	public EndpointDetails RemoteEndpoint { get; }
	public byte[] Payload { get; }

	// Methods

	// RVA: 0xF2FEA8 Offset: 0xF2FEA8 VA: 0xF2FEA8
	public void .ctor(string remoteEndpointId, string remoteEndpointName, string serviceId, byte[] payload) { }

	// RVA: 0xF2FEB0 Offset: 0xF2FEB0 VA: 0xF2FEB0
	public EndpointDetails get_RemoteEndpoint() { }

	// RVA: 0xF2FEC4 Offset: 0xF2FEC4 VA: 0xF2FEC4
	public byte[] get_Payload() { }
}

// Namespace: GooglePlayGames.BasicApi.Nearby
