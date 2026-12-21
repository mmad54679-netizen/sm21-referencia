// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 566100-566141

internal static class NearbyConnections // TypeDefIndex: 11358
{
	// Methods

	// RVA: 0x2885624 Offset: 0x2885624 VA: 0x2885624
	internal static extern void NearbyConnections_StartDiscovery(HandleRef self, string service_id, long duration, IntPtr helper) { }

	// RVA: 0x28856DC Offset: 0x28856DC VA: 0x28856DC
	internal static extern void NearbyConnections_RejectConnectionRequest(HandleRef self, string remote_endpoint_id) { }

	// RVA: 0x2885780 Offset: 0x2885780 VA: 0x2885780
	internal static extern void NearbyConnections_Disconnect(HandleRef self, string remote_endpoint_id) { }

	// RVA: 0x2885824 Offset: 0x2885824 VA: 0x2885824
	internal static extern void NearbyConnections_SendUnreliableMessage(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size) { }

	// RVA: 0x28858E8 Offset: 0x28858E8 VA: 0x28858E8
	internal static extern void NearbyConnections_StopAdvertising(HandleRef self) { }

	// RVA: 0x2885968 Offset: 0x2885968 VA: 0x2885968
	internal static extern void NearbyConnections_Dispose(HandleRef self) { }

	// RVA: 0x28859E8 Offset: 0x28859E8 VA: 0x28859E8
	internal static extern void NearbyConnections_SendReliableMessage(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size) { }

	// RVA: 0x2885AAC Offset: 0x2885AAC VA: 0x2885AAC
	internal static extern void NearbyConnections_StopDiscovery(HandleRef self, string service_id) { }

	// RVA: 0x2885B50 Offset: 0x2885B50 VA: 0x2885B50
	internal static extern void NearbyConnections_SendConnectionRequest(HandleRef self, string name, string remote_endpoint_id, byte[] payload, UIntPtr payload_size, NearbyConnectionTypes.ConnectionResponseCallback callback, IntPtr callback_arg, IntPtr helper) { }

	// RVA: 0x2885C64 Offset: 0x2885C64 VA: 0x2885C64
	internal static extern void NearbyConnections_StartAdvertising(HandleRef self, string name, IntPtr[] app_identifiers, UIntPtr app_identifiers_size, long duration, NearbyConnectionTypes.StartAdvertisingCallback start_advertising_callback, IntPtr start_advertising_callback_arg, NearbyConnectionTypes.ConnectionRequestCallback request_callback, IntPtr request_callback_arg) { }

	// RVA: 0x2885D74 Offset: 0x2885D74 VA: 0x2885D74
	internal static extern void NearbyConnections_Stop(HandleRef self) { }

	// RVA: 0x2885DF4 Offset: 0x2885DF4 VA: 0x2885DF4
	internal static extern void NearbyConnections_AcceptConnectionRequest(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size, IntPtr helper) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
