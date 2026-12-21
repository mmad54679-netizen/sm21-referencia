using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class VideoCapabilities
{
	[PreserveSig]
	internal static extern bool VideoCapabilities_IsCameraSupported(HandleRef self);

	[PreserveSig]
	internal static extern bool VideoCapabilities_IsMicSupported(HandleRef self);

	[PreserveSig]
	internal static extern bool VideoCapabilities_IsWriteStorageSupported(HandleRef self);

	[PreserveSig]
	internal static extern bool VideoCapabilities_SupportsCaptureMode(HandleRef self, Types.VideoCaptureMode capture_mode);

	[PreserveSig]
	internal static extern bool VideoCapabilities_SupportsQualityLevel(HandleRef self, Types.VideoQualityLevel quality_level);

	[PreserveSig]
	internal static extern void VideoCapabilities_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern bool VideoCapabilities_Valid(HandleRef self);
}
