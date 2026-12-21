// namespace: GooglePlayGames.BasicApi.Nearby
// kind: struct
// source: dump.cs lines 570221-570245

public struct NearbyConnectionConfiguration // TypeDefIndex: 11512
{
	// Fields
	public const int MaxUnreliableMessagePayloadLength = 1168;
	public const int MaxReliableMessagePayloadLength = 4096;
	private readonly Action<InitializationStatus> mInitializationCallback; // 0x0
	private readonly long mLocalClientId; // 0x8

	// Properties
	public long LocalClientId { get; }
	public Action<InitializationStatus> InitializationCallback { get; }

	// Methods

	// RVA: 0xF5FFA0 Offset: 0xF5FFA0 VA: 0xF5FFA0
	public void .ctor(Action<InitializationStatus> callback, long localClientId) { }

	// RVA: 0xF5FFA8 Offset: 0xF5FFA8 VA: 0xF5FFA8
	public long get_LocalClientId() { }

	// RVA: 0xF5FFB0 Offset: 0xF5FFB0 VA: 0xF5FFB0
	public Action<InitializationStatus> get_InitializationCallback() { }
}

// Namespace: GooglePlayGames.BasicApi.Multiplayer
