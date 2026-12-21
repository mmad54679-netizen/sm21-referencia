// namespace: GooglePlayGames.BasicApi.Nearby
// kind: struct
// source: dump.cs lines 569930-569956

public struct AdvertisingResult // TypeDefIndex: 11502
{
	// Fields
	private readonly ResponseStatus mStatus; // 0x0
	private readonly string mLocalEndpointName; // 0x8

	// Properties
	public bool Succeeded { get; }
	public ResponseStatus Status { get; }
	public string LocalEndpointName { get; }

	// Methods

	// RVA: 0xF2FD70 Offset: 0xF2FD70 VA: 0xF2FD70
	public void .ctor(ResponseStatus status, string localEndpointName) { }

	// RVA: 0xF2FD78 Offset: 0xF2FD78 VA: 0xF2FD78
	public bool get_Succeeded() { }

	// RVA: 0xF2FD88 Offset: 0xF2FD88 VA: 0xF2FD88
	public ResponseStatus get_Status() { }

	// RVA: 0xF2FD90 Offset: 0xF2FD90 VA: 0xF2FD90
	public string get_LocalEndpointName() { }
}

// Namespace: GooglePlayGames.BasicApi.Nearby
