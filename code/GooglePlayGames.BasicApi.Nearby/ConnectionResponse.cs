// namespace: GooglePlayGames.BasicApi.Nearby
// kind: struct
// source: dump.cs lines 569980-570034

public struct ConnectionResponse // TypeDefIndex: 11504
{
	// Fields
	private static readonly byte[] EmptyPayload; // 0x0
	private readonly long mLocalClientId; // 0x0
	private readonly string mRemoteEndpointId; // 0x8
	private readonly ConnectionResponse.Status mResponseStatus; // 0x10
	private readonly byte[] mPayload; // 0x18

	// Properties
	public long LocalClientId { get; }
	public string RemoteEndpointId { get; }
	public ConnectionResponse.Status ResponseStatus { get; }
	public byte[] Payload { get; }

	// Methods

	// RVA: 0xF2FFD0 Offset: 0xF2FFD0 VA: 0xF2FFD0
	private void .ctor(long localClientId, string remoteEndpointId, ConnectionResponse.Status code, byte[] payload) { }

	// RVA: 0xF2FFD8 Offset: 0xF2FFD8 VA: 0xF2FFD8
	public long get_LocalClientId() { }

	// RVA: 0xF2FFE0 Offset: 0xF2FFE0 VA: 0xF2FFE0
	public string get_RemoteEndpointId() { }

	// RVA: 0xF2FFE8 Offset: 0xF2FFE8 VA: 0xF2FFE8
	public ConnectionResponse.Status get_ResponseStatus() { }

	// RVA: 0xF2FFF0 Offset: 0xF2FFF0 VA: 0xF2FFF0
	public byte[] get_Payload() { }

	// RVA: 0x12D8168 Offset: 0x12D8168 VA: 0x12D8168
	public static ConnectionResponse Rejected(long localClientId, string remoteEndpointId) { }

	// RVA: 0x12D81FC Offset: 0x12D81FC VA: 0x12D81FC
	public static ConnectionResponse NetworkNotConnected(long localClientId, string remoteEndpointId) { }

	// RVA: 0x12D8290 Offset: 0x12D8290 VA: 0x12D8290
	public static ConnectionResponse InternalError(long localClientId, string remoteEndpointId) { }

	// RVA: 0x12D8324 Offset: 0x12D8324 VA: 0x12D8324
	public static ConnectionResponse EndpointNotConnected(long localClientId, string remoteEndpointId) { }

	// RVA: 0x12D83B8 Offset: 0x12D83B8 VA: 0x12D83B8
	public static ConnectionResponse Accepted(long localClientId, string remoteEndpointId, byte[] payload) { }

	// RVA: 0x12D83D8 Offset: 0x12D83D8 VA: 0x12D83D8
	public static ConnectionResponse AlreadyConnected(long localClientId, string remoteEndpointId) { }

	// RVA: 0x12D846C Offset: 0x12D846C VA: 0x12D846C
	private static void .cctor() { }
}

// Namespace: 
