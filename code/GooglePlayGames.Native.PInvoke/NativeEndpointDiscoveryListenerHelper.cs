// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562555-562580

internal class NativeEndpointDiscoveryListenerHelper : BaseReferenceHolder // TypeDefIndex: 11234
{
	// Methods

	// RVA: 0x1DDA460 Offset: 0x1DDA460 VA: 0x1DDA460
	internal void .ctor() { }

	// RVA: 0x1DDA4D8 Offset: 0x1DDA4D8 VA: 0x1DDA4D8 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DDA4E8 Offset: 0x1DDA4E8 VA: 0x1DDA4E8
	internal void SetOnEndpointFound(Action<long, NativeEndpointDetails> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE6386C Offset: 0xE6386C VA: 0xE6386C
	// RVA: 0x1DDA264 Offset: 0x1DDA264 VA: 0x1DDA264
	private static void InternalOnEndpointFoundCallback(long id, IntPtr data, IntPtr userData) { }

	// RVA: 0x1DDA5F8 Offset: 0x1DDA5F8 VA: 0x1DDA5F8
	internal void SetOnEndpointLostCallback(Action<long, string> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE638D0 Offset: 0xE638D0 VA: 0xE638D0
	// RVA: 0x1DDA2FC Offset: 0x1DDA2FC VA: 0x1DDA2FC
	private static void InternalOnEndpointLostCallback(long id, string lostEndpointId, IntPtr userData) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
