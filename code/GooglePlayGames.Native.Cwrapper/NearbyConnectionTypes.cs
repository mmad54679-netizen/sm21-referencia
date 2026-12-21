// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 565976-566032

internal static class NearbyConnectionTypes // TypeDefIndex: 11353
{
	// Methods

	// RVA: 0x2884214 Offset: 0x2884214 VA: 0x2884214
	internal static extern void AppIdentifier_Dispose(HandleRef self) { }

	// RVA: 0x2884294 Offset: 0x2884294 VA: 0x2884294
	internal static extern UIntPtr AppIdentifier_GetIdentifier(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2884334 Offset: 0x2884334 VA: 0x2884334
	internal static extern void StartAdvertisingResult_Dispose(HandleRef self) { }

	// RVA: 0x28843B4 Offset: 0x28843B4 VA: 0x28843B4
	internal static extern int StartAdvertisingResult_GetStatus(HandleRef self) { }

	// RVA: 0x2884434 Offset: 0x2884434 VA: 0x2884434
	internal static extern UIntPtr StartAdvertisingResult_GetLocalEndpointName(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x28844D4 Offset: 0x28844D4 VA: 0x28844D4
	internal static extern void EndpointDetails_Dispose(HandleRef self) { }

	// RVA: 0x2884554 Offset: 0x2884554 VA: 0x2884554
	internal static extern UIntPtr EndpointDetails_GetEndpointId(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x28845F4 Offset: 0x28845F4 VA: 0x28845F4
	internal static extern UIntPtr EndpointDetails_GetName(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2884694 Offset: 0x2884694 VA: 0x2884694
	internal static extern UIntPtr EndpointDetails_GetServiceId(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2884734 Offset: 0x2884734 VA: 0x2884734
	internal static extern void ConnectionRequest_Dispose(HandleRef self) { }

	// RVA: 0x28847B4 Offset: 0x28847B4 VA: 0x28847B4
	internal static extern UIntPtr ConnectionRequest_GetRemoteEndpointId(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2884854 Offset: 0x2884854 VA: 0x2884854
	internal static extern UIntPtr ConnectionRequest_GetRemoteEndpointName(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x28848F4 Offset: 0x28848F4 VA: 0x28848F4
	internal static extern UIntPtr ConnectionRequest_GetPayload(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2884994 Offset: 0x2884994 VA: 0x2884994
	internal static extern void ConnectionResponse_Dispose(HandleRef self) { }

	// RVA: 0x2884A14 Offset: 0x2884A14 VA: 0x2884A14
	internal static extern UIntPtr ConnectionResponse_GetRemoteEndpointId(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2884AB4 Offset: 0x2884AB4 VA: 0x2884AB4
	internal static extern NearbyConnectionTypes.ConnectionResponse_ResponseCode ConnectionResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2884B34 Offset: 0x2884B34 VA: 0x2884B34
	internal static extern UIntPtr ConnectionResponse_GetPayload(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }
}

// Namespace: 
