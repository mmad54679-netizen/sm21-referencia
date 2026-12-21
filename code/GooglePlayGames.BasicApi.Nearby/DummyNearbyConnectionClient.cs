// namespace: GooglePlayGames.BasicApi.Nearby
// kind: class
// source: dump.cs lines 570048-570107

public class DummyNearbyConnectionClient : INearbyConnectionClient // TypeDefIndex: 11506
{
	// Methods

	// RVA: 0x12D84D0 Offset: 0x12D84D0 VA: 0x12D84D0 Slot: 4
	public int MaxUnreliableMessagePayloadLength() { }

	// RVA: 0x12D84D8 Offset: 0x12D84D8 VA: 0x12D84D8 Slot: 5
	public int MaxReliableMessagePayloadLength() { }

	// RVA: 0x12D84E0 Offset: 0x12D84E0 VA: 0x12D84E0 Slot: 6
	public void SendReliable(List<string> recipientEndpointIds, byte[] payload) { }

	// RVA: 0x12D854C Offset: 0x12D854C VA: 0x12D854C Slot: 7
	public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload) { }

	// RVA: 0x12D85B8 Offset: 0x12D85B8 VA: 0x12D85B8 Slot: 8
	public void StartAdvertising(string name, List<string> appIdentifiers, Nullable<TimeSpan> advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback) { }

	// RVA: 0x12D8644 Offset: 0x12D8644 VA: 0x12D8644 Slot: 9
	public void StopAdvertising() { }

	// RVA: 0x12D86B0 Offset: 0x12D86B0 VA: 0x12D86B0 Slot: 10
	public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener) { }

	// RVA: 0x12D879C Offset: 0x12D879C VA: 0x12D879C Slot: 11
	public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener) { }

	// RVA: 0x12D8808 Offset: 0x12D8808 VA: 0x12D8808 Slot: 12
	public void StartDiscovery(string serviceId, Nullable<TimeSpan> advertisingTimeout, IDiscoveryListener listener) { }

	// RVA: 0x12D8874 Offset: 0x12D8874 VA: 0x12D8874 Slot: 13
	public void StopDiscovery(string serviceId) { }

	// RVA: 0x12D88E0 Offset: 0x12D88E0 VA: 0x12D88E0 Slot: 14
	public void RejectConnectionRequest(string requestingEndpointId) { }

	// RVA: 0x12D894C Offset: 0x12D894C VA: 0x12D894C Slot: 15
	public void DisconnectFromEndpoint(string remoteEndpointId) { }

	// RVA: 0x12D89B8 Offset: 0x12D89B8 VA: 0x12D89B8 Slot: 16
	public void StopAllConnections() { }

	// RVA: 0x12D8A24 Offset: 0x12D8A24 VA: 0x12D8A24
	public string LocalEndpointId() { }

	// RVA: 0x12D8A74 Offset: 0x12D8A74 VA: 0x12D8A74
	public string LocalDeviceId() { }

	// RVA: 0x12D8ABC Offset: 0x12D8ABC VA: 0x12D8ABC Slot: 17
	public string GetAppBundleId() { }

	// RVA: 0x12D8B04 Offset: 0x12D8B04 VA: 0x12D8B04 Slot: 18
	public string GetServiceId() { }

	// RVA: 0x12D8B4C Offset: 0x12D8B4C VA: 0x12D8B4C
	public void .ctor() { }
}

// Namespace: GooglePlayGames.BasicApi.Nearby
