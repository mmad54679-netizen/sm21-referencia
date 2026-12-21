// namespace: System.Text
// kind: class
// source: dump.cs lines 59350-59394

internal sealed class InternalEncoderBestFitFallbackBuffer : EncoderFallbackBuffer // TypeDefIndex: 445
{
	// Fields
	private char cBestFit; // 0x30
	private InternalEncoderBestFitFallback oFallback; // 0x38
	private int iCount; // 0x40
	private int iSize; // 0x44
	private static object s_InternalSyncObject; // 0x0

	// Properties
	private static object InternalSyncObject { get; }
	public override int Remaining { get; }

	// Methods

	// RVA: 0x23814E4 Offset: 0x23814E4 VA: 0x23814E4
	private static object get_InternalSyncObject() { }

	// RVA: 0x23812F0 Offset: 0x23812F0 VA: 0x23812F0
	public void .ctor(InternalEncoderBestFitFallback fallback) { }

	// RVA: 0x2381574 Offset: 0x2381574 VA: 0x2381574 Slot: 4
	public override bool Fallback(char charUnknown, int index) { }

	// RVA: 0x2381690 Offset: 0x2381690 VA: 0x2381690 Slot: 5
	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	// RVA: 0x2381920 Offset: 0x2381920 VA: 0x2381920 Slot: 6
	public override char GetNextChar() { }

	// RVA: 0x2381960 Offset: 0x2381960 VA: 0x2381960 Slot: 7
	public override bool MovePrevious() { }

	// RVA: 0x238198C Offset: 0x238198C VA: 0x238198C Slot: 8
	public override int get_Remaining() { }

	// RVA: 0x2381998 Offset: 0x2381998 VA: 0x2381998 Slot: 9
	public override void Reset() { }

	// RVA: 0x23815B0 Offset: 0x23815B0 VA: 0x23815B0
	private char TryBestFit(char cUnknown) { }
}

// Namespace: System.Text
[Serializable]
