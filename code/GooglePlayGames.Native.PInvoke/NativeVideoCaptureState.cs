// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563237-563266

internal class NativeVideoCaptureState : BaseReferenceHolder // TypeDefIndex: 11253
{
	// Methods

	// RVA: 0x1CD7EFC Offset: 0x1CD7EFC VA: 0x1CD7EFC
	internal void .ctor(IntPtr selfPtr) { }

	// RVA: 0x1CD7F74 Offset: 0x1CD7F74 VA: 0x1CD7F74 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1CD7F84 Offset: 0x1CD7F84 VA: 0x1CD7F84
	internal bool IsCapturing() { }

	// RVA: 0x1CD7FA0 Offset: 0x1CD7FA0 VA: 0x1CD7FA0
	internal Types.VideoCaptureMode CaptureMode() { }

	// RVA: 0x1CD7FBC Offset: 0x1CD7FBC VA: 0x1CD7FBC
	internal Types.VideoQualityLevel QualityLevel() { }

	// RVA: 0x1CD7FD8 Offset: 0x1CD7FD8 VA: 0x1CD7FD8
	internal bool IsOverlayVisible() { }

	// RVA: 0x1CD7FF4 Offset: 0x1CD7FF4 VA: 0x1CD7FF4
	internal bool IsPaused() { }

	// RVA: 0x1CD8010 Offset: 0x1CD8010 VA: 0x1CD8010
	internal static NativeVideoCaptureState FromPointer(IntPtr pointer) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
