// namespace: GooglePlayGames.Native
// kind: class
// source: dump.cs lines 558701-558769

internal class NativeNearbyConnectionsClient : INearbyConnectionClient // TypeDefIndex: 11094
{
	// Fields
	private readonly NearbyConnectionsManager mManager; // 0x10

	// Methods

	// RVA: 0x2212854 Offset: 0x2212854 VA: 0x2212854
	internal void .ctor(NearbyConnectionsManager manager) { }

	// RVA: 0x2212B3C Offset: 0x2212B3C VA: 0x2212B3C Slot: 4
	public int MaxUnreliableMessagePayloadLength() { }

	// RVA: 0x2212B44 Offset: 0x2212B44 VA: 0x2212B44 Slot: 5
	public int MaxReliableMessagePayloadLength() { }

	// RVA: 0x2212B4C Offset: 0x2212B4C VA: 0x2212B4C Slot: 6
	public void SendReliable(List<string> recipientEndpointIds, byte[] payload) { }

	// RVA: 0x2212E20 Offset: 0x2212E20 VA: 0x2212E20 Slot: 7
	public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload) { }

	// RVA: 0x2212B54 Offset: 0x2212B54 VA: 0x2212B54
	private void InternalSend(List<string> recipientEndpointIds, byte[] payload, bool isReliable) { }

	// RVA: 0x2212E28 Offset: 0x2212E28 VA: 0x2212E28 Slot: 8
	public void StartAdvertising(string name, List<string> appIdentifiers, Nullable<TimeSpan> advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> requestCallback) { }

	// RVA: 0x22130E4 Offset: 0x22130E4 VA: 0x22130E4
	private static long ToTimeoutMillis(Nullable<TimeSpan> span) { }

	// RVA: 0x2213188 Offset: 0x2213188 VA: 0x2213188 Slot: 9
	public void StopAdvertising() { }

	// RVA: 0x22131A4 Offset: 0x22131A4 VA: 0x22131A4 Slot: 10
	public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener) { }

	// RVA: 0x2213410 Offset: 0x2213410 VA: 0x2213410
	private static NativeMessageListenerHelper ToMessageListener(IMessageListener listener) { }

	// RVA: 0x22135BC Offset: 0x22135BC VA: 0x22135BC Slot: 11
	public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener) { }

	// RVA: 0x22136E8 Offset: 0x22136E8 VA: 0x22136E8 Slot: 12
	public void StartDiscovery(string serviceId, Nullable<TimeSpan> advertisingTimeout, IDiscoveryListener listener) { }

	// RVA: 0x2213868 Offset: 0x2213868 VA: 0x2213868
	private static NativeEndpointDiscoveryListenerHelper ToDiscoveryListener(IDiscoveryListener listener) { }

	// RVA: 0x2213A1C Offset: 0x2213A1C VA: 0x2213A1C Slot: 13
	public void StopDiscovery(string serviceId) { }

	// RVA: 0x2213A9C Offset: 0x2213A9C VA: 0x2213A9C Slot: 14
	public void RejectConnectionRequest(string requestingEndpointId) { }

	// RVA: 0x2213B1C Offset: 0x2213B1C VA: 0x2213B1C Slot: 15
	public void DisconnectFromEndpoint(string remoteEndpointId) { }

	// RVA: 0x2213B38 Offset: 0x2213B38 VA: 0x2213B38 Slot: 16
	public void StopAllConnections() { }

	// RVA: 0x2213B54 Offset: 0x2213B54 VA: 0x2213B54 Slot: 17
	public string GetAppBundleId() { }

	// RVA: 0x2213B70 Offset: 0x2213B70 VA: 0x2213B70 Slot: 18
	public string GetServiceId() { }
}

// Namespace: 
