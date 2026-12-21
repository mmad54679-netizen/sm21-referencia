// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 564739-564793

internal class VideoManager // TypeDefIndex: 11298
{
	// Fields
	private readonly GameServices mServices; // 0x10

	// Properties
	internal int NumCaptureModes { get; }
	internal int NumQualityLevels { get; }

	// Methods

	// RVA: 0x1CE3808 Offset: 0x1CE3808 VA: 0x1CE3808
	internal void .ctor(GameServices services) { }

	// RVA: 0x1CE3878 Offset: 0x1CE3878 VA: 0x1CE3878
	internal int get_NumCaptureModes() { }

	// RVA: 0x1CE3880 Offset: 0x1CE3880 VA: 0x1CE3880
	internal int get_NumQualityLevels() { }

	// RVA: 0x1CE3888 Offset: 0x1CE3888 VA: 0x1CE3888
	internal void GetCaptureCapabilities(Action<GetCaptureCapabilitiesResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE647EC Offset: 0xE647EC VA: 0xE647EC
	// RVA: 0x1CE3670 Offset: 0x1CE3670 VA: 0x1CE3670
	internal static void InternalCaptureCapabilitiesCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CE39A4 Offset: 0x1CE39A4 VA: 0x1CE39A4
	internal void ShowCaptureOverlay() { }

	// RVA: 0x1CE39CC Offset: 0x1CE39CC VA: 0x1CE39CC
	internal void GetCaptureState(Action<GetCaptureStateResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64850 Offset: 0xE64850 VA: 0xE64850
	// RVA: 0x1CE36F8 Offset: 0x1CE36F8 VA: 0x1CE36F8
	internal static void InternalCaptureStateCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CE3AE8 Offset: 0x1CE3AE8 VA: 0x1CE3AE8
	internal void IsCaptureAvailable(Types.VideoCaptureMode captureMode, Action<IsCaptureAvailableResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE648B4 Offset: 0xE648B4 VA: 0xE648B4
	// RVA: 0x1CE3780 Offset: 0x1CE3780 VA: 0x1CE3780
	internal static void InternalIsCaptureAvailableCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CE3C0C Offset: 0x1CE3C0C VA: 0x1CE3C0C
	internal bool IsCaptureSupported() { }

	// RVA: 0x1CE3C34 Offset: 0x1CE3C34 VA: 0x1CE3C34
	internal void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListenerHelper helper) { }

	// RVA: 0x1CE3C94 Offset: 0x1CE3C94 VA: 0x1CE3C94
	internal void UnregisterCaptureOverlayStateChangedListener() { }
}

// Namespace: GooglePlayGames.Native.PInvoke
