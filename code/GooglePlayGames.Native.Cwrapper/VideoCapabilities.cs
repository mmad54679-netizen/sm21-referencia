// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 567997-568023

internal static class VideoCapabilities // TypeDefIndex: 11444
{
	// Methods

	// RVA: 0x220B5F8 Offset: 0x220B5F8 VA: 0x220B5F8
	internal static extern bool VideoCapabilities_IsCameraSupported(HandleRef self) { }

	// RVA: 0x220B680 Offset: 0x220B680 VA: 0x220B680
	internal static extern bool VideoCapabilities_IsMicSupported(HandleRef self) { }

	// RVA: 0x220B708 Offset: 0x220B708 VA: 0x220B708
	internal static extern bool VideoCapabilities_IsWriteStorageSupported(HandleRef self) { }

	// RVA: 0x220B790 Offset: 0x220B790 VA: 0x220B790
	internal static extern bool VideoCapabilities_SupportsCaptureMode(HandleRef self, Types.VideoCaptureMode capture_mode) { }

	// RVA: 0x220B828 Offset: 0x220B828 VA: 0x220B828
	internal static extern bool VideoCapabilities_SupportsQualityLevel(HandleRef self, Types.VideoQualityLevel quality_level) { }

	// RVA: 0x220B8C0 Offset: 0x220B8C0 VA: 0x220B8C0
	internal static extern void VideoCapabilities_Dispose(HandleRef self) { }

	// RVA: 0x220B940 Offset: 0x220B940 VA: 0x220B940
	internal static extern bool VideoCapabilities_Valid(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
