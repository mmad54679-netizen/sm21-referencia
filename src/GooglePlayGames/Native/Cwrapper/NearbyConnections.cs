using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class NearbyConnections
{
	[PreserveSig]
	internal static extern void NearbyConnections_StartDiscovery(HandleRef self, string service_id, long duration, IntPtr helper);

	[PreserveSig]
	internal static extern void NearbyConnections_RejectConnectionRequest(HandleRef self, string remote_endpoint_id);

	[PreserveSig]
	internal static extern void NearbyConnections_Disconnect(HandleRef self, string remote_endpoint_id);

	[PreserveSig]
	internal static extern void NearbyConnections_SendUnreliableMessage(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size);

	[PreserveSig]
	internal static extern void NearbyConnections_StopAdvertising(HandleRef self);

	[PreserveSig]
	internal static extern void NearbyConnections_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern void NearbyConnections_SendReliableMessage(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size);

	[PreserveSig]
	internal static extern void NearbyConnections_StopDiscovery(HandleRef self, string service_id);

	[PreserveSig]
	internal static extern void NearbyConnections_SendConnectionRequest(HandleRef self, string name, string remote_endpoint_id, byte[] payload, UIntPtr payload_size, NearbyConnectionTypes.ConnectionResponseCallback callback, IntPtr callback_arg, IntPtr helper);

	[PreserveSig]
	internal static extern void NearbyConnections_StartAdvertising(HandleRef self, string name, IntPtr[] app_identifiers, UIntPtr app_identifiers_size, long duration, NearbyConnectionTypes.StartAdvertisingCallback start_advertising_callback, IntPtr start_advertising_callback_arg, NearbyConnectionTypes.ConnectionRequestCallback request_callback, IntPtr request_callback_arg);

	[PreserveSig]
	internal static extern void NearbyConnections_Stop(HandleRef self);

	[PreserveSig]
	internal static extern void NearbyConnections_AcceptConnectionRequest(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size, IntPtr helper);
}
