// namespace: System.Text
// kind: class
// source: dump.cs lines 59047-59082

public abstract class DecoderFallback // TypeDefIndex: 438
{
	// Fields
	internal bool bIsMicrosoftBestFitFallback; // 0x10
	private static DecoderFallback replacementFallback; // 0x0
	private static DecoderFallback exceptionFallback; // 0x8
	private static object s_InternalSyncObject; // 0x10

	// Properties
	private static object InternalSyncObject { get; }
	public static DecoderFallback ReplacementFallback { get; }
	public static DecoderFallback ExceptionFallback { get; }
	public abstract int MaxCharCount { get; }

	// Methods

	// RVA: 0x2376594 Offset: 0x2376594 VA: 0x2376594
	private static object get_InternalSyncObject() { }

	// RVA: 0x23730A4 Offset: 0x23730A4 VA: 0x23730A4
	public static DecoderFallback get_ReplacementFallback() { }

	// RVA: 0x2376678 Offset: 0x2376678 VA: 0x2376678
	public static DecoderFallback get_ExceptionFallback() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract DecoderFallbackBuffer CreateFallbackBuffer();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract int get_MaxCharCount();

	// RVA: 0x23760C0 Offset: 0x23760C0 VA: 0x23760C0
	protected void .ctor() { }
}

// Namespace: System.Text
