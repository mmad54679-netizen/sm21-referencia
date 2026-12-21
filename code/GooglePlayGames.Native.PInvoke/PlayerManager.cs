// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563683-563721

internal class PlayerManager // TypeDefIndex: 11263
{
	// Fields
	private readonly GameServices mGameServices; // 0x10

	// Methods

	// RVA: 0x1CDA5B8 Offset: 0x1CDA5B8 VA: 0x1CDA5B8
	internal void .ctor(GameServices services) { }

	// RVA: 0x1CDA628 Offset: 0x1CDA628 VA: 0x1CDA628
	internal void FetchSelf(Action<PlayerManager.FetchSelfResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63D60 Offset: 0xE63D60 VA: 0xE63D60
	// RVA: 0x1CDA420 Offset: 0x1CDA420 VA: 0x1CDA420
	private static void InternalFetchSelfCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDA748 Offset: 0x1CDA748 VA: 0x1CDA748
	internal void FetchList(string[] userIds, Action<NativePlayer[]> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63DC4 Offset: 0xE63DC4 VA: 0xE63DC4
	// RVA: 0x1CDA4A8 Offset: 0x1CDA4A8 VA: 0x1CDA4A8
	private static void InternalFetchCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDA9E8 Offset: 0x1CDA9E8 VA: 0x1CDA9E8
	internal void HandleFetchResponse(PlayerManager.FetchResponseCollector collector, PlayerManager.FetchResponse resp) { }

	// RVA: 0x1CDAB94 Offset: 0x1CDAB94 VA: 0x1CDAB94
	internal void FetchFriends(Action<ResponseStatus, List<Player>> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63E28 Offset: 0xE63E28 VA: 0xE63E28
	// RVA: 0x1CDA530 Offset: 0x1CDA530 VA: 0x1CDA530
	private static void InternalFetchConnectedCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDAD14 Offset: 0x1CDAD14 VA: 0x1CDAD14
	internal void HandleFetchCollected(PlayerManager.FetchListResponse rsp, Action<ResponseStatus, List<Player>> callback) { }
}

// Namespace: 
