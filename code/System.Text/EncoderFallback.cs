// namespace: System.Text
// kind: class
// source: dump.cs lines 59472-59507

public abstract class EncoderFallback // TypeDefIndex: 449
{
	// Fields
	internal bool bIsMicrosoftBestFitFallback; // 0x10
	private static EncoderFallback replacementFallback; // 0x0
	private static EncoderFallback exceptionFallback; // 0x8
	private static object s_InternalSyncObject; // 0x10

	// Properties
	private static object InternalSyncObject { get; }
	public static EncoderFallback ReplacementFallback { get; }
	public static EncoderFallback ExceptionFallback { get; }
	public abstract int MaxCharCount { get; }

	// Methods

	// RVA: 0x23793A8 Offset: 0x23793A8 VA: 0x23793A8
	private static object get_InternalSyncObject() { }

	// RVA: 0x2372F7C Offset: 0x2372F7C VA: 0x2372F7C
	public static EncoderFallback get_ReplacementFallback() { }

	// RVA: 0x237948C Offset: 0x237948C VA: 0x237948C
	public static EncoderFallback get_ExceptionFallback() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract EncoderFallbackBuffer CreateFallbackBuffer();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract int get_MaxCharCount();

	// RVA: 0x2378B10 Offset: 0x2378B10 VA: 0x2378B10
	protected void .ctor() { }
}

// Namespace: System.Text
