// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563207-563236

internal class NativeVideoCapabilities : BaseReferenceHolder // TypeDefIndex: 11252
{
	// Methods

	// RVA: 0x1CD7D2C Offset: 0x1CD7D2C VA: 0x1CD7D2C
	internal void .ctor(IntPtr selfPtr) { }

	// RVA: 0x1CD7DA4 Offset: 0x1CD7DA4 VA: 0x1CD7DA4 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1CD7DB4 Offset: 0x1CD7DB4 VA: 0x1CD7DB4
	internal bool IsCameraSupported() { }

	// RVA: 0x1CD7DD0 Offset: 0x1CD7DD0 VA: 0x1CD7DD0
	internal bool IsMicSupported() { }

	// RVA: 0x1CD7DEC Offset: 0x1CD7DEC VA: 0x1CD7DEC
	internal bool IsWriteStorageSupported() { }

	// RVA: 0x1CD7E08 Offset: 0x1CD7E08 VA: 0x1CD7E08
	internal bool SupportsCaptureMode(Types.VideoCaptureMode captureMode) { }

	// RVA: 0x1CD7E34 Offset: 0x1CD7E34 VA: 0x1CD7E34
	internal bool SupportsQualityLevel(Types.VideoQualityLevel qualityLevel) { }

	// RVA: 0x1CD7E60 Offset: 0x1CD7E60 VA: 0x1CD7E60
	internal static NativeVideoCapabilities FromPointer(IntPtr pointer) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
