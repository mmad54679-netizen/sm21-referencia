// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563367-563394

internal class NearbyConnectionsManagerBuilder : BaseReferenceHolder // TypeDefIndex: 11256
{
	// Methods

	// RVA: 0x1CD948C Offset: 0x1CD948C VA: 0x1CD948C
	internal void .ctor() { }

	// RVA: 0x1CD9508 Offset: 0x1CD9508 VA: 0x1CD9508
	internal NearbyConnectionsManagerBuilder SetOnInitializationFinished(Action<NearbyConnectionsStatus.InitializationStatus> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63C98 Offset: 0xE63C98 VA: 0xE63C98
	// RVA: 0x1CD92CC Offset: 0x1CD92CC VA: 0x1CD92CC
	private static void InternalOnInitializationFinishedCallback(NearbyConnectionsStatus.InitializationStatus status, IntPtr userData) { }

	// RVA: 0x1CD97CC Offset: 0x1CD97CC VA: 0x1CD97CC
	internal NearbyConnectionsManagerBuilder SetLocalClientId(long localClientId) { }

	// RVA: 0x1CD9804 Offset: 0x1CD9804 VA: 0x1CD9804
	internal NearbyConnectionsManagerBuilder SetDefaultLogLevel(Types.LogLevel minLevel) { }

	// RVA: 0x1CD983C Offset: 0x1CD983C VA: 0x1CD983C
	internal NearbyConnectionsManager Build(PlatformConfiguration configuration) { }

	// RVA: 0x1CD98EC Offset: 0x1CD98EC VA: 0x1CD98EC Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
