// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563267-563347

internal class NearbyConnectionsManager : BaseReferenceHolder // TypeDefIndex: 11254
{
	// Fields
	private static readonly string sServiceId; // 0x0

	// Properties
	public string AppBundleId { get; }
	public static string ServiceId { get; }

	// Methods

	// RVA: 0x1CD8274 Offset: 0x1CD8274 VA: 0x1CD8274
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1CD82EC Offset: 0x1CD82EC VA: 0x1CD82EC Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1CD82FC Offset: 0x1CD82FC VA: 0x1CD82FC
	internal void SendUnreliable(string remoteEndpointId, byte[] payload) { }

	// RVA: 0x1CD8374 Offset: 0x1CD8374 VA: 0x1CD8374
	internal void SendReliable(string remoteEndpointId, byte[] payload) { }

	// RVA: 0x1CD83EC Offset: 0x1CD83EC VA: 0x1CD83EC
	internal void StartAdvertising(string name, List<NativeAppIdentifier> appIds, long advertisingDuration, Action<long, NativeStartAdvertisingResult> advertisingCallback, Action<long, NativeConnectionRequest> connectionRequestCallback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63B6C Offset: 0xE63B6C VA: 0xE63B6C
	// RVA: 0x1CD80AC Offset: 0x1CD80AC VA: 0x1CD80AC
	private static void InternalStartAdvertisingCallback(long id, IntPtr result, IntPtr userData) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63BD0 Offset: 0xE63BD0 VA: 0xE63BD0
	// RVA: 0x1CD8144 Offset: 0x1CD8144 VA: 0x1CD8144
	private static void InternalConnectionRequestCallback(long id, IntPtr result, IntPtr userData) { }

	// RVA: 0x1CD8698 Offset: 0x1CD8698 VA: 0x1CD8698
	internal void StopAdvertising() { }

	// RVA: 0x1CD86B4 Offset: 0x1CD86B4 VA: 0x1CD86B4
	internal void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<long, NativeConnectionResponse> callback, NativeMessageListenerHelper listener) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63C34 Offset: 0xE63C34 VA: 0xE63C34
	// RVA: 0x1CD81DC Offset: 0x1CD81DC VA: 0x1CD81DC
	private static void InternalConnectResponseCallback(long localClientId, IntPtr response, IntPtr userData) { }

	// RVA: 0x1CD8834 Offset: 0x1CD8834 VA: 0x1CD8834
	internal void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, NativeMessageListenerHelper listener) { }

	// RVA: 0x1CD88C4 Offset: 0x1CD88C4 VA: 0x1CD88C4
	internal void DisconnectFromEndpoint(string remoteEndpointId) { }

	// RVA: 0x1CD88F0 Offset: 0x1CD88F0 VA: 0x1CD88F0
	internal void StopAllConnections() { }

	// RVA: 0x1CD890C Offset: 0x1CD890C VA: 0x1CD890C
	internal void StartDiscovery(string serviceId, long duration, NativeEndpointDiscoveryListenerHelper listener) { }

	// RVA: 0x1CD897C Offset: 0x1CD897C VA: 0x1CD897C
	internal void StopDiscovery(string serviceId) { }

	// RVA: 0x1CD89A8 Offset: 0x1CD89A8 VA: 0x1CD89A8
	internal void RejectConnectionRequest(string remoteEndpointId) { }

	// RVA: 0x1CD89D4 Offset: 0x1CD89D4 VA: 0x1CD89D4
	internal void Shutdown() { }

	// RVA: 0x1CD89F0 Offset: 0x1CD89F0 VA: 0x1CD89F0
	public string get_AppBundleId() { }

	// RVA: 0x1CD8BF0 Offset: 0x1CD8BF0 VA: 0x1CD8BF0
	internal static string ReadServiceId() { }

	// RVA: 0x1CD9188 Offset: 0x1CD9188 VA: 0x1CD9188
	public static string get_ServiceId() { }

	// RVA: 0x1CD91F0 Offset: 0x1CD91F0 VA: 0x1CD91F0
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D1F8 Offset: 0xE3D1F8 VA: 0xE3D1F8
[Serializable]
