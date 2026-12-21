// namespace: GooglePlayGames.BasicApi.Video
// kind: class
// source: dump.cs lines 569631-569671

public class VideoCapabilities // TypeDefIndex: 11490
{
	// Fields
	private bool mIsCameraSupported; // 0x10
	private bool mIsMicSupported; // 0x11
	private bool mIsWriteStorageSupported; // 0x12
	private bool[] mCaptureModesSupported; // 0x18
	private bool[] mQualityLevelsSupported; // 0x20

	// Properties
	public bool IsCameraSupported { get; }
	public bool IsMicSupported { get; }
	public bool IsWriteStorageSupported { get; }

	// Methods

	// RVA: 0x287711C Offset: 0x287711C VA: 0x287711C
	internal void .ctor(bool isCameraSupported, bool isMicSupported, bool isWriteStorageSupported, bool[] captureModesSupported, bool[] qualityLevelsSupported) { }

	// RVA: 0x2877180 Offset: 0x2877180 VA: 0x2877180
	public bool get_IsCameraSupported() { }

	// RVA: 0x2877188 Offset: 0x2877188 VA: 0x2877188
	public bool get_IsMicSupported() { }

	// RVA: 0x2877190 Offset: 0x2877190 VA: 0x2877190
	public bool get_IsWriteStorageSupported() { }

	// RVA: 0x2877198 Offset: 0x2877198 VA: 0x2877198
	public bool SupportsCaptureMode(VideoCaptureMode captureMode) { }

	// RVA: 0x287725C Offset: 0x287725C VA: 0x287725C
	public bool SupportsQualityLevel(VideoQualityLevel qualityLevel) { }

	// RVA: 0x2877320 Offset: 0x2877320 VA: 0x2877320 Slot: 3
	public override string ToString() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D318 Offset: 0xE3D318 VA: 0xE3D318
[Serializable]
