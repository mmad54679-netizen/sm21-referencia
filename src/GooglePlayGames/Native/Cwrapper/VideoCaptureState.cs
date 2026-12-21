using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class VideoCaptureState
{
	[PreserveSig]
	internal static extern bool VideoCaptureState_IsCapturing(HandleRef self);

	[PreserveSig]
	internal static extern Types.VideoCaptureMode VideoCaptureState_CaptureMode(HandleRef self);

	[PreserveSig]
	internal static extern Types.VideoQualityLevel VideoCaptureState_QualityLevel(HandleRef self);

	[PreserveSig]
	internal static extern bool VideoCaptureState_IsOverlayVisible(HandleRef self);

	[PreserveSig]
	internal static extern bool VideoCaptureState_IsPaused(HandleRef self);

	[PreserveSig]
	internal static extern void VideoCaptureState_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern bool VideoCaptureState_Valid(HandleRef self);
}
