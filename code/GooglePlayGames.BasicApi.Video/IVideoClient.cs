// namespace: GooglePlayGames.BasicApi.Video
// kind: interface
// source: dump.cs lines 569604-569630

public interface IVideoClient // TypeDefIndex: 11489
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void GetCaptureCapabilities(Action<ResponseStatus, VideoCapabilities> callback);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void ShowCaptureOverlay();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void GetCaptureState(Action<ResponseStatus, VideoCaptureState> callback);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void IsCaptureAvailable(VideoCaptureMode captureMode, Action<ResponseStatus, bool> callback);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool IsCaptureSupported();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListener listener);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void UnregisterCaptureOverlayStateChangedListener();
}

// Namespace: GooglePlayGames.BasicApi.Video
