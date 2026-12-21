// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 561819-561840

internal class CaptureOverlayStateListenerHelper : BaseReferenceHolder // TypeDefIndex: 11211
{
	// Methods

	// RVA: 0x1DD3E68 Offset: 0x1DD3E68 VA: 0x1DD3E68
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DD3EDC Offset: 0x1DD3EDC VA: 0x1DD3EDC Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DD1790 Offset: 0x1DD1790 VA: 0x1DD1790
	internal CaptureOverlayStateListenerHelper SetOnCaptureOverlayStateChangedCallback(Action<Types.VideoCaptureOverlayState> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63374 Offset: 0xE63374 VA: 0xE63374
	// RVA: 0x1DD3D08 Offset: 0x1DD3D08 VA: 0x1DD3D08
	internal static void InternalOnCaptureOverlayStateChangedCallback(Types.VideoCaptureOverlayState response, IntPtr data) { }

	// RVA: 0x1DD1724 Offset: 0x1DD1724 VA: 0x1DD1724
	internal static CaptureOverlayStateListenerHelper Create() { }
}

// Namespace: GooglePlayGames.Native.PInvoke
