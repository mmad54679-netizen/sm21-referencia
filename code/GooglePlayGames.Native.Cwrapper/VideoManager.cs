// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 568051-568104

internal static class VideoManager // TypeDefIndex: 11446
{
	// Methods

	// RVA: 0x220BD68 Offset: 0x220BD68 VA: 0x220BD68
	internal static extern void VideoManager_GetCaptureCapabilities(HandleRef self, VideoManager.CaptureCapabilitiesCallback callback, IntPtr callback_arg) { }

	// RVA: 0x220BE08 Offset: 0x220BE08 VA: 0x220BE08
	internal static extern void VideoManager_ShowCaptureOverlay(HandleRef self) { }

	// RVA: 0x220BE88 Offset: 0x220BE88 VA: 0x220BE88
	internal static extern void VideoManager_GetCaptureState(HandleRef self, VideoManager.CaptureStateCallback callback, IntPtr callback_arg) { }

	// RVA: 0x220BF28 Offset: 0x220BF28 VA: 0x220BF28
	internal static extern void VideoManager_IsCaptureAvailable(HandleRef self, Types.VideoCaptureMode capture_mode, VideoManager.IsCaptureAvailableCallback callback, IntPtr callback_arg) { }

	// RVA: 0x220BFD8 Offset: 0x220BFD8 VA: 0x220BFD8
	internal static extern bool VideoManager_IsCaptureSupported(HandleRef self) { }

	// RVA: 0x220C060 Offset: 0x220C060 VA: 0x220C060
	internal static extern void VideoManager_RegisterCaptureOverlayStateChangedListener(HandleRef self, IntPtr helper) { }

	// RVA: 0x220C0F0 Offset: 0x220C0F0 VA: 0x220C0F0
	internal static extern void VideoManager_UnregisterCaptureOverlayStateChangedListener(HandleRef self) { }

	// RVA: 0x220C170 Offset: 0x220C170 VA: 0x220C170
	internal static extern void VideoManager_GetCaptureCapabilitiesResponse_Dispose(HandleRef self) { }

	// RVA: 0x220C1F0 Offset: 0x220C1F0 VA: 0x220C1F0
	internal static extern CommonErrorStatus.ResponseStatus VideoManager_GetCaptureCapabilitiesResponse_GetStatus(HandleRef self) { }

	// RVA: 0x220C270 Offset: 0x220C270 VA: 0x220C270
	internal static extern IntPtr VideoManager_GetCaptureCapabilitiesResponse_GetVideoCapabilities(HandleRef self) { }

	// RVA: 0x220C2F0 Offset: 0x220C2F0 VA: 0x220C2F0
	internal static extern void VideoManager_GetCaptureStateResponse_Dispose(HandleRef self) { }

	// RVA: 0x220C370 Offset: 0x220C370 VA: 0x220C370
	internal static extern CommonErrorStatus.ResponseStatus VideoManager_GetCaptureStateResponse_GetStatus(HandleRef self) { }

	// RVA: 0x220C3F0 Offset: 0x220C3F0 VA: 0x220C3F0
	internal static extern IntPtr VideoManager_GetCaptureStateResponse_GetVideoCaptureState(HandleRef self) { }

	// RVA: 0x220C470 Offset: 0x220C470 VA: 0x220C470
	internal static extern void VideoManager_IsCaptureAvailableResponse_Dispose(HandleRef self) { }

	// RVA: 0x220C4F0 Offset: 0x220C4F0 VA: 0x220C4F0
	internal static extern CommonErrorStatus.ResponseStatus VideoManager_IsCaptureAvailableResponse_GetStatus(HandleRef self) { }

	// RVA: 0x220C570 Offset: 0x220C570 VA: 0x220C570
	internal static extern bool VideoManager_IsCaptureAvailableResponse_GetIsCaptureAvailable(HandleRef self) { }
}

// Namespace: 
