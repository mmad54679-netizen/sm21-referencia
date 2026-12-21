// namespace: GooglePlayGames.BasicApi.Video
// kind: class
// source: dump.cs lines 569695-569735

public class VideoCaptureState // TypeDefIndex: 11492
{
	// Fields
	private bool mIsCapturing; // 0x10
	private VideoCaptureMode mCaptureMode; // 0x14
	private VideoQualityLevel mQualityLevel; // 0x18
	private bool mIsOverlayVisible; // 0x1C
	private bool mIsPaused; // 0x1D

	// Properties
	public bool IsCapturing { get; }
	public VideoCaptureMode CaptureMode { get; }
	public VideoQualityLevel QualityLevel { get; }
	public bool IsOverlayVisible { get; }
	public bool IsPaused { get; }

	// Methods

	// RVA: 0x287774C Offset: 0x287774C VA: 0x287774C
	internal void .ctor(bool isCapturing, VideoCaptureMode captureMode, VideoQualityLevel qualityLevel, bool isOverlayVisible, bool isPaused) { }

	// RVA: 0x28777B0 Offset: 0x28777B0 VA: 0x28777B0
	public bool get_IsCapturing() { }

	// RVA: 0x28777B8 Offset: 0x28777B8 VA: 0x28777B8
	public VideoCaptureMode get_CaptureMode() { }

	// RVA: 0x28777C0 Offset: 0x28777C0 VA: 0x28777C0
	public VideoQualityLevel get_QualityLevel() { }

	// RVA: 0x28777C8 Offset: 0x28777C8 VA: 0x28777C8
	public bool get_IsOverlayVisible() { }

	// RVA: 0x28777D0 Offset: 0x28777D0 VA: 0x28777D0
	public bool get_IsPaused() { }

	// RVA: 0x28777D8 Offset: 0x28777D8 VA: 0x28777D8 Slot: 3
	public override string ToString() { }
}

// Namespace: GooglePlayGames.BasicApi.SavedGame
