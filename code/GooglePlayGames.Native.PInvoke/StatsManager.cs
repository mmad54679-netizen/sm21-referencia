// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 564415-564433

internal class StatsManager // TypeDefIndex: 11288
{
	// Fields
	private readonly GameServices mServices; // 0x10

	// Methods

	// RVA: 0x1CE0AD4 Offset: 0x1CE0AD4 VA: 0x1CE0AD4
	internal void .ctor(GameServices services) { }

	// RVA: 0x1CE0B44 Offset: 0x1CE0B44 VA: 0x1CE0B44
	internal void FetchForPlayer(Action<StatsManager.FetchForPlayerResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64594 Offset: 0xE64594 VA: 0xE64594
	// RVA: 0x1CE0A4C Offset: 0x1CE0A4C VA: 0x1CE0A4C
	private static void InternalFetchForPlayerCallback(IntPtr response, IntPtr data) { }
}

// Namespace: 
