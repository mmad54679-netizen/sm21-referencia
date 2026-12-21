// namespace: GooglePlayGames.Native
// kind: class
// source: dump.cs lines 560909-560948

internal class NativeVideoClient : IVideoClient // TypeDefIndex: 11183
{
	// Fields
	private readonly VideoManager mManager; // 0x10

	// Methods

	// RVA: 0x1DD0FB8 Offset: 0x1DD0FB8 VA: 0x1DD0FB8
	internal void .ctor(VideoManager manager) { }

	// RVA: 0x1DD1028 Offset: 0x1DD1028 VA: 0x1DD1028 Slot: 4
	public void GetCaptureCapabilities(Action<ResponseStatus, VideoCapabilities> callback) { }

	// RVA: 0x1DD1118 Offset: 0x1DD1118 VA: 0x1DD1118
	private VideoCapabilities FromNativeVideoCapabilities(NativeVideoCapabilities capabilities) { }

	// RVA: 0x1DD1310 Offset: 0x1DD1310 VA: 0x1DD1310 Slot: 5
	public void ShowCaptureOverlay() { }

	// RVA: 0x1DD132C Offset: 0x1DD132C VA: 0x1DD132C Slot: 6
	public void GetCaptureState(Action<ResponseStatus, VideoCaptureState> callback) { }

	// RVA: 0x1DD141C Offset: 0x1DD141C VA: 0x1DD141C
	private VideoCaptureState FromNativeVideoCaptureState(NativeVideoCaptureState captureState) { }

	// RVA: 0x1DD150C Offset: 0x1DD150C VA: 0x1DD150C Slot: 7
	public void IsCaptureAvailable(VideoCaptureMode captureMode, Action<ResponseStatus, bool> callback) { }

	// RVA: 0x1DD1618 Offset: 0x1DD1618 VA: 0x1DD1618 Slot: 8
	public bool IsCaptureSupported() { }

	// RVA: 0x1DD1634 Offset: 0x1DD1634 VA: 0x1DD1634 Slot: 9
	public void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListener listener) { }

	// RVA: 0x1DD1864 Offset: 0x1DD1864 VA: 0x1DD1864 Slot: 10
	public void UnregisterCaptureOverlayStateChangedListener() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D0E8 Offset: 0xE3D0E8 VA: 0xE3D0E8
